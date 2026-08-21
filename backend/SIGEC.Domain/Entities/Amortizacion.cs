namespace SIGEC.Domain.Entities;

/// <summary>
/// Fila de la tabla de amortización proyectada (método francés) de un
/// conjunto de condiciones. Clave primaria compuesta (<see cref="CondicionCreditoId"/>,
/// <see cref="Numero"/>). Sin columnas de auditoría: es una proyección simulada,
/// recalculable, no un hecho de negocio a auditar.
/// </summary>
public class Amortizacion
{
    public Guid CondicionCreditoId { get; set; }
    public CondicionCredito CondicionCredito { get; set; } = null!;

    public int Numero { get; set; }
    public DateOnly FechaVencimiento { get; set; }
    public decimal Capital { get; set; }
    public decimal Interes { get; set; }
    public decimal Seguro { get; set; }
    public decimal CuotaTotal { get; set; }
    public decimal SaldoPendiente { get; set; }
}
