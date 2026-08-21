namespace SIGEC.Domain.Entities;

/// <summary>Grupo A/B/C/D del modelo semilla (pesos 35/35/20/10).</summary>
public class GrupoIndicador
{
    public Guid Id { get; set; }

    public Guid ModeloScoringId { get; set; }
    public ModeloScoring ModeloScoring { get; set; } = null!;

    public char Letra { get; set; }
    public decimal PuntajeMaximo { get; set; }
    public int Orden { get; set; }

    /// <summary>Qué mide el grupo.</summary>
    public string? Descripcion { get; set; }

    // Relaciones
    public ICollection<VariableScoring> VariablesScoring { get; set; } = new List<VariableScoring>();
}
