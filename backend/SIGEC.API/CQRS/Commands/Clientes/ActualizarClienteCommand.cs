using MediatR;
using SIGEC.API.Contracts.Clientes;

namespace SIGEC.API.CQRS.Commands.Clientes;

public record ActualizarClienteCommand(Guid Id, ActualizarClienteRequest Datos) : IRequest<ClienteDto>;
