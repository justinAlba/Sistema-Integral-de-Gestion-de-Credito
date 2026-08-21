namespace SIGEC.Domain.Entities;

/// <summary>
/// Empleado que opera el sistema. Sustituye el <c>AnalistaCodigo</c> VARCHAR(30)
/// suelto del modelo anterior. Autorreferenciada por sus propias columnas de
/// auditoría (el primer usuario se crea con <see cref="UsuarioCreacionId"/> nulo).
/// </summary>
public class Usuario
{
    public Guid Id { get; set; }

    public string NombreUsuario { get; set; } = string.Empty;
    public string HashContrasena { get; set; } = string.Empty;
    public string Nombres { get; set; } = string.Empty;
    public string Apellidos { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string CodigoEmpleado { get; set; } = string.Empty;
    public bool Activo { get; set; } = true;
    public DateTime? FechaUltimoAcceso { get; set; }
    public int IntentosFallidos { get; set; }
    public DateTime? FechaBloqueo { get; set; }

    // Auditoría
    public DateTime FechaCreacion { get; set; } = DateTime.UtcNow;
    public Guid? UsuarioCreacionId { get; set; }
    public Usuario? UsuarioCreacion { get; set; }
    public DateTime? FechaModificacion { get; set; }
    public Guid? UsuarioModificacionId { get; set; }
    public Usuario? UsuarioModificacion { get; set; }

    public ICollection<UsuarioRol> UsuariosRoles { get; set; } = new List<UsuarioRol>();
}
