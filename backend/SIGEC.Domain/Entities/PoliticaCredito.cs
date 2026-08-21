namespace SIGEC.Domain.Entities;

/// <summary>
/// Parámetros de decisión, versionados como el modelo de scoring. Sin esto no
/// se puede saber contra qué umbral se juzgó una evaluación antigua.
/// </summary>
public class PoliticaCredito
{
    public Guid Id { get; set; }

    public int NumeroVersion { get; set; }

    /// <summary>Sólo una en 1. Índice único filtrado.</summary>
    public bool EsVigente { get; set; }

    /// <summary>Porcentaje mínimo del score para aprobar.</summary>
    public decimal UmbralAprobacion { get; set; }

    /// <summary>Puntos aplicables mínimos para permitir aprobación automática.</summary>
    public decimal MinimoBaseEvaluable { get; set; }

    /// <summary>Tope de cuota sobre ingreso bruto del grupo.</summary>
    public decimal PorcentajeMaxEndeudamiento { get; set; }

    /// <summary>Tope de cuota sobre capacidad residual.</summary>
    public decimal PorcentajeMaxComprometible { get; set; }

    /// <summary>Techo del factor de destino. 1.0000 desactiva el bono. Rige tanto la derivación
    /// de <see cref="DestinoCredito.FactorCapacidad"/> a partir de sus atributos como el tope de
    /// seguridad que se vuelve a aplicar al calcular la capacidad de pago de una solicitud.</summary>
    public decimal FactorDestinoMaximo { get; set; } = 1.05m;

    /// <summary>Piso del factor de destino — mismo alcance que <see cref="FactorDestinoMaximo"/>.</summary>
    public decimal FactorDestinoMinimo { get; set; } = 0.90m;

    /// <summary>Punto de partida de la fórmula de derivación, antes de aplicar los ajustes.
    /// Ver <c>CalculadoraFactorCapacidadDestino</c> (docs/PLAN-Motor-Capacidad-Pago.md §4.4).</summary>
    public decimal FactorCapacidadBase { get; set; } = 1.00m;

    /// <summary>Ajuste si el bien se aprecia Y sirve de garantía a la vez (ambos, no uno solo).</summary>
    public decimal AjusteFactorAprecioGarantia { get; set; } = 0.05m;

    /// <summary>Ajuste si el destino es productivo (genera ingreso dentro del plazo).</summary>
    public decimal AjusteFactorProductivo { get; set; } = 0.05m;

    /// <summary>Ajuste si el destino genera gastos recurrentes (seguro, combustible, etc.).</summary>
    public decimal AjusteFactorGastosRecurrentes { get; set; } = -0.05m;

    /// <summary>Ajuste si el bien se consume (no queda bien alguno).</summary>
    public decimal AjusteFactorConsume { get; set; } = -0.05m;

    /// <summary>Ajuste si el gasto es discrecional (aplazable sin consecuencia).</summary>
    public decimal AjusteFactorDiscrecional { get; set; } = -0.03m;

    /// <summary>Días que vale una consulta de buró.</summary>
    public int VigenciaBuroDias { get; set; } = 30;

    public DateTime FechaVigenciaDesde { get; set; } = DateTime.UtcNow;

    /// <summary>NULL = vigente.</summary>
    public DateTime? FechaVigenciaHasta { get; set; }

    /// <summary>Por qué cambió el criterio respecto a la versión anterior. NULL sólo en la v1 sembrada.</summary>
    public string? MotivoCambio { get; set; }

    // Auditoría
    public DateTime FechaCreacion { get; set; } = DateTime.UtcNow;
    public Guid? UsuarioCreacionId { get; set; }
    public Usuario? UsuarioCreacion { get; set; }
    public DateTime? FechaModificacion { get; set; }
    public Guid? UsuarioModificacionId { get; set; }
    public Usuario? UsuarioModificacion { get; set; }
}
