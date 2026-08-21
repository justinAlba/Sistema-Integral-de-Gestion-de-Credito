namespace SIGEC.Domain.Entities;

/// <summary>
/// Catálogo configurable de conceptos de cargo o seguro (comisión de apertura, gastos legales,
/// seguro de desgravamen, seguro contra incendio...). <see cref="EsSeguro"/> distingue uno de
/// otro sin duplicar el mecanismo de mantenimiento — ambos se predefinen igual (ver
/// <see cref="ConfiguracionCargoSeguro"/>) y se aplican igual a las cuotas.
/// </summary>
public class TipoCargoSeguro
{
    public int Id { get; set; }
    public string Codigo { get; set; } = string.Empty;
    public string Nombre { get; set; } = string.Empty;
    public bool EsSeguro { get; set; }
    public bool Activo { get; set; } = true;
    public DateTime FechaCreacion { get; set; } = DateTime.UtcNow;

    public ICollection<ConfiguracionCargoSeguro> Configuraciones { get; set; } = new List<ConfiguracionCargoSeguro>();
}
