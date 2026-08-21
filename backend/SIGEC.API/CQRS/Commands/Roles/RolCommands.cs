using MediatR;
using SIGEC.API.Contracts.Roles;

namespace SIGEC.API.CQRS.Commands.Roles;

/// <summary>Reemplaza el set completo de permisos de un rol. No crea ni borra Roles ni Permisos —
/// ambos catálogos son fijos (ver SeedData.Roles/Permisos); esto sólo reconfigura la matriz RolPermiso.</summary>
public record ActualizarPermisosRolCommand(int RolId, IReadOnlyList<int> PermisosIds, IReadOnlyList<string> RolesUsuarioActual)
    : IRequest<RolDto>;

/// <summary>Alta de un rol nuevo — a diferencia de Permisos (fijo, ver ActualizarPermisosRolCommand),
/// el catálogo de Roles sí admite alta desde la UI (docs/PLAN-Productos-Cargos-Roles.md §3).</summary>
public record CrearRolCommand(IReadOnlyList<string> RolesUsuarioActual, CrearRolRequest Datos) : IRequest<RolDto>;

public record CambiarEstadoRolCommand(int RolId, bool Activo, IReadOnlyList<string> RolesUsuarioActual) : IRequest<RolDto>;
