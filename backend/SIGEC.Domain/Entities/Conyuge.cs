namespace SIGEC.Domain.Entities;

/// <summary>
/// Datos del cónyuge (1:1 opcional, clave primaria = <see cref="ClienteId"/>).
/// Sólo relevante si el <see cref="Cliente.EstadoCivil"/> es Casado o UnionLibre.
/// Si el cónyuge también es socio de la cooperativa, <see cref="ConyugeClienteId"/>
/// lo enlaza a su propio expediente.
/// </summary>
public class Conyuge
{
    public Guid ClienteId { get; set; }
    public Cliente Cliente { get; set; } = null!;

    public Guid? ConyugeClienteId { get; set; }
    public Cliente? ConyugeCliente { get; set; }

    public string Nombres { get; set; } = string.Empty;
    public string Apellidos { get; set; } = string.Empty;
    public string? NumeroDocumento { get; set; }
    public string? Telefono { get; set; }
    public string? Ocupacion { get; set; }
    public decimal? IngresoMensual { get; set; }

    // Auditoría
    public DateTime FechaCreacion { get; set; } = DateTime.UtcNow;
    public Guid? UsuarioCreacionId { get; set; }
    public Usuario? UsuarioCreacion { get; set; }
    public DateTime? FechaModificacion { get; set; }
    public Guid? UsuarioModificacionId { get; set; }
    public Usuario? UsuarioModificacion { get; set; }
}
