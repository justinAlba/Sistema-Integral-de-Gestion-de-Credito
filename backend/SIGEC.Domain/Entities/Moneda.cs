namespace SIGEC.Domain.Entities;

/// <summary>Catálogo de monedas. Filas semilla: DOP (RD$, local), USD (US$).</summary>
public class Moneda
{
    public int Id { get; set; }
    public string Codigo { get; set; } = string.Empty;
    public string Nombre { get; set; } = string.Empty;
    public bool Activo { get; set; } = true;

    public string Simbolo { get; set; } = string.Empty;

    /// <summary>Moneda de referencia del sistema. Sólo una puede estar en true.</summary>
    public bool EsLocal { get; set; }
}
