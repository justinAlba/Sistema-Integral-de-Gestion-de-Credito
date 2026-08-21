namespace SIGEC.Domain.Entities;

/// <summary>Catálogo de grupos de garantía.</summary>
public class GrupoGarantia
{
    public int Id { get; set; }
    public string Codigo { get; set; } = string.Empty;
    public string Nombre { get; set; } = string.Empty;
    public bool Activo { get; set; } = true;

    /// <summary>Puntos del indicador Scoring de Garantía.</summary>
    public decimal PuntajeScoring { get; set; }

    /// <summary>Proporción mínima del monto que debe cubrir. Se valida al desembolsar.</summary>
    public decimal CoberturaMinima { get; set; } = 1.0000m;
}
