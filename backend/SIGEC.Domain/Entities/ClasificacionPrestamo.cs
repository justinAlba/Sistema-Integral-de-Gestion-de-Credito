namespace SIGEC.Domain.Entities;

/// <summary>Clasificación de riesgo regulatoria. Sustituye el VARCHAR(50)
/// marcado como "placeholder" en el modelo anterior.</summary>
public class ClasificacionPrestamo
{
    public int Id { get; set; }
    public string Codigo { get; set; } = string.Empty;
    public string Nombre { get; set; } = string.Empty;
    public bool Activo { get; set; } = true;

    /// <summary>Mora mínima de la categoría.</summary>
    public int DiasMoraDesde { get; set; }

    /// <summary>Mora máxima. Nulo = sin techo.</summary>
    public int? DiasMoraHasta { get; set; }

    /// <summary>Provisión exigida.</summary>
    public decimal PorcentajeProvision { get; set; }

    /// <summary>
    /// % de la provisión que se considera cubierto por garantía — dimensión regulatoria
    /// distinta de <see cref="PorcentajeProvision"/> (validado contra datos reales de
    /// producción de una cooperativa real, ver docs/PLAN-MEJORA-SIGEC-desde-Advansys.md §3;
    /// no se tocaron los valores de <see cref="DiasMoraDesde"/>/<see cref="DiasMoraHasta"/>/
    /// <see cref="PorcentajeProvision"/> porque cuál tabla de bandas es la vigente para esta
    /// institución sigue pendiente de confirmar con negocio/cumplimiento). Nulo = sin
    /// configurar todavía.
    /// </summary>
    public decimal? PorcentajeCubierto { get; set; }
}
