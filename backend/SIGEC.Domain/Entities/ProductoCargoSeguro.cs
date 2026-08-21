namespace SIGEC.Domain.Entities;

/// <summary>
/// Qué <see cref="ConfiguracionCargoSeguro"/> son la predefinición de un <see cref="TipoProducto"/>
/// — al armar una condición sobre ese producto, éstas son las opciones de cargo/seguro que se
/// ofrecen ya calculadas. <see cref="Obligatorio"/> marca las que no se pueden quitar (p. ej. un
/// seguro de desgravamen que la política exige para todo préstamo hipotecario).
/// </summary>
public class ProductoCargoSeguro
{
    public int Id { get; set; }

    public int TipoProductoId { get; set; }
    public TipoProducto TipoProducto { get; set; } = null!;

    public int ConfiguracionCargoSeguroId { get; set; }
    public ConfiguracionCargoSeguro ConfiguracionCargoSeguro { get; set; } = null!;

    public bool Obligatorio { get; set; }
    public bool Activo { get; set; } = true;
}
