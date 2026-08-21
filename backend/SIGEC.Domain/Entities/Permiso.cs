namespace SIGEC.Domain.Entities;

/// <summary>
/// Catálogo granular de acciones. La autorización es por permiso, no por rol.
/// Filas semilla: Evaluacion.Ver, Evaluacion.Evaluar, Evaluacion.Sobrescribir,
/// Evaluacion.Decidir, Modelo.Configurar, Buro.Consultar, Desembolso.Autorizar,
/// Catalogos.Administrar, Usuarios.Administrar.
/// </summary>
public class Permiso
{
    public int Id { get; set; }
    public string Codigo { get; set; } = string.Empty;
    public string Nombre { get; set; } = string.Empty;

    /// <summary>Módulo al que pertenece, para agrupar en pantalla.</summary>
    public string Modulo { get; set; } = string.Empty;
    public string? Descripcion { get; set; }
    public bool Activo { get; set; } = true;

    public ICollection<RolPermiso> RolesPermisos { get; set; } = new List<RolPermiso>();
}
