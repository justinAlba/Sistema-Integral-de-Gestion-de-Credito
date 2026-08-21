using SIGEC.Domain.Enums;

namespace SIGEC.Domain.Entities;

/// <summary>
/// Amortización definitiva de un préstamo desembolsado (a diferencia de
/// <see cref="Amortizacion"/>, que es la proyección simulada de una condición).
/// </summary>
public class Cuota
{
    public Guid Id { get; set; }

    public Guid PrestamoId { get; set; }
    public Prestamo Prestamo { get; set; } = null!;

    public int Numero { get; set; }
    public DateOnly FechaVencimiento { get; set; }
    public decimal Capital { get; set; }
    public decimal Interes { get; set; }
    public decimal Seguro { get; set; }

    /// <summary>Suma de los cargos recurrentes vigentes de la condición (ver <see cref="Entities.Cargo"/>),
    /// prorrateados en partes iguales entre las cuotas del plazo.</summary>
    public decimal CargoTotal { get; set; }
    public decimal Mora { get; set; }
    public decimal CuotaTotal { get; set; }
    public decimal MontoPagado { get; set; }
    public decimal SaldoPendiente { get; set; }
    public DateTime? FechaPago { get; set; }
    public EstadoCuota Estado { get; set; } = EstadoCuota.Pendiente;

    public ICollection<PagoCuota> PagosCuotas { get; set; } = new List<PagoCuota>();
}
