namespace SIGEC.Domain.Entities;

/// <summary>
/// Tabla puente: cuentas que el préstamo va a cancelar. Impone el invariante
/// Reintegro ⊆ CargaActual — la cuenta debe pertenecer a la consulta de buró
/// vigente de la MISMA solicitud que originó el CapacidadPago (impuesto con
/// trigger, no expresable como CHECK porque cruza tres tablas).
/// PK compuesta (CapacidadPagoId, CuentaBuroId), sin columnas de auditoría:
/// es deliberado, es un snapshot puntual del cálculo.
/// </summary>
public class DeudaConsolidada
{
    public Guid CapacidadPagoId { get; set; }
    public CapacidadPago CapacidadPago { get; set; } = null!;

    /// <summary>Debe pertenecer a la consulta de buró vigente de esa misma solicitud.</summary>
    public Guid CuentaBuroId { get; set; }
    public CuentaBuro CuentaBuro { get; set; } = null!;

    /// <summary>Cuota que deja de pagarse. Snapshot al momento del cálculo.</summary>
    public decimal CuotaCancelada { get; set; }

    /// <summary>Saldo que se salda.</summary>
    public decimal BalanceCancelado { get; set; }

    /// <summary>Estado de cuenta que respalda la cancelación.</summary>
    public Guid? EvidenciaDocumentoId { get; set; }
    public Documento? EvidenciaDocumento { get; set; }
}
