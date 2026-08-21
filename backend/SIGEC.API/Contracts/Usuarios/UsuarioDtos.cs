using System.ComponentModel.DataAnnotations;
using SIGEC.Domain.Entities;

namespace SIGEC.API.Contracts.Usuarios;

public record RolResumenDto(int Id, string Codigo, string Nombre);

public record UsuarioDto(
    Guid Id,
    string NombreUsuario,
    string Nombres,
    string Apellidos,
    string Email,
    string CodigoEmpleado,
    bool Activo,
    DateTime? FechaUltimoAcceso,
    DateTime FechaCreacion,
    IReadOnlyList<RolResumenDto> Roles);

public class CrearUsuarioRequest
{
    [Required, MaxLength(50)]
    public string NombreUsuario { get; set; } = string.Empty;

    [Required, MinLength(8)]
    public string Contrasena { get; set; } = string.Empty;

    [Required, MaxLength(100)]
    public string Nombres { get; set; } = string.Empty;

    [Required, MaxLength(100)]
    public string Apellidos { get; set; } = string.Empty;

    [Required, EmailAddress, MaxLength(150)]
    public string Email { get; set; } = string.Empty;

    [Required, MaxLength(20)]
    public string CodigoEmpleado { get; set; } = string.Empty;

    /// <summary>Ids de Rol a asignar de una vez. Puede ir vacío — el usuario queda sin permisos hasta asignarle un rol.</summary>
    public List<int> RolesIds { get; set; } = [];
}

public class ActualizarUsuarioRequest
{
    [Required, MaxLength(100)]
    public string Nombres { get; set; } = string.Empty;

    [Required, MaxLength(100)]
    public string Apellidos { get; set; } = string.Empty;

    [Required, EmailAddress, MaxLength(150)]
    public string Email { get; set; } = string.Empty;

    [Required, MaxLength(20)]
    public string CodigoEmpleado { get; set; } = string.Empty;
}

public class CambiarEstadoUsuarioRequest
{
    public bool Activo { get; set; }
}

public class ResetearContrasenaRequest
{
    [Required, MinLength(8)]
    public string ContrasenaNueva { get; set; } = string.Empty;
}

public class AsignarRolesUsuarioRequest
{
    public List<int> RolesIds { get; set; } = [];
}

public static class UsuarioMappingExtensions
{
    public static UsuarioDto ToDto(this Usuario u) => new(
        u.Id,
        u.NombreUsuario,
        u.Nombres,
        u.Apellidos,
        u.Email,
        u.CodigoEmpleado,
        u.Activo,
        u.FechaUltimoAcceso,
        u.FechaCreacion,
        u.UsuariosRoles.Select(ur => new RolResumenDto(ur.Rol.Id, ur.Rol.Codigo, ur.Rol.Nombre)).ToList());
}
