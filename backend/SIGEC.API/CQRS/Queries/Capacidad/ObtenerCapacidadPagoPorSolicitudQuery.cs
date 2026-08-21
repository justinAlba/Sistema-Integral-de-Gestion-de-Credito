using MediatR;
using SIGEC.API.Contracts.Capacidad;

namespace SIGEC.API.CQRS.Queries.Capacidad;

public record ObtenerCapacidadPagoPorSolicitudQuery(Guid SolicitudId) : IRequest<CapacidadPagoDto>;
