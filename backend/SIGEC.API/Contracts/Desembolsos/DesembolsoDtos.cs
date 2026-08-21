using System.ComponentModel.DataAnnotations;
using SIGEC.Domain.Enums;

namespace SIGEC.API.Contracts.Desembolsos;

/// <summary>
/// Cuenta destino y referencia son condicionales al método: Transferencia exige ambas (a dónde
/// se transfirió y el número de la transacción realizada); Efectivo no lleva ninguna — no hay
/// cuenta ni transacción que registrar. Validado en <c>DesembolsarSolicitudHandler</c>, no aquí
/// con <c>[Required]</c>, porque la obligatoriedad depende del valor de otro campo.
/// </summary>
public class DesembolsarSolicitudRequest
{
    [Required] public MetodoDesembolso MetodoDesembolso { get; set; }
    [MaxLength(50)] public string? CuentaDestino { get; set; }
    [MaxLength(50)] public string? Referencia { get; set; }
    public decimal ComisionADescontar { get; set; }
}

public record PrestamoDto(
    Guid Id, string NumeroPrestamo, Guid SolicitudId, Guid ClienteId, Guid CondicionCreditoId,
    decimal MontoDesembolsado, decimal MontoNetoDesembolsado, DateTime FechaDesembolso, string MetodoDesembolso,
    string? CuentaDestino, string? Referencia, decimal SaldoCapital, string Estado, int CantidadCuotas);
