namespace SIGEC.Domain.Entities;

/// <summary>
/// Auditoría de cada intento de validación de cédula, no sólo el exitoso.
/// <see cref="ClienteId"/> es nulo cuando la validación ocurre antes de crear
/// el expediente (paso previo del flujo de solicitud).
/// </summary>
public class ValidacionCedula
{
    public Guid Id { get; set; }

    public Guid? ClienteId { get; set; }
    public Cliente? Cliente { get; set; }

    public string NumeroCedula { get; set; } = string.Empty;
    public bool DigitoVerificadorValido { get; set; }
    public bool ConsultaJceRealizada { get; set; }
    public bool? VigenteEnJce { get; set; }
    public string? RespuestaCruda { get; set; }

    /// <summary>'LOCAL' | 'JCE'.</summary>
    public string Proveedor { get; set; } = string.Empty;

    public DateTime FechaConsulta { get; set; } = DateTime.UtcNow;

    // Auditoría
    public DateTime FechaCreacion { get; set; } = DateTime.UtcNow;
    public Guid? UsuarioCreacionId { get; set; }
    public Usuario? UsuarioCreacion { get; set; }
    public DateTime? FechaModificacion { get; set; }
    public Guid? UsuarioModificacionId { get; set; }
    public Usuario? UsuarioModificacion { get; set; }
}
