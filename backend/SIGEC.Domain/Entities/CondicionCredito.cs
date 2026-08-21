using SIGEC.Domain.Enums;

namespace SIGEC.Domain.Entities;

/// <summary>
/// Conjunto de condiciones de una solicitud (1:N con <see cref="Solicitud"/>):
/// solicitada, recomendada, aprobada, ajustada. Elimina la repetición de
/// columnas entre Solicitudes y Prestamos del modelo anterior.
/// </summary>
public class CondicionCredito
{
    public Guid Id { get; set; }

    public Guid SolicitudId { get; set; }
    public Solicitud Solicitud { get; set; } = null!;

    public TipoCondicionCredito Tipo { get; set; }
    public decimal Monto { get; set; }
    public int PlazoMeses { get; set; }
    public decimal TasaAnual { get; set; }
    public decimal TasaMoratoria { get; set; }
    public MetodoAmortizacion MetodoAmortizacion { get; set; } = MetodoAmortizacion.Frances;
    public Periodicidad Periodicidad { get; set; } = Periodicidad.Mensual;
    public decimal MontoInicial { get; set; }
    public bool IncluyeSeguro { get; set; }
    public decimal ComisionPorcentaje { get; set; }
    public int DiasGracia { get; set; }
    public int? DiaPago { get; set; }
    public decimal? CuotaCalculada { get; set; }
    public DateOnly? FechaInicioPrevista { get; set; }

    /// <summary>Condiciones renegociadas fuera de la política estándar del producto (plazo, tasa
    /// o comisión ajustados manualmente). Bandera de auditoría/reporte — no altera el cálculo de
    /// la cuota. Validado contra "Flexibilizado" del formulario de condiciones de Advansys.</summary>
    public bool Flexibilizado { get; set; }

    /// <summary>Línea de crédito revolvente en vez de préstamo cerrado a plazo fijo. Bandera de
    /// clasificación/reporte — no cambia por sí sola el motor de amortización. Validado contra
    /// "Línea de crédito" del formulario de condiciones de Advansys.</summary>
    public bool EsLineaCredito { get; set; }

    // Auditoría
    public DateTime FechaCreacion { get; set; } = DateTime.UtcNow;
    public Guid? UsuarioCreacionId { get; set; }
    public Usuario? UsuarioCreacion { get; set; }
    public DateTime? FechaModificacion { get; set; }
    public Guid? UsuarioModificacionId { get; set; }
    public Usuario? UsuarioModificacion { get; set; }

    // Relaciones
    public Seguro? Seguro { get; set; }
    public ICollection<Cargo> Cargos { get; set; } = new List<Cargo>();
    public ICollection<Amortizacion> Amortizaciones { get; set; } = new List<Amortizacion>();
}
