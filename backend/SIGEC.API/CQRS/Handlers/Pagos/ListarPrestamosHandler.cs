using MediatR;
using Microsoft.EntityFrameworkCore;
using SIGEC.API.Contracts.Common;
using SIGEC.API.Contracts.Pagos;
using SIGEC.API.CQRS.Queries.Pagos;
using SIGEC.Domain.Entities;
using SIGEC.Domain.Enums;
using SIGEC.Infrastructure.Persistence;

namespace SIGEC.API.CQRS.Handlers.Pagos;

public class ListarPrestamosHandler : IRequestHandler<ListarPrestamosQuery, PagedResult<PrestamoResumenDto>>
{
    private readonly SigecDbContext _db;

    public ListarPrestamosHandler(SigecDbContext db)
    {
        _db = db;
    }

    public async Task<PagedResult<PrestamoResumenDto>> Handle(ListarPrestamosQuery request, CancellationToken cancellationToken)
    {
        var page = request.Page < 1 ? 1 : request.Page;
        var pageSize = request.PageSize is < 1 or > 100 ? 10 : request.PageSize;

        var query = _db.Set<Prestamo>().AsNoTracking().Include(p => p.Cliente).AsQueryable();

        if (!string.IsNullOrWhiteSpace(request.Busqueda))
        {
            var texto = request.Busqueda.Trim();
            query = query.Where(p =>
                p.NumeroPrestamo.Contains(texto) ||
                p.Cliente.Nombres.Contains(texto) ||
                p.Cliente.Apellidos.Contains(texto));
        }

        if (request.Estado is not null)
        {
            query = query.Where(p => p.Estado == request.Estado);
        }
        else if (request.SoloCarteraViva)
        {
            query = query.Where(p => p.Estado != EstadoPrestamo.Cancelado && p.Estado != EstadoPrestamo.Castigado);
        }

        if (request.DiasMoraMin is not null)
        {
            query = query.Where(p => p.DiasMoraActual >= request.DiasMoraMin);
        }
        if (request.DiasMoraMax is not null)
        {
            query = query.Where(p => p.DiasMoraActual <= request.DiasMoraMax);
        }

        var totalCount = await query.CountAsync(cancellationToken);

        var items = await query
            .OrderByDescending(p => p.FechaDesembolso)
            .ThenBy(p => p.Id)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Select(p => new PrestamoResumenDto(
                p.Id, p.NumeroPrestamo, p.ClienteId, p.Cliente.Nombres + " " + p.Cliente.Apellidos,
                p.MontoDesembolsado, p.SaldoCapital, p.FechaDesembolso, p.DiasMoraActual, p.Estado.ToString()))
            .ToListAsync(cancellationToken);

        return new PagedResult<PrestamoResumenDto>
        {
            Items = items,
            Page = page,
            PageSize = pageSize,
            TotalCount = totalCount,
        };
    }
}

/// <summary>
/// Tramos fijos, calculados en el servidor — igual convención (0 / 1-30 / 31-60 / 61-90 / 91+) que
/// usaba `PagosCobranzaListPage` en el navegador. Trae sólo `(DiasMoraActual, SaldoCapital)` de la
/// cartera viva (proyección liviana, no `Include(Cliente)`) y agrupa en memoria — 5 bandas fijas,
/// no amerita una consulta agregada por tramo en SQL.
/// </summary>
public class ObtenerResumenMoraHandler : IRequestHandler<ObtenerResumenMoraQuery, IReadOnlyList<ResumenMoraDto>>
{
    private static readonly (string Id, int Min, int Max)[] Tramos =
    [
        ("al-dia", 0, 0),
        ("1-30", 1, 30),
        ("31-60", 31, 60),
        ("61-90", 61, 90),
        ("90+", 91, int.MaxValue),
    ];

    private readonly SigecDbContext _db;

    public ObtenerResumenMoraHandler(SigecDbContext db)
    {
        _db = db;
    }

    public async Task<IReadOnlyList<ResumenMoraDto>> Handle(ObtenerResumenMoraQuery request, CancellationToken cancellationToken)
    {
        var carteraViva = await _db.Set<Prestamo>()
            .AsNoTracking()
            .Where(p => p.Estado != EstadoPrestamo.Cancelado && p.Estado != EstadoPrestamo.Castigado)
            .Select(p => new { p.DiasMoraActual, p.SaldoCapital })
            .ToListAsync(cancellationToken);

        return Tramos
            .Select(t =>
            {
                var enTramo = carteraViva.Where(p => p.DiasMoraActual >= t.Min && p.DiasMoraActual <= t.Max).ToList();
                return new ResumenMoraDto(t.Id, enTramo.Count, enTramo.Sum(p => p.SaldoCapital));
            })
            .ToList();
    }
}
