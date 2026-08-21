using MediatR;
using SIGEC.API.Contracts.Clientes;

namespace SIGEC.API.CQRS.Queries.Clientes;

public record ObtenerClientePorIdQuery(Guid Id) : IRequest<ClienteDto>;
