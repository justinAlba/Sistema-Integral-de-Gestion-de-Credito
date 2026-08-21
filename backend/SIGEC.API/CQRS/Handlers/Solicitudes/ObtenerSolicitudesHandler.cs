using MediatR;
using Microsoft.EntityFrameworkCore;
using SIGEC.API.Contracts.Common;
using SIGEC.API.Contracts.Solicitudes;
using SIGEC.API.CQRS.Queries.Solicitudes;
using SIGEC.Infrastructure.Persistence;

namespace SIGEC.API.CQRS.Handlers.Solicitudes;

public class ObtenerSolicitudesHandler
    : IRequestHandler<ObtenerSolicitudesQuery, PagedResult<SolicitudListItemDto>>
{
    private readonly SigecDbContext _db;

    public ObtenerSolicitudesHandler(SigecDbContext db)
    {
        _db = db;
    }

    public async Task<PagedResult<SolicitudListItemDto>> Handle(
        ObtenerSolicitudesQuery request, CancellationToken cancellationToken)
    {
        var page = request.Page < 1 ? 1 : request.Page;
        var pageSize = request.PageSize is < 1 or > 100 ? 20 : request.PageSize;

        var query = _db.Solicitudes.AsNoTracking()
            .Include(s => s.Cliente)
            .Include(s => s.CondicionesCredito)
            .AsQueryable();

        if (request.Estado is not null)
        {
            query = query.Where(s => s.Estado == request.Estado);
        }

        if (request.ClienteId is not null)
        {
            query = query.Where(s => s.ClienteId == request.ClienteId);
        }

        if (!string.IsNullOrWhiteSpace(request.Busqueda))
        {
            var texto = request.Busqueda.Trim();
            query = query.Where(s =>
                s.NumeroSolicitud.Contains(texto) ||
                s.Cliente.Nombres.Contains(texto) ||
                s.Cliente.Apellidos.Contains(texto) ||
                s.Cliente.NumeroDocumento.Contains(texto));
        }

        var totalCount = await query.CountAsync(cancellationToken);

        var entidades = await query
            .OrderByDescending(s => s.FechaSolicitud)
            .ThenBy(s => s.Id)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync(cancellationToken);

        var items = entidades.Select(s => s.ToListItemDto()).ToList();

        return new PagedResult<SolicitudListItemDto>
        {
            Items = items,
            Page = page,
            PageSize = pageSize,
            TotalCount = totalCount,
        };
    }
}
