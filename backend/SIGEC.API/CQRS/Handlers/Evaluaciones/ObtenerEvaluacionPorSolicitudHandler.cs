using MediatR;
using Microsoft.EntityFrameworkCore;
using SIGEC.API.Contracts.Evaluaciones;
using SIGEC.API.CQRS.Queries.Evaluaciones;
using SIGEC.Domain.Entities;
using SIGEC.Domain.Exceptions;
using SIGEC.Infrastructure.Persistence;

namespace SIGEC.API.CQRS.Handlers.Evaluaciones;

/// <summary>Última evaluación archivada (puede haber varias si se re-evaluó tras ajustar la solicitud).</summary>
public class ObtenerEvaluacionPorSolicitudHandler : IRequestHandler<ObtenerEvaluacionPorSolicitudQuery, EvaluacionDto>
{
    private readonly SigecDbContext _db;

    public ObtenerEvaluacionPorSolicitudHandler(SigecDbContext db)
    {
        _db = db;
    }

    public async Task<EvaluacionDto> Handle(ObtenerEvaluacionPorSolicitudQuery request, CancellationToken cancellationToken)
    {
        var evaluacion = await _db.Evaluaciones
            .AsNoTracking()
            .Include(e => e.ModeloScoring)
            .Include(e => e.PoliticaCredito)
            .Include(e => e.BandaRiesgo)
            .Include(e => e.Detalles).ThenInclude(d => d.VariableScoring).ThenInclude(v => v.GrupoIndicador)
            .Include(e => e.Detalles).ThenInclude(d => d.VariableScoring).ThenInclude(v => v.OrigenDato)
            .Where(e => e.SolicitudId == request.SolicitudId)
            .OrderByDescending(e => e.FechaApertura)
            .FirstOrDefaultAsync(cancellationToken);

        if (evaluacion is null)
        {
            throw new EntidadNoEncontradaException(nameof(Evaluacion), request.SolicitudId);
        }

        return EvaluarSolicitudHandler.MapearDto(evaluacion);
    }
}
