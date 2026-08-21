using SIGEC.Domain.Enums;

namespace SIGEC.Domain.Entities;

/// <summary>Póliza asociada a un conjunto de condiciones (1:1).</summary>
public class Seguro
{
    public Guid Id { get; set; }

    public Guid CondicionCreditoId { get; set; }
    public CondicionCredito CondicionCredito { get; set; } = null!;

    public TipoSeguro TipoSeguro { get; set; }
    public string? Aseguradora { get; set; }
    public string? NumeroPoliza { get; set; }
    public decimal PrimaMensual { get; set; }
    public decimal? SumaAsegurada { get; set; }
    public DateOnly? FechaVencimiento { get; set; }

    /// <summary>Si la prima vino calculada desde el mantenimiento (capital × % / plazo) en vez de
    /// tecleada a mano — trazabilidad del origen. Null cuando se capturó manual.</summary>
    public int? ConfiguracionCargoSeguroId { get; set; }
    public ConfiguracionCargoSeguro? ConfiguracionCargoSeguro { get; set; }

    // Auditoría
    public DateTime FechaCreacion { get; set; } = DateTime.UtcNow;
    public Guid? UsuarioCreacionId { get; set; }
    public Usuario? UsuarioCreacion { get; set; }
    public DateTime? FechaModificacion { get; set; }
    public Guid? UsuarioModificacionId { get; set; }
    public Usuario? UsuarioModificacion { get; set; }
}
