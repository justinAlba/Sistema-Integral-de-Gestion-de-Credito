using MediatR;
using SIGEC.API.Contracts.Pagos;

namespace SIGEC.API.CQRS.Queries.Pagos;

public record ObtenerPrestamoQuery(Guid PrestamoId) : IRequest<PrestamoDetalleDto>;
