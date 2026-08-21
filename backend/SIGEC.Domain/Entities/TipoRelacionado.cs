namespace SIGEC.Domain.Entities;

/// <summary>Catálogo de tipos de relacionado a una solicitud. Filas semilla:
/// TITULAR, CODEUDOR, FIADOR, AVAL, CONYUGE.</summary>
public class TipoRelacionado
{
    public int Id { get; set; }
    public string Codigo { get; set; } = string.Empty;
    public string Nombre { get; set; } = string.Empty;
    public bool Activo { get; set; } = true;

    /// <summary>Valor inicial del flag al agregar el relacionado. El analista
    /// puede cambiarlo.</summary>
    public bool ComputaIngresoPorDefecto { get; set; } = true;

    /// <summary>Sólo puede haber uno (el titular).</summary>
    public bool EsUnicoPorSolicitud { get; set; }
}
