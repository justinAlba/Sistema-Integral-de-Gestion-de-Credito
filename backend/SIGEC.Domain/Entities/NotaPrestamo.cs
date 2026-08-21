using SIGEC.Domain.Enums;

namespace SIGEC.Domain.Entities;

/// <summary>Ajuste manual sobre un préstamo: débito, crédito o abono.</summary>
public class NotaPrestamo
{
    public Guid Id { get; set; }

    public Guid PrestamoId { get; set; }
    public Prestamo Prestamo { get; set; } = null!;

    public TipoNotaPrestamo Tipo { get; set; }
    public DateTime Fecha { get; set; } = DateTime.UtcNow;
    public decimal Monto { get; set; }
    public string Concepto { get; set; } = string.Empty;
    public string? Referencia { get; set; }

    public Guid? UsuarioAutorizaId { get; set; }
    public Usuario? UsuarioAutoriza { get; set; }
}
