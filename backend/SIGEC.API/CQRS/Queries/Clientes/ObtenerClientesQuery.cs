using MediatR;
using SIGEC.API.Contracts.Clientes;
using SIGEC.API.Contracts.Common;
using SIGEC.Domain.Enums;

namespace SIGEC.API.CQRS.Queries.Clientes;

public record ObtenerClientesQuery(
    int Page = 1,
    int PageSize = 20,
    string? Busqueda = null,
    EstadoCliente? Estado = null
) : IRequest<PagedResult<ClienteListItemDto>>;
