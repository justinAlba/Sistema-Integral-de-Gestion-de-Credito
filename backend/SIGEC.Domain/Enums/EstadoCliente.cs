namespace SIGEC.Domain.Enums;

/// <summary>
/// Estado administrativo del cliente. Vetado impide operar nuevas
/// solicitudes/préstamos con este cliente.
/// </summary>
public enum EstadoCliente
{
    Activo = 1,
    Inactivo = 2,
    Vetado = 3,
}
