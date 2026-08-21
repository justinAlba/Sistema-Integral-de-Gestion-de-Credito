using MediatR;
using SIGEC.API.Contracts.Clientes;

namespace SIGEC.API.CQRS.Commands.Clientes;

public record MarcarSospechosoCommand(
    Guid ClienteId, MarcarSospechosoRequest Datos, Guid UsuarioId, IReadOnlyList<string> RolesUsuario)
    : IRequest<ClienteDto>;
