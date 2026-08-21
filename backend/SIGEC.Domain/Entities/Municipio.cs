namespace SIGEC.Domain.Entities;

/// <summary>Segundo nivel de la jerarquía geográfica. El municipio determina la
/// provincia (corrige la 3FN respecto al modelo anterior).</summary>
public class Municipio
{
    public int Id { get; set; }
    public string Codigo { get; set; } = string.Empty;
    public string Nombre { get; set; } = string.Empty;
    public bool Activo { get; set; } = true;

    public int ProvinciaId { get; set; }
    public Provincia Provincia { get; set; } = null!;

    public ICollection<Sector> Sectores { get; set; } = new List<Sector>();
}
