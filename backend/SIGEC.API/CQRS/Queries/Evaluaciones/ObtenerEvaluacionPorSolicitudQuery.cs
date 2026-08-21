using MediatR;
using SIGEC.API.Contracts.Evaluaciones;

namespace SIGEC.API.CQRS.Queries.Evaluaciones;

/// <summary>Última evaluación archivada de la solicitud.</summary>
public record ObtenerEvaluacionPorSolicitudQuery(Guid SolicitudId) : IRequest<EvaluacionDto>;
