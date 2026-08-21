using MediatR;
using SIGEC.API.Contracts.Clientes;

namespace SIGEC.API.CQRS.Commands.Clientes;

public record CrearClienteCommand(CrearClienteRequest Datos) : IRequest<ClienteDto>;
