using System.ComponentModel.DataAnnotations;
using SIGEC.Domain.Entities;

namespace SIGEC.API.Contracts.Roles;

public record PermisoDto(int Id, string Codigo, string Nombre, string Modulo, string? Descripcion, bool Activo);

public record RolDto(int Id, string Codigo, string Nombre, string? Descripcion, bool Activo, IReadOnlyList<PermisoDto> Permisos);

public class ActualizarPermisosRolRequest
{
    /// <summary>Set completo de permisos que debe quedar asignado al rol — reemplaza, no acumula.</summary>
    public List<int> PermisosIds { get; set; } = [];
}

/// <summary>Alta de un rol operativo nuevo (Fase Productos/Roles — a diferencia de Permisos, que
/// son el contrato fijo del código, un rol es sólo una etiqueta con nombre y set de permisos, sin
/// riesgo de referenciar algo que el código no sabe verificar).</summary>
public class CrearRolRequest
{
    [Required, MaxLength(30)]
    public string Codigo { get; set; } = string.Empty;

    [Required, MaxLength(100)]
    public string Nombre { get; set; } = string.Empty;

    [MaxLength(300)]
    public string? Descripcion { get; set; }

    public List<int> PermisosIds { get; set; } = [];
}

public class CambiarEstadoRolRequest
{
    public bool Activo { get; set; }
}

public static class RolMappingExtensions
{
    public static PermisoDto ToDto(this Permiso p) => new(p.Id, p.Codigo, p.Nombre, p.Modulo, p.Descripcion, p.Activo);

    public static RolDto ToDto(this Rol r) => new(
        r.Id,
        r.Codigo,
        r.Nombre,
        r.Descripcion,
        r.Activo,
        r.RolesPermisos.Select(rp => rp.Permiso.ToDto()).OrderBy(p => p.Modulo).ThenBy(p => p.Nombre).ToList());
}
