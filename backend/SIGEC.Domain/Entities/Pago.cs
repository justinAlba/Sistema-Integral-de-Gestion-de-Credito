using SIGEC.Domain.Enums;

namespace SIGEC.Domain.Entities;

/// <summary>Pago registrado sobre un préstamo, aplicado a una o más cuotas.</summary>
public class Pago
{
    public Guid Id { get; set; }

    public Guid PrestamoId { get; set; }
    public Prestamo Prestamo { get; set; } = null!;

    public DateTime Fecha { get; set; } = DateTime.UtcNow;
    public decimal Monto { get; set; }
    public MetodoPago MetodoPago { get; set; }
    public string? Referencia { get; set; }

    public Guid? UsuarioRegistroId { get; set; }
    public Usuario? UsuarioRegistro { get; set; }

    public ICollection<PagoCuota> PagosCuotas { get; set; } = new List<PagoCuota>();
}
