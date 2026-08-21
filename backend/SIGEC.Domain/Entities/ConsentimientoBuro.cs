using SIGEC.Domain.Enums;

namespace SIGEC.Domain.Entities;

/// <summary>Consentimiento del cliente para consultar el buró de crédito — requisito bloqueante de la Ley 172-13.</summary>
public class ConsentimientoBuro
{
    public Guid Id { get; set; }

    public Guid ClienteId { get; set; }
    public Cliente Cliente { get; set; } = null!;

    public Guid SolicitudId { get; set; }
    public Solicitud Solicitud { get; set; } = null!;

    public MedioConsentimiento Medio { get; set; }
    public string? Alcance { get; set; }
    public DateTime FechaOtorgamiento { get; set; } = DateTime.UtcNow;
    public DateOnly? FechaVencimiento { get; set; }

    public Guid? DocumentoId { get; set; }
    public Documento? Documento { get; set; }

    public bool Revocado { get; set; }

    // Auditoría
    public DateTime FechaCreacion { get; set; } = DateTime.UtcNow;
    public Guid? UsuarioCreacionId { get; set; }
    public Usuario? UsuarioCreacion { get; set; }
    public DateTime? FechaModificacion { get; set; }
    public Guid? UsuarioModificacionId { get; set; }
    public Usuario? UsuarioModificacion { get; set; }
}
