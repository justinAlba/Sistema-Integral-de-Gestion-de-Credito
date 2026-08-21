using SIGEC.Domain.Enums;

namespace SIGEC.API.Contracts.Pagos;

public record RegistrarPagoRequest(decimal Monto, MetodoPago MetodoPago, string? Referencia);

public record CuotaDto(
    Guid Id, int Numero, DateOnly FechaVencimiento, decimal Capital, decimal Interes, decimal Seguro,
    decimal CargoTotal, decimal Mora, decimal CuotaTotal, decimal MontoPagado, decimal SaldoPendiente,
    DateTime? FechaPago, string Estado);

public record PagoDto(Guid Id, Guid PrestamoId, DateTime Fecha, decimal Monto, string MetodoPago, string? Referencia, decimal MontoSinAplicar);

public record PrestamoDetalleDto(
    Guid Id, string NumeroPrestamo, decimal MontoDesembolsado, decimal SaldoCapital, int DiasMoraActual,
    string Estado, IReadOnlyList<CuotaDto> Cuotas, IReadOnlyList<PagoDto> Pagos);

public record PrestamoResumenDto(
    Guid Id, string NumeroPrestamo, Guid ClienteId, string ClienteNombre, decimal MontoDesembolsado,
    decimal SaldoCapital, DateTime FechaDesembolso, int DiasMoraActual, string Estado);

/// <summary>
/// Agregado por tramo de mora sobre la cartera viva (Estado != Cancelado/Castigado), calculado en
/// el servidor — reemplaza el `.filter()`/`.reduce()` en el navegador que `PagosCobranzaListPage`
/// hacía sobre `usePrestamos()` completo. Necesario porque paginar el listado de préstamos (ver
/// `ListarPrestamosQuery`) rompería en silencio esos totales si siguieran calculándose sobre una
/// sola página — docs/PLAN-Paginacion-Listados.md § 6.3.
/// </summary>
public record ResumenMoraDto(string TramoId, int Cantidad, decimal SaldoTotal);
