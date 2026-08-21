using System.ComponentModel.DataAnnotations;

namespace SIGEC.API.Contracts.Clientes;

public class ConyugeDto
{
    public Guid? ConyugeClienteId { get; set; }
    public string Nombres { get; set; } = string.Empty;
    public string Apellidos { get; set; } = string.Empty;
    public string? NumeroDocumento { get; set; }
    public string? Telefono { get; set; }
    public string? Ocupacion { get; set; }
    public decimal? IngresoMensual { get; set; }
}

/// <summary>
/// Sólo relevante cuando el <c>EstadoCivil</c> del cliente es Casado o
/// UnionLibre; el analista decide si lo envía.
/// </summary>
public class ConyugeRequest
{
    public Guid? ConyugeClienteId { get; set; }
    [Required, MaxLength(150)]
    public string Nombres { get; set; } = string.Empty;
    [Required, MaxLength(150)]
    public string Apellidos { get; set; } = string.Empty;
    [MaxLength(20)]
    public string? NumeroDocumento { get; set; }
    [MaxLength(20)]
    public string? Telefono { get; set; }
    [MaxLength(150)]
    public string? Ocupacion { get; set; }
    [Range(0, double.MaxValue)]
    public decimal? IngresoMensual { get; set; }
}
