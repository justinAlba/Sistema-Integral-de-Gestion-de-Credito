using MediatR;
using Microsoft.EntityFrameworkCore;
using SIGEC.API.Contracts.Propuestas;
using SIGEC.API.CQRS.Commands.Propuestas;
using SIGEC.Domain.Entities;
using SIGEC.Domain.Enums;
using SIGEC.Domain.Exceptions;
using SIGEC.Infrastructure.Persistence;

namespace SIGEC.API.CQRS.Handlers.Propuestas;

/// <summary>
/// Qué hace el analista con la contrapropuesta (docs/FLUJO-Solicitud-Credito.md § Etapa 6):
/// acepta la recomendación, mantiene lo solicitado, o ajusta a mano — las tres variantes quedan
/// registradas para que sea trazable qué se pidió, qué se recomendó y qué se aprobó.
/// </summary>
public class ResponderPropuestaHandler : IRequestHandler<ResponderPropuestaCommand, PropuestaCreditoDto>
{
    private readonly SigecDbContext _db;

    public ResponderPropuestaHandler(SigecDbContext db)
    {
        _db = db;
    }

    public async Task<PropuestaCreditoDto> Handle(ResponderPropuestaCommand request, CancellationToken cancellationToken)
    {
        var propuesta = await _db.Set<PropuestaCredito>()
            .Include(p => p.Solicitud)
            .Include(p => p.CondicionSolicitada)
            .Include(p => p.CondicionRecomendada)
            .FirstOrDefaultAsync(p => p.Id == request.PropuestaId, cancellationToken);
        if (propuesta is null)
        {
            throw new EntidadNoEncontradaException(nameof(PropuestaCredito), request.PropuestaId);
        }

        if (!Enum.TryParse<RespuestaAnalista>(request.Datos.Respuesta, ignoreCase: true, out var respuesta)
            || respuesta == RespuestaAnalista.Pendiente)
        {
            throw new RespuestaAnalistaInvalidaException(request.Datos.Respuesta);
        }

        propuesta.RespuestaAnalista = respuesta;

        switch (respuesta)
        {
            case RespuestaAnalista.Acepto:
                if (propuesta.CondicionRecomendada is null)
                {
                    throw new EntidadNoEncontradaException("CondicionCredito (Recomendada)", propuesta.Id);
                }
                propuesta.CondicionAprobadaId = propuesta.CondicionRecomendadaId;
                break;

            case RespuestaAnalista.MantuvoLoSolicitado:
                propuesta.CondicionAprobadaId = propuesta.CondicionSolicitadaId;
                break;

            case RespuestaAnalista.AjustoAMano:
                if (request.Datos.Ajuste is null)
                {
                    throw new AjusteManualRequeridoException();
                }
                var condicionAjustada = new CondicionCredito
                {
                    SolicitudId = propuesta.SolicitudId,
                    Tipo = TipoCondicionCredito.Ajustada,
                    Monto = request.Datos.Ajuste.Monto,
                    PlazoMeses = request.Datos.Ajuste.PlazoMeses,
                    TasaAnual = request.Datos.Ajuste.TasaAnual,
                    TasaMoratoria = propuesta.CondicionSolicitada.TasaMoratoria,
                    MetodoAmortizacion = propuesta.CondicionSolicitada.MetodoAmortizacion,
                    Periodicidad = propuesta.CondicionSolicitada.Periodicidad,
                    ComisionPorcentaje = propuesta.CondicionSolicitada.ComisionPorcentaje,
                    DiasGracia = propuesta.CondicionSolicitada.DiasGracia,
                };
                _db.Set<CondicionCredito>().Add(condicionAjustada);
                propuesta.CondicionAprobada = condicionAjustada;
                break;
        }

        await _db.SaveChangesAsync(cancellationToken);

        return await GenerarPropuestaHandler.CargarDtoAsync(_db, propuesta.Id, cancellationToken);
    }
}
