namespace SIGEC.Domain.Entities;

/// <summary>
/// Tabla puente: cuentas del buró que el analista excluyó de <see cref="CapacidadPago.CargaExterna"/>
/// porque su cuota ya está reflejada en <see cref="ActividadEconomica.GastosMensuales"/> del
/// expediente (p. ej. un préstamo o un pago de telecom que el cliente ya declaró a mano) — sin
/// esto, esa cuota se restaría dos veces en <see cref="Servicios.CalculadoraCapacidadPago"/>.
/// Distinta de <see cref="DeudaConsolidada"/>: consolidar es "esta deuda se cancela con el
/// préstamo nuevo"; excluir es "esta deuda sigue viva, pero no la cuentes aquí porque ya está
/// en los gastos declarados". Misma cuenta no debería estar en ambas listas a la vez — el
/// handler lo valida.
/// PK compuesta (CapacidadPagoId, CuentaBuroId), sin auditoría: snapshot puntual del cálculo,
/// igual criterio que DeudaConsolidada.
/// </summary>
public class CuentaExcluidaCarga
{
    public Guid CapacidadPagoId { get; set; }
    public CapacidadPago CapacidadPago { get; set; } = null!;

    /// <summary>Debe pertenecer a la consulta de buró vigente de esa misma solicitud.</summary>
    public Guid CuentaBuroId { get; set; }
    public CuentaBuro CuentaBuro { get; set; } = null!;

    /// <summary>Cuota que se excluyó de CargaExterna. Snapshot al momento del cálculo.</summary>
    public decimal CuotaExcluida { get; set; }

    /// <summary>Motivo capturado por el analista (auditable) — por qué no se cuenta aquí.</summary>
    public string Motivo { get; set; } = string.Empty;
}
