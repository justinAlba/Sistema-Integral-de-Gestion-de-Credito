namespace SIGEC.Domain.Entities;

/// <summary>
/// Cabecera de una consulta al buró de crédito. Vigencia de 30 días (parámetro
/// de política): dentro de ese plazo se reutiliza en vez de volver a consultar.
/// </summary>
public class ConsultaBuro
{
    public Guid Id { get; set; }

    public Guid ClienteId { get; set; }
    public Cliente Cliente { get; set; } = null!;

    public Guid SolicitudId { get; set; }
    public Solicitud Solicitud { get; set; } = null!;

    public Guid ConsentimientoId { get; set; }
    public ConsentimientoBuro Consentimiento { get; set; } = null!;

    /// <summary>'SIMULADO' o 'DATACREDITO'. La UI muestra el origen del dato.</summary>
    public string Proveedor { get; set; } = "SIMULADO";

    /// <summary>Escala DataCrédito 150–950, mayor = menor riesgo. No confundir con la escala 0–100 del modelo interno.</summary>
    public int Score { get; set; }

    public DateTime FechaConsulta { get; set; } = DateTime.UtcNow;

    public int MonedaLocalId { get; set; }
    public Moneda MonedaLocal { get; set; } = null!;

    /// <summary>Tasa aplicada para convertir US$ a RD$. Se congela aquí para que un recálculo posterior sea reproducible.</summary>
    public decimal TasaCambio { get; set; } = 1.0000m;

    /// <summary>Payload íntegro del proveedor, para reprocesar sin reconsultar.</summary>
    public string? RespuestaCruda { get; set; }

    /// <summary>Cuentas reportadas. Denormalizado para listados.</summary>
    public int CantidadCuentas { get; set; }

    // Auditoría
    public DateTime FechaCreacion { get; set; } = DateTime.UtcNow;
    public Guid? UsuarioCreacionId { get; set; }
    public Usuario? UsuarioCreacion { get; set; }
    public DateTime? FechaModificacion { get; set; }
    public Guid? UsuarioModificacionId { get; set; }
    public Usuario? UsuarioModificacion { get; set; }

    // Relaciones
    public ICollection<CuentaBuro> Cuentas { get; set; } = new List<CuentaBuro>();
}
