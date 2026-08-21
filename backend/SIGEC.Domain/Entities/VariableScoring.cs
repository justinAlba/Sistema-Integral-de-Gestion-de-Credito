using SIGEC.Domain.Enums;

namespace SIGEC.Domain.Entities;

/// <summary>
/// Uno de los ~14 indicadores del modelo semilla. Es la tabla que hace
/// configurable el motor: la aplicabilidad la decide <see cref="ReglaAplicabilidad"/>,
/// nunca el analista a mano.
/// </summary>
public class VariableScoring
{
    public Guid Id { get; set; }

    public Guid ModeloScoringId { get; set; }
    public ModeloScoring ModeloScoring { get; set; } = null!;

    public Guid GrupoIndicadorId { get; set; }
    public GrupoIndicador GrupoIndicador { get; set; } = null!;

    public int OrigenDatoId { get; set; }
    public OrigenDato OrigenDato { get; set; } = null!;

    /// <summary>Código estable que el resolver identifica (p. ej. SCORE_CREDITO).</summary>
    public string Codigo { get; set; } = string.Empty;

    public string Nombre { get; set; } = string.Empty;

    /// <summary>Explicación visible al analista al evaluar.</summary>
    public string? Descripcion { get; set; }

    public decimal PuntajeMaximo { get; set; }

    public TipoResolucionVariable TipoResolucion { get; set; }

    /// <summary>Decide si los tramos son rangos u opciones.</summary>
    public TipoDatoVariable TipoDato { get; set; }

    /// <summary>Unidad del valor crudo, para mostrarla junto al dato (p. ej. "puntos (150–950)").</summary>
    public string? UnidadNatural { get; set; }

    public ReglaAplicabilidad ReglaAplicabilidad { get; set; } = ReglaAplicabilidad.Siempre;

    /// <summary>Candado a nivel de modelo. El otro candado es el permiso del rol.</summary>
    public bool PermiteSobrescritura { get; set; }

    public bool Activa { get; set; } = true;
    public int Orden { get; set; }

    // Relaciones
    public ICollection<TramoScoring> Tramos { get; set; } = new List<TramoScoring>();
}
