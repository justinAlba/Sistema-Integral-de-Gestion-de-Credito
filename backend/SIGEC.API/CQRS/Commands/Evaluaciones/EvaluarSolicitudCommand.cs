using MediatR;
using SIGEC.API.Contracts.Evaluaciones;

namespace SIGEC.API.CQRS.Commands.Evaluaciones;

/// <summary>Etapa 5 del flujo — corre el motor de scoring y archiva el resultado.</summary>
public record EvaluarSolicitudCommand(Guid SolicitudId, EvaluarSolicitudRequest Datos, Guid AnalistaId) : IRequest<EvaluacionDto>;
