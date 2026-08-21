using SIGEC.Domain.Enums;

namespace SIGEC.Domain.Entities;

/// <summary>
/// Cabecera del scoring de una solicitud. Antes se llamaba
/// EvaluacionesCapacidadPago, nombre que colisionaba con el cálculo de
/// capacidad (<see cref="Entities.CapacidadPago"/>). Congela el modelo y la
/// política vigentes AL ABRIR, para que la evaluación sea reproducible aunque
/// el modelo cambie después.
/// </summary>
public class Evaluacion
{
    public Guid Id { get; set; }

    /// <summary>Consecutivo visible, p. ej. EVA-2026-00389.</summary>
    public string NumeroEvaluacion { get; set; } = string.Empty;

    public Guid SolicitudId { get; set; }
    public Solicitud Solicitud { get; set; } = null!;

    /// <summary>Modelo congelado al abrir la evaluación.</summary>
    public Guid ModeloScoringId { get; set; }
    public ModeloScoring ModeloScoring { get; set; } = null!;

    /// <summary>Política congelada al abrir la evaluación.</summary>
    public Guid PoliticaCreditoId { get; set; }
    public PoliticaCredito PoliticaCredito { get; set; } = null!;

    public Guid? CapacidadPagoId { get; set; }
    public CapacidadPago? CapacidadPago { get; set; }

    /// <summary>Su fecha determina si la evaluación está vencida (derivado, no persistido).</summary>
    public Guid? ConsultaBuroId { get; set; }
    public ConsultaBuro? ConsultaBuro { get; set; }

    /// <summary>Banda resultante. NULL mientras la evaluación no esté completa.</summary>
    public Guid? BandaRiesgoId { get; set; }
    public BandaRiesgo? BandaRiesgo { get; set; }

    /// <summary>El estado Vencida no se persiste: se deriva de la fecha del buró en tiempo de lectura.</summary>
    public EstadoEvaluacion Estado { get; set; } = EstadoEvaluacion.SinEvaluar;

    /// <summary>Suma de puntos de las variables resueltas.</summary>
    public decimal PuntajeObtenido { get; set; }

    /// <summary>Suma de máximos de las variables activas y aplicables.</summary>
    public decimal MaximoAplicable { get; set; }

    /// <summary>PuntajeObtenido / MaximoAplicable × 100. El umbral y las bandas se leen sobre este porcentaje.</summary>
    public decimal Porcentaje { get; set; }

    /// <summary>Numerador de la completitud.</summary>
    public int VariablesResueltas { get; set; }

    /// <summary>Denominador de la completitud.</summary>
    public int VariablesAplicables { get; set; }

    /// <summary>Si Porcentaje ≥ UmbralAprobacion de la política.</summary>
    public bool Aprobado { get; set; }

    /// <summary>0 si MaximoAplicable &lt; MinimoBaseEvaluable de la política.</summary>
    public bool PermiteAprobacionAutomatica { get; set; }

    public Guid AnalistaId { get; set; }
    public Usuario Analista { get; set; } = null!;

    /// <summary>Momento del congelamiento de versiones (modelo y política).</summary>
    public DateTime FechaApertura { get; set; } = DateTime.UtcNow;

    public DateTime? FechaCierre { get; set; }
    public string? Observaciones { get; set; }

    // Auditoría
    public DateTime FechaCreacion { get; set; } = DateTime.UtcNow;
    public Guid? UsuarioCreacionId { get; set; }
    public Usuario? UsuarioCreacion { get; set; }
    public DateTime? FechaModificacion { get; set; }
    public Guid? UsuarioModificacionId { get; set; }
    public Usuario? UsuarioModificacion { get; set; }

    // Relaciones
    public ICollection<DetalleEvaluacion> Detalles { get; set; } = new List<DetalleEvaluacion>();
}
