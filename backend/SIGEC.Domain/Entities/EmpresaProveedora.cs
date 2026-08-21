using SIGEC.Domain.Enums;

namespace SIGEC.Domain.Entities;

/// <summary>
/// Catálogo configurable de empresas que proveen un cargo o seguro (aseguradora, notaría, etc.).
/// Administrado desde la UI de mantenimiento — a diferencia de los catálogos base de Fase 2, no
/// requiere migración para dar de alta una nueva.
/// </summary>
public class EmpresaProveedora
{
    public int Id { get; set; }
    public string Nombre { get; set; } = string.Empty;
    public string? Rnc { get; set; }
    public TipoEmpresaProveedora TipoEmpresa { get; set; } = TipoEmpresaProveedora.Otro;
    public bool Activo { get; set; } = true;
    public DateTime FechaCreacion { get; set; } = DateTime.UtcNow;

    public ICollection<ConfiguracionCargoSeguro> Configuraciones { get; set; } = new List<ConfiguracionCargoSeguro>();
}
