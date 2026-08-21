namespace SIGEC.Domain.Entities;

/// <summary>Propia, alquilada, familiar, otra. Señal de estabilidad residencial del solicitante.</summary>
public class TipoVivienda
{
    public int Id { get; set; }
    public string Codigo { get; set; } = string.Empty;
    public string Nombre { get; set; } = string.Empty;
    public bool Activo { get; set; } = true;
    public int Orden { get; set; }
}
