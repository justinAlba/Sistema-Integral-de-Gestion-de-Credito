namespace SIGEC.Domain.Entities;

/// <summary>
/// Catálogo de situaciones laborales. Filas semilla: ESTABLE (10), REGULAR (6),
/// DEFICIENTE (0). Nótese que esto es distinto del enum de dominio
/// <see cref="SituacionLaboral"/>, que es otra clasificación (ver Enums).
/// </summary>
public class SituacionLaboralCatalogo
{
    public int Id { get; set; }
    public string Codigo { get; set; } = string.Empty;
    public string Nombre { get; set; } = string.Empty;
    public bool Activo { get; set; } = true;

    /// <summary>Puntos del indicador Situación Laboral.</summary>
    public decimal PuntajeScoring { get; set; }

    /// <summary>Antigüedad mínima que define la categoría.</summary>
    public decimal? AniosMinimos { get; set; }
}
