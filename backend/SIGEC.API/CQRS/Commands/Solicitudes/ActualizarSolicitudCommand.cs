using MediatR;
using SIGEC.API.Contracts.Solicitudes;

namespace SIGEC.API.CQRS.Commands.Solicitudes;

public record ActualizarSolicitudCommand(Guid Id, ActualizarSolicitudRequest Datos) : IRequest<SolicitudDto>;
