namespace SIGEC.Domain.Entities;

/// <summary>Primer nivel de la jerarquía geográfica.</summary>
public class Provincia
{
    public int Id { get; set; }
    public string Codigo { get; set; } = string.Empty;
    public string Nombre { get; set; } = string.Empty;
    public bool Activo { get; set; } = true;

    public ICollection<Municipio> Municipios { get; set; } = new List<Municipio>();
}
