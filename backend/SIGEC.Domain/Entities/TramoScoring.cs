using SIGEC.Domain.Enums;

namespace SIGEC.Domain.Entities;

/// <summary>
/// Convierte el valor crudo de una <see cref="VariableScoring"/> en puntos.
/// Intervalos [LimiteInferior, LimiteSuperior): inferior inclusivo, superior
/// exclusivo. Los tramos categóricos no usan límites — <see cref="ValorCategorico"/> en su lugar.
/// La cobertura completa y ausencia de solapamiento entre tramos de una misma
/// variable se valida al publicar la versión del modelo, en el dominio C#:
/// es una regla sobre el CONJUNTO de tramos, no expresable como CHECK de fila.
/// </summary>
public class TramoScoring
{
    public Guid Id { get; set; }

    public Guid VariableScoringId { get; set; }
    public VariableScoring VariableScoring { get; set; } = null!;

    public TipoTramo Tipo { get; set; }

    /// <summary>Inicio del rango, inclusivo. NULL en tramos categóricos.</summary>
    public decimal? LimiteInferior { get; set; }

    /// <summary>Fin del rango, exclusivo. NULL = sin techo.</summary>
    public decimal? LimiteSuperior { get; set; }

    /// <summary>Valor exacto que empareja, en tramos categóricos.</summary>
    public string? ValorCategorico { get; set; }

    /// <summary>Lectura que ve el analista.</summary>
    public string Etiqueta { get; set; } = string.Empty;

    public decimal Puntaje { get; set; }
    public int Orden { get; set; }
}
