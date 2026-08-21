namespace SIGEC.Domain.Entities;

/// <summary>Tercer nivel de la jerarquía geográfica. Referenciado por
/// <see cref="Cliente"/>.</summary>
public class Sector
{
    public int Id { get; set; }
    public string Codigo { get; set; } = string.Empty;
    public string Nombre { get; set; } = string.Empty;
    public bool Activo { get; set; } = true;

    public int MunicipioId { get; set; }
    public Municipio Municipio { get; set; } = null!;
}
