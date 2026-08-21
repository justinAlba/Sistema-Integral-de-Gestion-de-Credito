namespace SIGEC.Domain.Entities;

/// <summary>Detalle específico de una garantía prendaria sobre vehículo — 1:1 con
/// <see cref="Garantia"/>, solo presente cuando el bien en garantía es un vehículo.
/// Validado contra la pestaña "Garantía de Vehículo" del registro de garantías de Advansys
/// (ver docs/PLAN-MEJORA-SIGEC-desde-Advansys.md § Vertiente Garantías).</summary>
public class GarantiaVehiculo
{
    public Guid Id { get; set; }

    public Guid GarantiaId { get; set; }
    public Garantia Garantia { get; set; } = null!;

    public string? Tipo { get; set; }
    public string? Marca { get; set; }
    public string? Modelo { get; set; }
    public string? Color { get; set; }
    public int? Anio { get; set; }

    public string? Chasis { get; set; }
    public string? NumeroMotor { get; set; }
    public string? NumeroSerie { get; set; }
    public DateOnly? EmisionMatricula { get; set; }

    public string? Placa { get; set; }
    public int? Puertas { get; set; }
    public int? Pasajeros { get; set; }
    public int? Cilindros { get; set; }
    public string? DuenoMatricula { get; set; }
    public string? CedulaDuenoMatricula { get; set; }

    /// <summary>Si el dueño de la matrícula es el propio socio solicitante.</summary>
    public bool EsPropio { get; set; }

    public string? NombreVendedor { get; set; }
    public string? DireccionVendedor { get; set; }
    public string? CedulaVendedor { get; set; }

    /// <summary>La cédula del vendedor es en realidad un RNC de persona física.</summary>
    public bool RncPersonaFisicaVendedor { get; set; }

    public string? FinanciadoPor { get; set; }
    public string? TelefonoVendedor { get; set; }

    public bool CompradoACredito { get; set; }
    public bool MatriculaConOposicion { get; set; }

    public decimal? ValorOrganismoRecaudador { get; set; }
    public decimal? ValorVenta { get; set; }
}
