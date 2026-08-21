using MediatR;
using Microsoft.EntityFrameworkCore;
using SIGEC.API.Contracts.Clientes;
using SIGEC.API.Contracts.Common;
using SIGEC.API.CQRS.Queries.Clientes;
using SIGEC.Infrastructure.Persistence;

namespace SIGEC.API.CQRS.Handlers.Clientes;

public class ObtenerClientesHandler
    : IRequestHandler<ObtenerClientesQuery, PagedResult<ClienteListItemDto>>
{
    private readonly SigecDbContext _db;

    public ObtenerClientesHandler(SigecDbContext db)
    {
        _db = db;
    }

    public async Task<PagedResult<ClienteListItemDto>> Handle(
        ObtenerClientesQuery request, CancellationToken cancellationToken)
    {
        var page = request.Page < 1 ? 1 : request.Page;
        var pageSize = request.PageSize is < 1 or > 100 ? 20 : request.PageSize;

        var query = _db.Clientes.AsNoTracking().AsQueryable();

        if (!string.IsNullOrWhiteSpace(request.Busqueda))
        {
            var texto = request.Busqueda.Trim();
            query = query.Where(c =>
                c.Nombres.Contains(texto) ||
                c.Apellidos.Contains(texto) ||
                c.NumeroDocumento.Contains(texto));
        }

        if (request.Estado is not null)
        {
            query = query.Where(c => c.Estado == request.Estado);
        }

        var totalCount = await query.CountAsync(cancellationToken);

        // El mapeo a DTO se hace en memoria (ToListItemDto no es traducible a SQL).
        var entidades = await query
            .OrderByDescending(c => c.FechaRegistro)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync(cancellationToken);

        var items = entidades.Select(c => c.ToListItemDto()).ToList();

        return new PagedResult<ClienteListItemDto>
        {
            Items = items,
            Page = page,
            PageSize = pageSize,
            TotalCount = totalCount,
        };
    }
}
