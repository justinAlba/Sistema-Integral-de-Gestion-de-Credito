namespace SIGEC.Domain.Entities;

/// <summary>
/// El mantenimiento en sí: por cada par (tipo de cargo/seguro, empresa proveedora), el
/// porcentaje que se aplica sobre el capital del préstamo. Único por (TipoCargoSeguroId,
/// EmpresaProveedoraId). Ver <see cref="ProductoCargoSeguro"/> para qué configuraciones son la
/// predefinición de cada producto, y <see cref="Seguro"/>/<see cref="Cargo"/> para cómo se
/// aplica a una condición concreta.
/// </summary>
public class ConfiguracionCargoSeguro
{
    public int Id { get; set; }

    public int TipoCargoSeguroId { get; set; }
    public TipoCargoSeguro TipoCargoSeguro { get; set; } = null!;

    public int EmpresaProveedoraId { get; set; }
    public EmpresaProveedora EmpresaProveedora { get; set; } = null!;

    /// <summary>Porcentaje aplicado una vez sobre el capital del préstamo; el resultado se
    /// prorratea en partes iguales entre las cuotas del plazo. Ver docs/PLAN-Productos-Cargos-Roles.md §2.</summary>
    public decimal Porcentaje { get; set; }

    public bool Activo { get; set; } = true;
    public DateTime FechaCreacion { get; set; } = DateTime.UtcNow;

    public ICollection<ProductoCargoSeguro> Productos { get; set; } = new List<ProductoCargoSeguro>();
}
