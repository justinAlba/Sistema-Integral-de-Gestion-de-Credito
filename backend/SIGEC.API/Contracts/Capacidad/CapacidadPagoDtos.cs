namespace SIGEC.API.Contracts.Capacidad;

/// <summary>Cuenta del buró que el analista excluye de CargaExterna porque su cuota ya está
/// reflejada en los gastos declarados del expediente (evita restarla dos veces).</summary>
public class CuentaExcluidaRequest
{
    public Guid CuentaBuroId { get; set; }
    public string Motivo { get; set; } = string.Empty;
}

/// <summary>Cuentas del buró que el socio va a cancelar con este préstamo (sólo si el destino lo permite).</summary>
public class CalcularCapacidadPagoRequest
{
    public List<Guid> CuentasAConsolidar { get; set; } = new();

    /// <summary>Cuentas del buró que ya están contadas en GastosDeclarados y no deben sumar en CargaExterna.</summary>
    public List<CuentaExcluidaRequest> CuentasExcluidas { get; set; } = new();
}

public record CuentaConsolidadaDto(Guid CuentaBuroId, string AcreedorNombre, decimal CuotaCancelada, decimal BalanceCancelado);

public record CuentaExcluidaDto(Guid CuentaBuroId, string AcreedorNombre, decimal CuotaExcluida, string Motivo);

/// <summary>
/// Desglose de ingreso por relacionado — no se persiste (CapacidadPago sólo guarda el
/// agregado, IngresoGrupo), se recalcula al leer para que la pantalla de "Ingresos del grupo"
/// pueda mostrar quién computa y cuánto aporta cada uno, igual que hace el handler internamente.
/// </summary>
public record RelacionadoIngresoDto(
    Guid RelacionadoId, Guid ClienteId, string NombreCompleto, int TipoRelacionadoId, bool ComputaIngreso, decimal IngresoMensual);

public record CapacidadPagoDto(
    Guid Id,
    Guid SolicitudId,
    Guid CondicionCreditoId,
    int DestinoCreditoId,
    string DestinoNombre,
    decimal IngresoGrupo,
    decimal GastosDeclarados,
    decimal CargaInterna,
    decimal CargaExterna,
    decimal CargaActual,
    decimal Reintegro,
    decimal CapacidadBase,
    decimal FactorDestinoAplicado,
    decimal TopeRatio,
    decimal TopeResidual,
    decimal CuotaMaxima,
    string TopeQueManda,
    decimal CuotaSolicitada,
    decimal PorcentajeEndeudamiento,
    decimal BeneficioConsolidacion,
    bool CabeEnCapacidad,
    DateTime FechaCalculo,
    IReadOnlyList<CuentaConsolidadaDto> DeudasConsolidadas,
    IReadOnlyList<CuentaExcluidaDto> CuentasExcluidas,
    IReadOnlyList<RelacionadoIngresoDto> RelacionadosIngreso);
