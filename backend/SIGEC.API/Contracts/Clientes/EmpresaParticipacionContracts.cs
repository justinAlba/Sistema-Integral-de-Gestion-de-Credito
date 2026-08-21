using System.ComponentModel.DataAnnotations;
using SIGEC.Domain.Enums;

namespace SIGEC.API.Contracts.Clientes;

public class EmpresaParticipacionDto
{
    public Guid Id { get; set; }
    public string NombreEmpresa { get; set; } = string.Empty;
    public string? Rnc { get; set; }
    public TipoRelacionEmpresa TipoRelacion { get; set; }
    public decimal? PorcentajeParticipacion { get; set; }
}

public class EmpresaParticipacionRequest
{
    [Required, MaxLength(200)]
    public string NombreEmpresa { get; set; } = string.Empty;
    [MaxLength(20)]
    public string? Rnc { get; set; }
    [Required]
    public TipoRelacionEmpresa TipoRelacion { get; set; }
    [Range(0, 100)]
    public decimal? PorcentajeParticipacion { get; set; }
}
