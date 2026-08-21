using Microsoft.EntityFrameworkCore;
using SIGEC.Domain.Exceptions;
using SIGEC.Infrastructure.Persistence;

namespace SIGEC.API.CQRS.Handlers.Solicitudes;

/// <summary>
/// Verificación de permisos de negocio por rol (RolPermiso), para las transiciones que lo exigen.
/// El JWT de Fase 2 sólo lleva claims de Rol, no de Permiso, así que la verificación se hace aquí
/// contra la tabla RolesPermisos en cada operación protegida — no hay policies de ASP.NET Core
/// configuradas todavía para esto (ver notas de Fase 3).
/// </summary>
public static class PermisosSolicitud
{
    public static async Task ExigirPermisoAsync(
        SigecDbContext db, IReadOnlyList<string> rolesUsuario, string codigoPermiso, CancellationToken cancellationToken)
    {
        if (rolesUsuario.Count == 0)
        {
            throw new PermisoInsuficienteException(codigoPermiso);
        }

        var tienePermiso = await db.RolesPermisos
            .Include(rp => rp.Rol)
            .Include(rp => rp.Permiso)
            .AnyAsync(rp =>
                rolesUsuario.Contains(rp.Rol.Codigo) &&
                rp.Permiso.Codigo == codigoPermiso &&
                rp.Permiso.Activo,
                cancellationToken);

        if (!tienePermiso)
        {
            throw new PermisoInsuficienteException(codigoPermiso);
        }
    }
}
