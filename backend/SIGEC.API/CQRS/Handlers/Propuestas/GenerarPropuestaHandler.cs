using MediatR;
using Microsoft.EntityFrameworkCore;
using SIGEC.API.Contracts.Propuestas;
using SIGEC.API.CQRS.Commands.Propuestas;
using SIGEC.Domain.Entities;
using SIGEC.Domain.Enums;
using SIGEC.Domain.Exceptions;
using SIGEC.Domain.Servicios;
using SIGEC.Infrastructure.Persistence;

namespace SIGEC.API.CQRS.Handlers.Propuestas;

/// <summary>
/// Etapa 6 del flujo — se dispara cuando la cuota solicitada excede la cuota máxima soportable
/// o el porcentaje de la evaluación queda bajo el umbral. Despeja monto y plazo desde la
/// capacidad (no desde lo pedido) y confirma que la contrapropuesta sí cabe y sí aprueba antes
/// de archivarla.
/// </summary>
public class GenerarPropuestaHandler : IRequestHandler<GenerarPropuestaCommand, PropuestaCreditoDto>
{
    private readonly SigecDbContext _db;

    public GenerarPropuestaHandler(SigecDbContext db)
    {
        _db = db;
    }

    public async Task<PropuestaCreditoDto> Handle(GenerarPropuestaCommand request, CancellationToken cancellationToken)
    {
        var solicitud = await _db.Solicitudes
            .Include(s => s.TipoProducto)
            .Include(s => s.CondicionesCredito)
            .FirstOrDefaultAsync(s => s.Id == request.SolicitudId, cancellationToken);
        if (solicitud is null)
        {
            throw new EntidadNoEncontradaException(nameof(Solicitud), request.SolicitudId);
        }

        var condicionSolicitada = solicitud.CondicionesCredito.FirstOrDefault(c => c.Tipo == TipoCondicionCredito.Solicitada)
            ?? throw new EntidadNoEncontradaException("CondicionCredito (Solicitada)", request.SolicitudId);

        var capacidadPago = await _db.CapacidadPago
            .Where(cp => cp.SolicitudId == solicitud.Id)
            .OrderByDescending(cp => cp.FechaCalculo)
            .FirstOrDefaultAsync(cancellationToken)
            ?? throw new CapacidadPagoFaltanteException(solicitud.NumeroSolicitud);

        var evaluacion = await _db.Evaluaciones
            .Where(e => e.SolicitudId == solicitud.Id)
            .OrderByDescending(e => e.FechaApertura)
            .FirstOrDefaultAsync(cancellationToken)
            ?? throw new EntidadNoEncontradaException(nameof(Evaluacion), solicitud.Id);

        var politicaVigente = await _db.PoliticasCredito.FirstOrDefaultAsync(p => p.EsVigente, cancellationToken)
            ?? throw new EntidadNoEncontradaException(nameof(PoliticaCredito), "vigente");

        var noCabe = !capacidadPago.CabeEnCapacidad;
        var noAprueba = evaluacion.Porcentaje < politicaVigente.UmbralAprobacion;
        if (!noCabe && !noAprueba)
        {
            throw new RecomendacionNoAplicableException(solicitud.NumeroSolicitud);
        }

        var resultado = CalculadoraRecomendacion.Recomendar(new EntradaRecomendacion(
            IngresoGrupo: capacidadPago.IngresoGrupo,
            CapacidadBase: capacidadPago.CapacidadBase,
            Reintegro: capacidadPago.Reintegro,
            FactorDestinoAplicado: capacidadPago.FactorDestinoAplicado,
            PorcentajeMaxEndeudamiento: politicaVigente.PorcentajeMaxEndeudamiento,
            PorcentajeMaxComprometible: politicaVigente.PorcentajeMaxComprometible,
            TasaAnual: condicionSolicitada.TasaAnual,
            PlazoSolicitadoMeses: condicionSolicitada.PlazoMeses,
            PlazoMinimoProducto: solicitud.TipoProducto.PlazoMinimoMeses,
            PlazoMaximoProducto: solicitud.TipoProducto.PlazoMaximoMeses,
            MontoMinimoProducto: solicitud.TipoProducto.MontoMinimo,
            MontoMaximoProducto: solicitud.TipoProducto.MontoMaximo));

        if (resultado.CuotaObjetivo <= 0)
        {
            throw new CapacidadInsuficienteException(solicitud.NumeroSolicitud);
        }

        var condicionRecomendada = new CondicionCredito
        {
            SolicitudId = solicitud.Id,
            Tipo = TipoCondicionCredito.Recomendada,
            Monto = resultado.MontoRecomendado,
            PlazoMeses = resultado.PlazoRecomendado,
            TasaAnual = condicionSolicitada.TasaAnual,
            TasaMoratoria = condicionSolicitada.TasaMoratoria,
            MetodoAmortizacion = condicionSolicitada.MetodoAmortizacion,
            Periodicidad = condicionSolicitada.Periodicidad,
            MontoInicial = 0,
            IncluyeSeguro = condicionSolicitada.IncluyeSeguro,
            ComisionPorcentaje = condicionSolicitada.ComisionPorcentaje,
            DiasGracia = condicionSolicitada.DiasGracia,
            CuotaCalculada = resultado.CuotaRecomendada,
        };
        _db.Set<CondicionCredito>().Add(condicionRecomendada);

        var propuesta = new PropuestaCredito
        {
            SolicitudId = solicitud.Id,
            EvaluacionId = evaluacion.Id,
            CondicionSolicitadaId = condicionSolicitada.Id,
            CondicionRecomendada = condicionRecomendada,
            MotivoRecomendacion = resultado.Motivo,
            RespuestaAnalista = RespuestaAnalista.Pendiente,
            FechaPropuesta = DateTime.UtcNow,
        };
        _db.Set<PropuestaCredito>().Add(propuesta);

        await _db.SaveChangesAsync(cancellationToken);

        return await CargarDtoAsync(_db, propuesta.Id, cancellationToken);
    }

    internal static async Task<PropuestaCreditoDto> CargarDtoAsync(SigecDbContext db, Guid propuestaId, CancellationToken cancellationToken)
    {
        var propuesta = await db.Set<PropuestaCredito>()
            .AsNoTracking()
            .Include(p => p.CondicionSolicitada)
            .Include(p => p.CondicionRecomendada)
            .Include(p => p.CondicionAprobada)
            .FirstAsync(p => p.Id == propuestaId, cancellationToken);

        return MapearDto(propuesta);
    }

    internal static PropuestaCreditoDto MapearDto(PropuestaCredito p) => new(
        p.Id, p.SolicitudId, p.EvaluacionId,
        Mapear(p.CondicionSolicitada),
        p.CondicionRecomendada is null ? null : Mapear(p.CondicionRecomendada),
        p.CondicionAprobada is null ? null : Mapear(p.CondicionAprobada),
        p.MotivoRecomendacion, p.RespuestaAnalista.ToString(), p.FechaPropuesta);

    private static CondicionCreditoDto Mapear(CondicionCredito c) =>
        new(c.Id, c.Tipo.ToString(), c.Monto, c.PlazoMeses, c.TasaAnual, c.CuotaCalculada);
}
