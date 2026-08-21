using SIGEC.Domain.Enums;

namespace SIGEC.Domain.Entities;

/// <summary>
/// Cabecera de la solicitud de crédito. Las condiciones (monto, plazo, tasa…)
/// viven en <see cref="CondicionCredito"/> (1:N: solicitada, recomendada,
/// aprobada, ajustada), no aquí.
/// </summary>
public class Solicitud
{
    public Guid Id { get; set; }

    public string NumeroSolicitud { get; set; } = string.Empty;

    public Guid ClienteId { get; set; }
    public Cliente Cliente { get; set; } = null!;

    public int TipoProductoId { get; set; }
    public TipoProducto TipoProducto { get; set; } = null!;

    public int DestinoCreditoId { get; set; }
    public DestinoCredito DestinoCredito { get; set; } = null!;

    public int? ClasificacionPrestamoId { get; set; }
    public ClasificacionPrestamo? ClasificacionPrestamo { get; set; }

    public EstadoSolicitud Estado { get; set; } = EstadoSolicitud.Temporal;
    public DateTime FechaSolicitud { get; set; } = DateTime.UtcNow;

    public Guid? AnalistaAsignadoId { get; set; }
    public Usuario? AnalistaAsignado { get; set; }

    public string? NotasAdicionales { get; set; }

    /// <summary>Razón de rechazo elegida del catálogo configurable. Obligatoria cuando <see cref="Estado"/> es Rechazada.</summary>
    public int? RazonRechazoId { get; set; }
    public RazonRechazo? RazonRechazo { get; set; }

    /// <summary>Detalle libre que amplía <see cref="RazonRechazo"/>. Obligatorio cuando <see cref="Estado"/> es Rechazada.</summary>
    public string? MotivoRechazo { get; set; }

    public DateTime? FechaDecision { get; set; }
    public Guid? UsuarioDecisionId { get; set; }
    public Usuario? UsuarioDecision { get; set; }

    // Auditoría
    public DateTime FechaCreacion { get; set; } = DateTime.UtcNow;
    public Guid? UsuarioCreacionId { get; set; }
    public Usuario? UsuarioCreacion { get; set; }
    public DateTime? FechaModificacion { get; set; }
    public Guid? UsuarioModificacionId { get; set; }
    public Usuario? UsuarioModificacion { get; set; }

    // Relaciones
    public ICollection<CondicionCredito> CondicionesCredito { get; set; } = new List<CondicionCredito>();
    public ICollection<Documento> Documentos { get; set; } = new List<Documento>();
    public ICollection<RelacionadoSolicitud> Relacionados { get; set; } = new List<RelacionadoSolicitud>();
    public ICollection<Garantia> Garantias { get; set; } = new List<Garantia>();
}
