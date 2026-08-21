using MediatR;
using SIGEC.API.Contracts.Roles;

namespace SIGEC.API.CQRS.Queries.Roles;

/// <summary>Roles con sus permisos ya resueltos — alimenta tanto el selector de roles del alta
/// de usuario como la matriz Rol×Permiso de administración.</summary>
public record ObtenerRolesQuery() : IRequest<IReadOnlyList<RolDto>>;

public record ObtenerPermisosQuery() : IRequest<IReadOnlyList<PermisoDto>>;
