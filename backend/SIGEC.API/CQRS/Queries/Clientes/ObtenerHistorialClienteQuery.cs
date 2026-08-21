using MediatR;
using SIGEC.API.Contracts.Common;

namespace SIGEC.API.CQRS.Queries.Clientes;

public record ObtenerHistorialClienteQuery(Guid ClienteId) : IRequest<IReadOnlyList<HistorialCambioDto>>;
