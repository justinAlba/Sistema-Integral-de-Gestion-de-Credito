using SIGEC.Domain.Enums;

namespace SIGEC.Domain.Entities;

/// <summary>
/// Banda de riesgo del modelo, sobre el porcentaje obtenido/máximo aplicable.
/// PK propia: antes la FK iba contra NumeroVersion del modelo.
/// </summary>
public class BandaRiesgo
{
    public Guid Id { get; set; }

    public Guid ModeloScoringId { get; set; }
    public ModeloScoring ModeloScoring { get; set; } = null!;

    public string Nombre { get; set; } = string.Empty;

    /// <summary>Inicio del rango, inclusivo.</summary>
    public decimal PorcentajeDesde { get; set; }

    /// <summary>Fin del rango. La última banda llega a 100.</summary>
    public decimal PorcentajeHasta { get; set; }

    public DecisionBanda Decision { get; set; }

    /// <summary>Color de presentación, siempre acompañado de texto.</summary>
    public string? Color { get; set; }
}
