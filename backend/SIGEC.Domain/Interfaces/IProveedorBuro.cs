using SIGEC.Domain.Enums;

namespace SIGEC.Domain.Interfaces;

/// <summary>
/// Puerto hacia el buró de crédito. El motor de capacidad/scoring (Fase 5-6) no sabe
/// si detrás hay un proveedor simulado (<c>BuroSimulado</c>, Fase 4) o la integración
/// real con DataCrédito — sólo consume este contrato (ver TAREA4-Diseno-Prototipo.md §3.1).
/// </summary>
public interface IProveedorBuro
{
    /// <summary>
    /// Genera/consulta el reporte crudo de un cliente. La implementación simulada es
    /// determinista por <paramref name="clienteId"/>: mismo cliente, mismo resultado.
    /// </summary>
    Task<ReporteBuro> ConsultarAsync(
        Guid clienteId,
        IReadOnlyList<int> acreedoresDisponiblesIds,
        IReadOnlyList<int> monedasDisponiblesIds,
        CancellationToken cancellationToken);
}

/// <summary>Reporte crudo devuelto por el proveedor de buró, sin persistir todavía.</summary>
public record ReporteBuro(int Score, IReadOnlyList<CuentaBuroGenerada> Cuentas);

/// <summary>Una cuenta del reporte, con sus 24 meses de comportamiento.</summary>
public record CuentaBuroGenerada(
    int AcreedorId,
    TipoProductoBuro TipoProducto,
    string? NumeroCuenta,
    int MonedaId,
    decimal? LimiteCredito,
    decimal BalanceActual,
    decimal BalanceEnMora,
    decimal CuotaMinima,
    DateOnly? FechaApertura,
    DateOnly? FechaCierre,
    EstatusCuentaBuro Estatus,
    decimal? MontoMaximoAprobado,
    bool EstaSaldada,
    IReadOnlyList<ComportamientoMensualGenerado> Comportamientos);

/// <summary>Un mes del vector de comportamiento de una cuenta. <c>Codigo</c> NULL = historial no disponible.</summary>
public record ComportamientoMensualGenerado(int AnioMes, byte? Codigo);
