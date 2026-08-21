using MediatR;
using SIGEC.API.Contracts.Solicitudes;

namespace SIGEC.API.CQRS.Queries.Solicitudes;

public record ObtenerSolicitudPorIdQuery(Guid Id) : IRequest<SolicitudDto>;
