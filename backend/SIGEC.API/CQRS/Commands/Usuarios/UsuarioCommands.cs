using MediatR;
using SIGEC.API.Contracts.Usuarios;

namespace SIGEC.API.CQRS.Commands.Usuarios;

public record CrearUsuarioCommand(IReadOnlyList<string> RolesUsuarioActual, CrearUsuarioRequest Datos)
    : IRequest<UsuarioDto>;

public record ActualizarUsuarioCommand(Guid Id, IReadOnlyList<string> RolesUsuarioActual, ActualizarUsuarioRequest Datos)
    : IRequest<UsuarioDto>;

public record CambiarEstadoUsuarioCommand(Guid Id, bool Activo, IReadOnlyList<string> RolesUsuarioActual)
    : IRequest<UsuarioDto>;

public record ResetearContrasenaCommand(Guid Id, string ContrasenaNueva, IReadOnlyList<string> RolesUsuarioActual)
    : IRequest;

public record AsignarRolesUsuarioCommand(Guid Id, IReadOnlyList<int> RolesIds, IReadOnlyList<string> RolesUsuarioActual)
    : IRequest<UsuarioDto>;
