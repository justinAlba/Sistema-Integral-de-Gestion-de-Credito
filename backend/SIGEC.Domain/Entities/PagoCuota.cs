namespace SIGEC.Domain.Entities;

/// <summary>
/// Tabla puente N:N entre <see cref="Pago"/> y <see cref="Cuota"/> — un pago
/// puede aplicarse a varias cuotas y una cuota puede recibir varios pagos
/// parciales. Clave primaria compuesta (<see cref="PagoId"/>, <see cref="CuotaId"/>).
/// </summary>
public class PagoCuota
{
    public Guid PagoId { get; set; }
    public Pago Pago { get; set; } = null!;

    public Guid CuotaId { get; set; }
    public Cuota Cuota { get; set; } = null!;

    public decimal MontoAplicado { get; set; }
}
