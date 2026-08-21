namespace SIGEC.Domain.Entities;

/// <summary>
/// Checklist de documentos del expediente y/o de la solicitud. Al menos una
/// de <see cref="ClienteId"/> o <see cref="SolicitudId"/> debe estar presente
/// (CHECK a nivel de base de datos).
/// </summary>
public class Documento
{
    public Guid Id { get; set; }

    public Guid? ClienteId { get; set; }
    public Cliente? Cliente { get; set; }

    public Guid? SolicitudId { get; set; }
    public Solicitud? Solicitud { get; set; }

    public int TipoDocumentoId { get; set; }
    public TipoDocumento TipoDocumento { get; set; } = null!;

    public string? NombreArchivo { get; set; }
    public string? RutaAlmacenamiento { get; set; }
    public bool Requerido { get; set; } = true;
    public bool Adjuntado { get; set; }
    public DateTime? FechaAdjunto { get; set; }

    // Auditoría
    public DateTime FechaCreacion { get; set; } = DateTime.UtcNow;
    public Guid? UsuarioCreacionId { get; set; }
    public Usuario? UsuarioCreacion { get; set; }
    public DateTime? FechaModificacion { get; set; }
    public Guid? UsuarioModificacionId { get; set; }
    public Usuario? UsuarioModificacion { get; set; }
}
