namespace SIGEC.Domain.Entities;

/// <summary>Perfil funcional. Catálogo. Filas semilla: ANALISTA, SUPERVISOR,
/// OFICIAL_CREDITO, COMITE, ADMINISTRADOR.</summary>
public class Rol
{
    public int Id { get; set; }
    public string Codigo { get; set; } = string.Empty;
    public string Nombre { get; set; } = string.Empty;
    public string? Descripcion { get; set; }
    public bool Activo { get; set; } = true;

    public ICollection<RolPermiso> RolesPermisos { get; set; } = new List<RolPermiso>();
    public ICollection<UsuarioRol> UsuariosRoles { get; set; } = new List<UsuarioRol>();
}
