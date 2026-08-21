using MediatR;
using Microsoft.EntityFrameworkCore;
using SIGEC.API.Contracts.Pagos;
using SIGEC.API.CQRS.Queries.Pagos;
using SIGEC.Domain.Entities;
using SIGEC.Domain.Exceptions;
using SIGEC.Infrastructure.Persistence;

namespace SIGEC.API.CQRS.Handlers.Pagos;

public class ObtenerPrestamoHandler : IRequestHandler<ObtenerPrestamoQuery, PrestamoDetalleDto>
{
    private readonly SigecDbContext _db;

    public ObtenerPrestamoHandler(SigecDbContext db)
    {
        _db = db;
    }

    public async Task<PrestamoDetalleDto> Handle(ObtenerPrestamoQuery request, CancellationToken cancellationToken)
    {
        var prestamo = await _db.Set<Prestamo>()
            .AsNoTracking()
            .Include(p => p.Cuotas)
            .Include(p => p.Pagos)
            .FirstOrDefaultAsync(p => p.Id == request.PrestamoId, cancellationToken);
        if (prestamo is null)
        {
            throw new EntidadNoEncontradaException(nameof(Prestamo), request.PrestamoId);
        }

        return new PrestamoDetalleDto(
            prestamo.Id, prestamo.NumeroPrestamo, prestamo.MontoDesembolsado, prestamo.SaldoCapital,
            prestamo.DiasMoraActual, prestamo.Estado.ToString(),
            prestamo.Cuotas.OrderBy(c => c.Numero).Select(c => new CuotaDto(
                c.Id, c.Numero, c.FechaVencimiento, c.Capital, c.Interes, c.Seguro, c.CargoTotal, c.Mora, c.CuotaTotal,
                c.MontoPagado, c.SaldoPendiente, c.FechaPago, c.Estado.ToString())).ToList(),
            prestamo.Pagos.OrderByDescending(pg => pg.Fecha).Select(pg => new PagoDto(
                pg.Id, pg.PrestamoId, pg.Fecha, pg.Monto, pg.MetodoPago.ToString(), pg.Referencia, 0m)).ToList());
    }
}
