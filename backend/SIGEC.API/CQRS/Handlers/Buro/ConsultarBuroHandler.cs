using System.Text.Json;
using MediatR;
using Microsoft.EntityFrameworkCore;
using SIGEC.API.Contracts.Buro;
using SIGEC.API.CQRS.Commands.Buro;
using SIGEC.Domain.Entities;
using SIGEC.Domain.Exceptions;
using SIGEC.Domain.Interfaces;
using SIGEC.Infrastructure.Persistence;

namespace SIGEC.API.CQRS.Handlers.Buro;

/// <summary>
/// Consulta el buró del cliente titular de una solicitud, con reutilización dentro de la
/// vigencia (criterio de "hecho" central de la Fase 4):
/// 1. Exige un <see cref="ConsentimientoBuro"/> vigente y no revocado.
/// 2. Si ya existe una <see cref="ConsultaBuro"/> del mismo cliente dentro de la ventana de
///    vigencia (<c>PoliticaCredito.VigenciaBuroDias</c>), la devuelve tal cual — no vuelve
///    a llamar al proveedor.
/// 3. Si no, llama a <see cref="IProveedorBuro"/> y persiste cabecera + cuentas + vector de
///    comportamiento (24 filas por cuenta).
/// </summary>
public class ConsultarBuroHandler : IRequestHandler<ConsultarBuroCommand, ConsultaBuroDto>
{
    /// <summary>Tasa fija USD→DOP para congelar en la consulta (no hay integración cambiaria real todavía).</summary>
    private const decimal TasaCambioUsdDop = 61.50m;

    private const int MonedaLocalDopId = 1; // Sembrada en Fase 2 (SeedData.Monedas).

    private readonly SigecDbContext _db;
    private readonly IProveedorBuro _proveedorBuro;

    public ConsultarBuroHandler(SigecDbContext db, IProveedorBuro proveedorBuro)
    {
        _db = db;
        _proveedorBuro = proveedorBuro;
    }

    public async Task<ConsultaBuroDto> Handle(ConsultarBuroCommand request, CancellationToken cancellationToken)
    {
        var solicitud = await _db.Solicitudes
            .FirstOrDefaultAsync(s => s.Id == request.SolicitudId, cancellationToken);
        if (solicitud is null)
        {
            throw new EntidadNoEncontradaException(nameof(Solicitud), request.SolicitudId);
        }

        var clienteId = solicitud.ClienteId;

        var consentimientoVigente = await _db.ConsentimientosBuro
            .Where(c => c.ClienteId == clienteId && !c.Revocado)
            .Where(c => c.FechaVencimiento == null || c.FechaVencimiento >= DateOnly.FromDateTime(DateTime.UtcNow))
            .OrderByDescending(c => c.FechaOtorgamiento)
            .FirstOrDefaultAsync(cancellationToken);

        if (consentimientoVigente is null)
        {
            throw new ConsentimientoBuroFaltanteException(clienteId);
        }

        var politicaVigente = await _db.PoliticasCredito
            .Where(p => p.EsVigente)
            .FirstOrDefaultAsync(cancellationToken);
        var vigenciaDias = politicaVigente?.VigenciaBuroDias ?? 30;

        var limiteVigencia = DateTime.UtcNow.AddDays(-vigenciaDias);

        // La reutilización se acota por SOLICITUD, no sólo por cliente. El trigger
        // TR_DeudasConsolidadas_ValidarConsulta exige que una cuenta a consolidar
        // pertenezca a la consulta de la MISMA solicitud que originó el cálculo de
        // capacidad — si aquí se reutilizara la consulta de otra solicitud del mismo
        // cliente, ConsultaBuro.SolicitudId quedaría apuntando a la solicitud
        // equivocada y la Fase 5 (capacidad de pago) no podría operar sobre ella.
        // Repetir la consulta simulada para cada solicitud nueva es aceptable: es
        // barata y no tiene el costo de una llamada real a DataCrédito.
        var consultaVigente = await _db.ConsultasBuro
            .Include(c => c.Cuentas).ThenInclude(cu => cu.Acreedor)
            .Include(c => c.Cuentas).ThenInclude(cu => cu.Comportamientos)
            .Where(c => c.ClienteId == clienteId && c.SolicitudId == solicitud.Id && c.FechaConsulta >= limiteVigencia)
            .OrderByDescending(c => c.FechaConsulta)
            .FirstOrDefaultAsync(cancellationToken);

        if (consultaVigente is not null)
        {
            // Reutilización: no se vuelve a llamar al proveedor ni se persiste nada nuevo.
            return consultaVigente.ToDto(reutilizada: true);
        }

        var acreedoresIds = await _db.Acreedores.Where(a => a.Activo).Select(a => a.Id).ToListAsync(cancellationToken);
        var monedasIds = await _db.Monedas.Where(m => m.Activo).Select(m => m.Id).ToListAsync(cancellationToken);

        var reporte = await _proveedorBuro.ConsultarAsync(clienteId, acreedoresIds, monedasIds, cancellationToken);

        var nuevaConsulta = new ConsultaBuro
        {
            ClienteId = clienteId,
            SolicitudId = solicitud.Id,
            ConsentimientoId = consentimientoVigente.Id,
            Proveedor = "SIMULADO",
            Score = reporte.Score,
            FechaConsulta = DateTime.UtcNow,
            MonedaLocalId = MonedaLocalDopId,
            TasaCambio = TasaCambioUsdDop,
            CantidadCuentas = reporte.Cuentas.Count,
            RespuestaCruda = JsonSerializer.Serialize(reporte),
        };

        foreach (var cuentaGenerada in reporte.Cuentas)
        {
            var cuenta = new CuentaBuro
            {
                AcreedorId = cuentaGenerada.AcreedorId,
                TipoProducto = cuentaGenerada.TipoProducto,
                NumeroCuenta = cuentaGenerada.NumeroCuenta,
                MonedaId = cuentaGenerada.MonedaId,
                LimiteCredito = cuentaGenerada.LimiteCredito,
                BalanceActual = cuentaGenerada.BalanceActual,
                BalanceEnMora = cuentaGenerada.BalanceEnMora,
                CuotaMinima = cuentaGenerada.CuotaMinima,
                FechaApertura = cuentaGenerada.FechaApertura,
                FechaCierre = cuentaGenerada.FechaCierre,
                Estatus = cuentaGenerada.Estatus,
                MontoMaximoAprobado = cuentaGenerada.MontoMaximoAprobado,
                EstaSaldada = cuentaGenerada.EstaSaldada,
            };

            foreach (var mes in cuentaGenerada.Comportamientos)
            {
                cuenta.Comportamientos.Add(new ComportamientoCuenta
                {
                    AnioMes = mes.AnioMes,
                    Codigo = mes.Codigo,
                });
            }

            nuevaConsulta.Cuentas.Add(cuenta);
        }

        _db.ConsultasBuro.Add(nuevaConsulta);
        await _db.SaveChangesAsync(cancellationToken);

        var consultaPersistida = await _db.ConsultasBuro
            .AsNoTracking()
            .Include(c => c.Cuentas).ThenInclude(cu => cu.Acreedor)
            .Include(c => c.Cuentas).ThenInclude(cu => cu.Comportamientos)
            .FirstAsync(c => c.Id == nuevaConsulta.Id, cancellationToken);

        return consultaPersistida.ToDto(reutilizada: false);
    }
}
