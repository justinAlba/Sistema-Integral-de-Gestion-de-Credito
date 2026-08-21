using MediatR;
using Microsoft.EntityFrameworkCore;
using SIGEC.API.Contracts.Capacidad;
using SIGEC.API.CQRS.Queries.Capacidad;
using SIGEC.Domain.Entities;
using SIGEC.Domain.Exceptions;
using SIGEC.Infrastructure.Persistence;

namespace SIGEC.API.CQRS.Handlers.Capacidad;

/// <summary>Último cálculo de capacidad de pago archivado para la solicitud (puede haber varios
/// si se recalculó tras ajustar condiciones — se devuelve siempre el más reciente).</summary>
public class ObtenerCapacidadPagoPorSolicitudHandler : IRequestHandler<ObtenerCapacidadPagoPorSolicitudQuery, CapacidadPagoDto>
{
    private readonly SigecDbContext _db;

    public ObtenerCapacidadPagoPorSolicitudHandler(SigecDbContext db)
    {
        _db = db;
    }

    public async Task<CapacidadPagoDto> Handle(ObtenerCapacidadPagoPorSolicitudQuery request, CancellationToken cancellationToken)
    {
        var capacidadPago = await _db.CapacidadPago
            .Include(cp => cp.DestinoCredito)
            .Include(cp => cp.DeudasConsolidadas).ThenInclude(dc => dc.CuentaBuro).ThenInclude(cb => cb.Acreedor)
            .Include(cp => cp.CuentasExcluidas).ThenInclude(ce => ce.CuentaBuro).ThenInclude(cb => cb.Acreedor)
            .Where(cp => cp.SolicitudId == request.SolicitudId)
            .OrderByDescending(cp => cp.FechaCalculo)
            .FirstOrDefaultAsync(cancellationToken);

        if (capacidadPago is null)
        {
            throw new EntidadNoEncontradaException(nameof(CapacidadPago), request.SolicitudId);
        }

        var solicitud = await _db.Solicitudes
            .Include(s => s.Relacionados).ThenInclude(r => r.Cliente).ThenInclude(c => c.ActividadEconomica)
            .FirstAsync(s => s.Id == capacidadPago.SolicitudId, cancellationToken);

        var cuentasConsolidadas = capacidadPago.DeudasConsolidadas.Select(dc => dc.CuentaBuro).ToList();
        var cuentasExcluidas = capacidadPago.CuentasExcluidas.Select(ce => (ce.CuentaBuro, ce.Motivo)).ToList();
        return CalcularCapacidadPagoHandler.MapearDto(
            capacidadPago, capacidadPago.DestinoCredito.Nombre, cuentasConsolidadas, cuentasExcluidas,
            CalcularCapacidadPagoHandler.ConstruirRelacionadosIngreso(solicitud));
    }
}
