using System.ComponentModel.DataAnnotations;
using SIGEC.Domain.Enums;

namespace SIGEC.API.Contracts.Prestamos;

public class CrearDescuentoAutomaticoRequest
{
    [Required]
    public OrigenDescuento Origen { get; set; }

    [MaxLength(150)]
    public string? NombreEmpleadorOBanco { get; set; }

    [MaxLength(50)]
    public string? NumeroCuentaOReferencia { get; set; }

    [Required, Range(0.01, double.MaxValue)]
    public decimal Monto { get; set; }

    [Required]
    public DateOnly FechaInicio { get; set; }

    public DateOnly? FechaFin { get; set; }
}

public record DescuentoAutomaticoDto(
    Guid Id, Guid PrestamoId, OrigenDescuento Origen, string? NombreEmpleadorOBanco,
    string? NumeroCuentaOReferencia, decimal Monto, bool Activo, DateOnly FechaInicio, DateOnly? FechaFin);

public static class DescuentoAutomaticoMappingExtensions
{
    public static DescuentoAutomaticoDto ToDto(this Domain.Entities.DescuentoAutomatico d) => new(
        d.Id, d.PrestamoId, d.Origen, d.NombreEmpleadorOBanco, d.NumeroCuentaOReferencia,
        d.Monto, d.Activo, d.FechaInicio, d.FechaFin);
}
