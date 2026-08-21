namespace SIGEC.Domain.Entities;

/// <summary>
/// Producto de crédito ofertado, con sus límites. Los límites acotan lo que
/// la recomendación puede proponer.
/// </summary>
public class TipoProducto
{
    public int Id { get; set; }
    public string Codigo { get; set; } = string.Empty;
    public string Nombre { get; set; } = string.Empty;
    public bool Activo { get; set; } = true;

    public decimal MontoMinimo { get; set; }
    public decimal MontoMaximo { get; set; }
    public int PlazoMinimoMeses { get; set; }
    public int PlazoMaximoMeses { get; set; }
    public decimal TasaAnualDefecto { get; set; }

    /// <summary>Tasa moratoria anual por defecto del producto — precarga
    /// <see cref="CondicionCredito.TasaMoratoria"/> al armar una condición nueva.</summary>
    public decimal TasaMoratoriaDefecto { get; set; }

    /// <summary>Si la garantía es obligatoria. Determina si el indicador
    /// Scoring de Garantía aplica.</summary>
    public bool ExigeGarantia { get; set; }

    /// <summary>Si admite inicial. Determina si el indicador Valor de Inicial
    /// aplica.</summary>
    public bool AdmiteInicial { get; set; }

    /// <summary>Puntos del indicador Tipo Producto Scoring.</summary>
    public decimal PuntajeScoring { get; set; }

    /// <summary>Cargos/seguros predefinidos para este producto (mantenimiento — ver
    /// docs/PLAN-Productos-Cargos-Roles.md §2).</summary>
    public ICollection<ProductoCargoSeguro> CargosSeguros { get; set; } = new List<ProductoCargoSeguro>();
}
