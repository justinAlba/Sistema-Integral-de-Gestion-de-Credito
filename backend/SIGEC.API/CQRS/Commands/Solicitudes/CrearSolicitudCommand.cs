using MediatR;
using SIGEC.API.Contracts.Solicitudes;

namespace SIGEC.API.CQRS.Commands.Solicitudes;

public record CrearSolicitudCommand(CrearSolicitudRequest Datos) : IRequest<SolicitudDto>;
