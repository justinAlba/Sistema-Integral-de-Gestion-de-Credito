using MediatR;
using SIGEC.API.Contracts.Capacidad;

namespace SIGEC.API.CQRS.Commands.Capacidad;

public record CalcularCapacidadPagoCommand(Guid SolicitudId, CalcularCapacidadPagoRequest Datos)
    : IRequest<CapacidadPagoDto>;
