using MediatR;
using Microsoft.EntityFrameworkCore;
using SIGEC.API.Contracts.Desembolsos;
using SIGEC.API.CQRS.Commands.Desembolsos;
using SIGEC.Domain.Entities;
using SIGEC.Domain.Enums;
using SIGEC.Domain.Exceptions;
using SIGEC.Domain.Servicios;
using SIGEC.Infrastructure.Persistence;

namespace SIGEC.API.CQRS.Handlers.Desembolsos;

/// <summary>
/// Etapa 8 del flujo — formalización y desembolso. Cuatro validaciones bloqueantes antes de
/// que nazca el <see cref="Prestamo"/>: la solicitud debe estar Aceptada, la garantía (si el
/// producto la exige) debe tener una validación aprobada, el buró no puede estar vencido, y
/// tiene que existir una condición para desembolsar (aprobada si hubo propuesta, solicitada si no).
/// </summary>
public class DesembolsarSolicitudHandler : IRequestHandler<DesembolsarSolicitudCommand, PrestamoDto>
{
    private readonly SigecDbContext _db;

    public DesembolsarSolicitudHandler(SigecDbContext db)
    {
        _db = db;
    }

    public async Task<PrestamoDto> Handle(DesembolsarSolicitudCommand request, CancellationToken cancellationToken)
    {
        var solicitud = await _db.Solicitudes
            .Include(s => s.TipoProducto)
            .FirstOrDefaultAsync(s => s.Id == request.SolicitudId, cancellationToken);
        if (solicitud is null)
        {
            throw new EntidadNoEncontradaException(nameof(Solicitud), request.SolicitudId);
        }

        if (solicitud.Estado != EstadoSolicitud.Aceptada)
        {
            throw new SolicitudNoAceptadaException(solicitud.NumeroSolicitud, solicitud.Estado.ToString());
        }

        // Condición a desembolsar: la aprobada de la última propuesta si hubo una (Fase 8),
        // o la solicitada si el flujo aprobó de una sin necesitar contrapropuesta.
        var condicionAprobada = await _db.Set<PropuestaCredito>()
            .Where(p => p.SolicitudId == solicitud.Id && p.CondicionAprobadaId != null)
            .OrderByDescending(p => p.FechaPropuesta)
            .Select(p => p.CondicionAprobada!)
            .FirstOrDefaultAsync(cancellationToken);

        var condicion = condicionAprobada ?? await _db.Set<CondicionCredito>()
            .FirstOrDefaultAsync(c => c.SolicitudId == solicitud.Id && c.Tipo == TipoCondicionCredito.Solicitada, cancellationToken)
            ?? throw new EntidadNoEncontradaException("CondicionCredito", solicitud.Id);

        if (solicitud.TipoProducto.ExigeGarantia)
        {
            var garantiaAprobada = await _db.Set<ValidacionGarantia>()
                .Where(v => v.SolicitudId == solicitud.Id && v.Aprobada)
                .AnyAsync(cancellationToken);
            if (!garantiaAprobada)
            {
                throw new GarantiaNoValidadaException(solicitud.NumeroSolicitud);
            }
        }

        var politicaVigente = await _db.PoliticasCredito.FirstOrDefaultAsync(p => p.EsVigente, cancellationToken)
            ?? throw new EntidadNoEncontradaException(nameof(PoliticaCredito), "vigente");

        var consultaBuro = await _db.ConsultasBuro
            .Where(c => c.SolicitudId == solicitud.Id)
            .OrderByDescending(c => c.FechaConsulta)
            .FirstOrDefaultAsync(cancellationToken);
        var limiteVigencia = DateTime.UtcNow.AddDays(-politicaVigente.VigenciaBuroDias);
        if (consultaBuro is null || consultaBuro.FechaConsulta < limiteVigencia)
        {
            throw new BuroVencidoException(solicitud.NumeroSolicitud);
        }

        var datos = request.Datos;
        var montoNeto = condicion.Monto - datos.ComisionADescontar;

        // Cuenta destino y referencia son condicionales al método, no independientes: Transferencia
        // exige ambas (a dónde se transfirió y el número de la transacción realizada); Efectivo no
        // lleva ninguna — no hay cuenta ni transacción que registrar.
        string? cuentaDestino;
        string? referencia;
        if (datos.MetodoDesembolso == MetodoDesembolso.Transferencia)
        {
            if (string.IsNullOrWhiteSpace(datos.CuentaDestino) || string.IsNullOrWhiteSpace(datos.Referencia))
            {
                throw new DatosDesembolsoInvalidosException(
                    "El desembolso por transferencia exige la cuenta destino y la referencia de la transacción realizada.");
            }
            cuentaDestino = datos.CuentaDestino;
            referencia = datos.Referencia;
        }
        else
        {
            cuentaDestino = null;
            referencia = null;
        }

        var prestamo = new Prestamo
        {
            NumeroPrestamo = await GenerarNumeroPrestamoAsync(cancellationToken),
            SolicitudId = solicitud.Id,
            ClienteId = solicitud.ClienteId,
            CondicionCreditoId = condicion.Id,
            MontoDesembolsado = condicion.Monto,
            MontoNetoDesembolsado = montoNeto,
            FechaDesembolso = DateTime.UtcNow,
            MetodoDesembolso = datos.MetodoDesembolso,
            CuentaDestino = cuentaDestino,
            Referencia = referencia,
            SaldoCapital = condicion.Monto,
            Estado = EstadoPrestamo.Vigente,
            UsuarioDesembolsoId = request.UsuarioId,
        };

        var seguro = await _db.Set<Seguro>().FirstOrDefaultAsync(s => s.CondicionCreditoId == condicion.Id, cancellationToken);
        var primaSeguroMensual = condicion.IncluyeSeguro ? seguro?.PrimaMensual ?? 0 : 0;

        var cargoMensualTotal = await _db.Set<Cargo>()
            .Where(c => c.CondicionCreditoId == condicion.Id)
            .SumAsync(c => (decimal?)c.MontoMensual, cancellationToken) ?? 0;

        var fechaPrimeraCuota = DateOnly.FromDateTime(DateTime.UtcNow.AddMonths(1));

        var tabla = GeneradorAmortizacion.GenerarTabla(
            condicion.Monto, condicion.TasaAnual, condicion.PlazoMeses, fechaPrimeraCuota,
            condicion.Periodicidad, primaSeguroMensual, cargoMensualTotal);

        foreach (var fila in tabla)
        {
            prestamo.Cuotas.Add(new Cuota
            {
                Numero = fila.Numero,
                FechaVencimiento = fila.FechaVencimiento,
                Capital = fila.Capital,
                Interes = fila.Interes,
                Seguro = fila.Seguro,
                CargoTotal = fila.CargoTotal,
                CuotaTotal = fila.CuotaTotal,
                SaldoPendiente = fila.SaldoPendiente,
                Estado = EstadoCuota.Pendiente,
            });
        }

        _db.Set<Prestamo>().Add(prestamo);

        solicitud.Estado = EstadoSolicitud.Desembolsada;
        solicitud.FechaModificacion = DateTime.UtcNow;

        await _db.SaveChangesAsync(cancellationToken);

        return new PrestamoDto(
            prestamo.Id, prestamo.NumeroPrestamo, prestamo.SolicitudId, prestamo.ClienteId, prestamo.CondicionCreditoId,
            prestamo.MontoDesembolsado, prestamo.MontoNetoDesembolsado, prestamo.FechaDesembolso, prestamo.MetodoDesembolso.ToString(),
            prestamo.CuentaDestino, prestamo.Referencia, prestamo.SaldoCapital, prestamo.Estado.ToString(), prestamo.Cuotas.Count);
    }

    private async Task<string> GenerarNumeroPrestamoAsync(CancellationToken cancellationToken)
    {
        var anio = DateTime.UtcNow.Year;
        var prefijo = $"PRE-{anio}-";

        var ultimoNumero = await _db.Set<Prestamo>()
            .Where(p => p.NumeroPrestamo.StartsWith(prefijo))
            .Select(p => p.NumeroPrestamo)
            .OrderByDescending(n => n)
            .FirstOrDefaultAsync(cancellationToken);

        var siguienteCorrelativo = 1;
        if (ultimoNumero is not null && int.TryParse(ultimoNumero.AsSpan(prefijo.Length), out var ultimoCorrelativo))
        {
            siguienteCorrelativo = ultimoCorrelativo + 1;
        }

        return $"{prefijo}{siguienteCorrelativo:D5}";
    }
}
