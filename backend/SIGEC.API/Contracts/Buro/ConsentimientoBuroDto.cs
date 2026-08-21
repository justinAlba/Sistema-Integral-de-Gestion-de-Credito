using System.ComponentModel.DataAnnotations;
using SIGEC.Domain.Enums;

namespace SIGEC.API.Contracts.Buro;

/// <summary>Otorga el consentimiento del cliente para consultar el buró (requisito Ley 172-13).</summary>
public class CrearConsentimientoBuroRequest
{
    [Required]
    public Guid ClienteId { get; set; }
    [Required]
    public Guid SolicitudId { get; set; }
    [Required]
    public MedioConsentimiento Medio { get; set; }
    [MaxLength(300)]
    public string? Alcance { get; set; }
    public DateOnly? FechaVencimiento { get; set; }
    public Guid? DocumentoId { get; set; }
}

public class ConsentimientoBuroDto
{
    public Guid Id { get; set; }
    public Guid ClienteId { get; set; }
    public Guid SolicitudId { get; set; }
    public MedioConsentimiento Medio { get; set; }
    public string? Alcance { get; set; }
    public DateTime FechaOtorgamiento { get; set; }
    public DateOnly? FechaVencimiento { get; set; }
    public bool Revocado { get; set; }
}
