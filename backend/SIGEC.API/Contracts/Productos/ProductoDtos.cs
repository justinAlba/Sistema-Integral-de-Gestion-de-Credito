using System.ComponentModel.DataAnnotations;
using SIGEC.Domain.Entities;

namespace SIGEC.API.Contracts.Productos;

public record ProductoCargoSeguroDto(
    int Id, int ConfiguracionCargoSeguroId, string TipoCargoSeguroNombre, bool EsSeguro,
    string EmpresaProveedoraNombre, decimal Porcentaje, bool Obligatorio, bool Activo);

public record ProductoDto(
    int Id, string Codigo, string Nombre, bool Activo,
    decimal MontoMinimo, decimal MontoMaximo, int PlazoMinimoMeses, int PlazoMaximoMeses,
    decimal TasaAnualDefecto, decimal TasaMoratoriaDefecto, bool ExigeGarantia, bool AdmiteInicial,
    decimal PuntajeScoring, IReadOnlyList<ProductoCargoSeguroDto> CargosSeguros);

public class CrearProductoRequest
{
    [Required, MaxLength(30)]
    public string Codigo { get; set; } = string.Empty;

    [Required, MaxLength(100)]
    public string Nombre { get; set; } = string.Empty;

    [Range(0.01, double.MaxValue)]
    public decimal MontoMinimo { get; set; }

    [Range(0.01, double.MaxValue)]
    public decimal MontoMaximo { get; set; }

    [Range(1, int.MaxValue)]
    public int PlazoMinimoMeses { get; set; }

    [Range(1, int.MaxValue)]
    public int PlazoMaximoMeses { get; set; }

    [Range(0, 100)]
    public decimal TasaAnualDefecto { get; set; }

    [Range(0, 100)]
    public decimal TasaMoratoriaDefecto { get; set; }

    public bool ExigeGarantia { get; set; }
    public bool AdmiteInicial { get; set; }

    [Range(0, double.MaxValue)]
    public decimal PuntajeScoring { get; set; }
}

public class ActualizarProductoRequest : CrearProductoRequest
{
}

/// <summary>Un ítem de la predefinición de cargos/seguros de un producto (mismo patrón "reemplaza
/// el set completo" que ya usa ActualizarPermisosRolRequest).</summary>
public class ProductoCargoSeguroItem
{
    public int ConfiguracionCargoSeguroId { get; set; }
    public bool Obligatorio { get; set; }
}

public class ActualizarCargosSegurosProductoRequest
{
    public List<ProductoCargoSeguroItem> Items { get; set; } = [];
}

public static class ProductoMappingExtensions
{
    public static ProductoCargoSeguroDto ToDto(this ProductoCargoSeguro pcs) => new(
        pcs.Id, pcs.ConfiguracionCargoSeguroId, pcs.ConfiguracionCargoSeguro.TipoCargoSeguro.Nombre,
        pcs.ConfiguracionCargoSeguro.TipoCargoSeguro.EsSeguro, pcs.ConfiguracionCargoSeguro.EmpresaProveedora.Nombre,
        pcs.ConfiguracionCargoSeguro.Porcentaje, pcs.Obligatorio, pcs.Activo);

    public static ProductoDto ToDto(this TipoProducto p) => new(
        p.Id, p.Codigo, p.Nombre, p.Activo,
        p.MontoMinimo, p.MontoMaximo, p.PlazoMinimoMeses, p.PlazoMaximoMeses,
        p.TasaAnualDefecto, p.TasaMoratoriaDefecto, p.ExigeGarantia, p.AdmiteInicial,
        p.PuntajeScoring,
        p.CargosSeguros.Where(cs => cs.Activo).Select(cs => cs.ToDto()).ToList());
}
