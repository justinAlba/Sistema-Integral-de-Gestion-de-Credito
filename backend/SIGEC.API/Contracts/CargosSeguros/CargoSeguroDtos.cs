using System.ComponentModel.DataAnnotations;
using SIGEC.Domain.Entities;

namespace SIGEC.API.Contracts.CargosSeguros;

public record EmpresaProveedoraDto(int Id, string Nombre, string? Rnc, string TipoEmpresa, bool Activo);

public record TipoCargoSeguroDto(int Id, string Codigo, string Nombre, bool EsSeguro, bool Activo);

public record ConfiguracionCargoSeguroDto(
    int Id, int TipoCargoSeguroId, string TipoCargoSeguroNombre, bool EsSeguro,
    int EmpresaProveedoraId, string EmpresaProveedoraNombre, decimal Porcentaje, bool Activo);

/// <summary>Previsualización del cálculo — capital × % / plazo (ver
/// docs/PLAN-Productos-Cargos-Roles.md §2), la misma fórmula que aplica el desembolso real.</summary>
public record CalculoCargoSeguroDto(int ConfiguracionCargoSeguroId, decimal Capital, int PlazoMeses, decimal Porcentaje, decimal MontoTotal, decimal MontoMensual);

public class CrearEmpresaProveedoraRequest
{
    [Required, MaxLength(150)]
    public string Nombre { get; set; } = string.Empty;

    [MaxLength(20)]
    public string? Rnc { get; set; }

    [Range(1, 3)]
    public int TipoEmpresa { get; set; } = 3;
}

public class CrearTipoCargoSeguroRequest
{
    [Required, MaxLength(30)]
    public string Codigo { get; set; } = string.Empty;

    [Required, MaxLength(100)]
    public string Nombre { get; set; } = string.Empty;

    public bool EsSeguro { get; set; }
}

public class CrearConfiguracionCargoSeguroRequest
{
    [Range(1, int.MaxValue)]
    public int TipoCargoSeguroId { get; set; }

    [Range(1, int.MaxValue)]
    public int EmpresaProveedoraId { get; set; }

    [Range(0, 100)]
    public decimal Porcentaje { get; set; }
}

public class CalcularCargoSeguroRequest
{
    [Range(1, int.MaxValue)]
    public int ConfiguracionCargoSeguroId { get; set; }

    [Range(0.01, double.MaxValue)]
    public decimal Capital { get; set; }

    [Range(1, int.MaxValue)]
    public int PlazoMeses { get; set; }
}

public static class CargoSeguroMappingExtensions
{
    public static EmpresaProveedoraDto ToDto(this EmpresaProveedora e) =>
        new(e.Id, e.Nombre, e.Rnc, e.TipoEmpresa.ToString(), e.Activo);

    public static TipoCargoSeguroDto ToDto(this TipoCargoSeguro t) =>
        new(t.Id, t.Codigo, t.Nombre, t.EsSeguro, t.Activo);

    public static ConfiguracionCargoSeguroDto ToDto(this ConfiguracionCargoSeguro c) => new(
        c.Id, c.TipoCargoSeguroId, c.TipoCargoSeguro.Nombre, c.TipoCargoSeguro.EsSeguro,
        c.EmpresaProveedoraId, c.EmpresaProveedora.Nombre, c.Porcentaje, c.Activo);
}
