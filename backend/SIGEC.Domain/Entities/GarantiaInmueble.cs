namespace SIGEC.Domain.Entities;

/// <summary>Detalle específico de una garantía hipotecaria sobre solar/inmueble — 1:1 con
/// <see cref="Garantia"/>, solo presente cuando el bien en garantía es un terreno o construcción.
/// Validado contra la pestaña "Sobre el Solar" del registro de garantías de Advansys
/// (ver docs/PLAN-MEJORA-SIGEC-desde-Advansys.md § Vertiente Garantías).</summary>
public class GarantiaInmueble
{
    public Guid Id { get; set; }

    public Guid GarantiaId { get; set; }
    public Garantia Garantia { get; set; } = null!;

    public string? NumeroSolar { get; set; }
    public string? NumeroManzana { get; set; }
    public string? Porcion { get; set; }
    public string? NumeroLibro { get; set; }
    public string? NumeroFolio { get; set; }

    public int? ProvinciaId { get; set; }
    public Provincia? Provincia { get; set; }
    public int? MunicipioId { get; set; }
    public Municipio? Municipio { get; set; }

    public string? PropiedadesVivienda { get; set; }
    public string? EstadoVivienda { get; set; }

    public decimal? Extension { get; set; }
    public string? Parcela { get; set; }
    public string? DistritoCatastral { get; set; }
    public string? Limites { get; set; }

    public decimal? ValorTerreno { get; set; }
    public decimal? AreaTerreno { get; set; }
    public decimal? ValorConstruccion { get; set; }
    public decimal? AreaConstruccion { get; set; }
}
