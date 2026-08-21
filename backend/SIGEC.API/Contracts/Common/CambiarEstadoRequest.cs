namespace SIGEC.API.Contracts.Common;

/// <summary>Cuerpo compartido por los endpoints PATCH .../estado de los catálogos administrables
/// (Producto, TipoCargoSeguro, EmpresaProveedora, ConfiguracionCargoSeguro) — activa/inactiva sin
/// eliminar, misma forma en los cuatro.</summary>
public class CambiarEstadoRequest
{
    public bool Activo { get; set; }
}
