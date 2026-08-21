using SIGEC.Domain.Enums;

namespace SIGEC.Domain.Entities;

/// <summary>
/// Empresa en la que el cliente participa (1:N). Relevante para el
/// expediente KYC y como fuente adicional de ingresos en el scoring.
/// </summary>
public class EmpresaParticipacion
{
    public Guid Id { get; set; }

    public Guid ClienteId { get; set; }
    public Cliente Cliente { get; set; } = null!;

    public string NombreEmpresa { get; set; } = string.Empty;
    public string? Rnc { get; set; }
    public TipoRelacionEmpresa TipoRelacion { get; set; }
    public decimal? PorcentajeParticipacion { get; set; }

    // Auditoría
    public DateTime FechaCreacion { get; set; } = DateTime.UtcNow;
    public Guid? UsuarioCreacionId { get; set; }
    public Usuario? UsuarioCreacion { get; set; }
    public DateTime? FechaModificacion { get; set; }
    public Guid? UsuarioModificacionId { get; set; }
    public Usuario? UsuarioModificacion { get; set; }
}
