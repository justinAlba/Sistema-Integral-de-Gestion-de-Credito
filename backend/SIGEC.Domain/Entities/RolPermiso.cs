namespace SIGEC.Domain.Entities;

/// <summary>Puente N:N Roles-Permisos.</summary>
public class RolPermiso
{
    public int RolId { get; set; }
    public Rol Rol { get; set; } = null!;

    public int PermisoId { get; set; }
    public Permiso Permiso { get; set; } = null!;

    public DateTime FechaAsignacion { get; set; } = DateTime.UtcNow;
}
