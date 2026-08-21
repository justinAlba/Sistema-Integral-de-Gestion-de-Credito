namespace SIGEC.Domain.Entities;

/// <summary>
/// Categoría de riesgo del cliente (Alto/Medio/Bajo), asignada por el analista o por un
/// proceso de debida diligencia. Catálogo, no enum: negocio puede necesitar más niveles
/// (p. ej. "Alto — requiere debida diligencia reforzada") sin tocar código.
/// </summary>
public class CategoriaRiesgoCliente
{
    public int Id { get; set; }
    public string Codigo { get; set; } = string.Empty;
    public string Nombre { get; set; } = string.Empty;
    public bool Activo { get; set; } = true;
    public int Orden { get; set; }
}
