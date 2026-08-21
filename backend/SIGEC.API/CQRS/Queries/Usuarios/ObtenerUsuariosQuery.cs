using MediatR;
using SIGEC.API.Contracts.Usuarios;

namespace SIGEC.API.CQRS.Queries.Usuarios;

public record ObtenerUsuariosQuery() : IRequest<IReadOnlyList<UsuarioDto>>;
