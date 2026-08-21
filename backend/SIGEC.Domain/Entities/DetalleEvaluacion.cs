using SIGEC.Domain.Enums;

namespace SIGEC.Domain.Entities;

/// <summary>
/// Desglose por variable de una evaluación. Guarda snapshots a propósito: una
/// evaluación debe reimprimirse idéntica dentro de cinco años aunque el modelo
/// cambie después.
/// </summary>
public class DetalleEvaluacion
{
    public Guid Id { get; set; }

    public Guid EvaluacionId { get; set; }
    public Evaluacion Evaluacion { get; set; } = null!;

    public Guid VariableScoringId { get; set; }
    public VariableScoring VariableScoring { get; set; } = null!;

    /// <summary>Tramo que aplicó. NULL si no aplica o no se resolvió.</summary>
    public Guid? TramoScoringId { get; set; }
    public TramoScoring? TramoScoring { get; set; }

    /// <summary>
    /// Decide si la variable entra al denominador del porcentaje: Resuelta
    /// (suma y cuenta), Ausente (0 pts y cuenta, penaliza), NoAplica (sale
    /// del denominador), SinEspecificar.
    /// </summary>
    public EstadoResolucionVariable EstadoResolucion { get; set; }

    /// <summary>Valor en su unidad natural. Snapshot.</summary>
    public string? ValorCrudo { get; set; }

    /// <summary>Valor tal como se muestra.</summary>
    public string? ValorFormateado { get; set; }

    /// <summary>Lectura del tramo aplicado. Snapshot.</summary>
    public string? EtiquetaTramo { get; set; }

    public decimal PuntajeObtenido { get; set; }

    /// <summary>Máximo de la variable al momento de evaluar. Snapshot.</summary>
    public decimal PuntajeMaximo { get; set; }

    /// <summary>Por qué no aplica. Se muestra al analista en vez de un cero.</summary>
    public string? MotivoNoAplica { get; set; }

    /// <summary>Términos visibles del cálculo, p. ej. "(11,895.00 / 292,985.00) = 4.06%".</summary>
    public string? JustificacionCalculo { get; set; }

    public bool FueSobrescrito { get; set; }

    /// <summary>Si la variable es de resolución manual.</summary>
    public bool EsManual { get; set; }

    // Relaciones
    public ICollection<SobrescrituraEvaluacion> Sobrescrituras { get; set; } = new List<SobrescrituraEvaluacion>();
}
