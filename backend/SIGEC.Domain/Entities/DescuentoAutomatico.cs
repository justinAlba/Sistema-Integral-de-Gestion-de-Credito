using SIGEC.Domain.Enums;

namespace SIGEC.Domain.Entities;

/// <summary>
/// Configuración de débito recurrente sobre un préstamo (nómina o cuenta bancaria). Validado
/// contra datos reales de Advansys (PR_DEAU/PR_DESC — 31,079 + 51,646 filas reales en la
/// cooperativa de origen, el proceso con más volumen de todos los analizados). Las transacciones
/// realizadas quedan como <see cref="Pago"/> con <see cref="Enums.MetodoPago.DescuentoNomina"/> —
/// esta entidad es solo la configuración, no un duplicado del historial de pagos.
/// </summary>
public class DescuentoAutomatico
{
    public Guid Id { get; set; }

    public Guid PrestamoId { get; set; }
    public Prestamo Prestamo { get; set; } = null!;

    public OrigenDescuento Origen { get; set; }
    public string? NombreEmpleadorOBanco { get; set; }
    public string? NumeroCuentaOReferencia { get; set; }
    public decimal Monto { get; set; }
    public bool Activo { get; set; } = true;
    public DateOnly FechaInicio { get; set; }
    public DateOnly? FechaFin { get; set; }

    // Auditoría
    public DateTime FechaCreacion { get; set; } = DateTime.UtcNow;
    public Guid? UsuarioCreacionId { get; set; }
    public Usuario? UsuarioCreacion { get; set; }
    public DateTime? FechaModificacion { get; set; }
    public Guid? UsuarioModificacionId { get; set; }
    public Usuario? UsuarioModificacion { get; set; }
}
