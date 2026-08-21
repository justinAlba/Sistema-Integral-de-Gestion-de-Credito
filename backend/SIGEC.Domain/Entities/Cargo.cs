namespace SIGEC.Domain.Entities;

/// <summary>
/// Cargo recurrente aplicado a una condición de crédito (comisión de apertura prorrateada,
/// gastos legales, gastos de cobranza...) — análogo a <see cref="Seguro"/> pero 1:N, porque una
/// condición puede traer varios cargos a la vez (a diferencia del seguro, que es una sola póliza).
/// Su <see cref="MontoMensual"/> se suma a <see cref="Cuota.CargoTotal"/> en cada cuota generada
/// al desembolsar (ver <see cref="GeneradorAmortizacion"/>).
/// </summary>
public class Cargo
{
    public Guid Id { get; set; }

    public Guid CondicionCreditoId { get; set; }
    public CondicionCredito CondicionCredito { get; set; } = null!;

    public string Nombre { get; set; } = string.Empty;
    public decimal MontoMensual { get; set; }

    /// <summary>% de capital del que salió <see cref="MontoMensual"/>, cuando el cargo se calcula
    /// como porcentaje (comisión, gasto legal proporcional) en vez de un monto fijo. Null cuando
    /// no aplica un porcentaje — mismo rol informativo que <see cref="ConfiguracionCargoSeguroId"/>
    /// pero para el caso donde el % se captura a mano en vez de venir del mantenimiento. Validado
    /// contra el desglose de descuentos de Advansys (columna "%").</summary>
    public decimal? Porcentaje { get; set; }

    /// <summary>Si el cargo se paga a un tercero fuera de la cooperativa (aseguradora, abogado,
    /// entidad de referencia externa) en vez de quedarse como ingreso interno. Validado contra la
    /// columna "Externo" del desglose de descuentos de Advansys.</summary>
    public bool EsExterno { get; set; }

    /// <summary>Si el monto vino calculado desde el mantenimiento (capital × % / plazo) en vez de
    /// tecleado a mano — trazabilidad del origen. Null cuando se capturó manual.</summary>
    public int? ConfiguracionCargoSeguroId { get; set; }
    public ConfiguracionCargoSeguro? ConfiguracionCargoSeguro { get; set; }

    // Auditoría
    public DateTime FechaCreacion { get; set; } = DateTime.UtcNow;
    public Guid? UsuarioCreacionId { get; set; }
    public Usuario? UsuarioCreacion { get; set; }
}
