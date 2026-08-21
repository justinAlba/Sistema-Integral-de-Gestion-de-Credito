using MediatR;
using Microsoft.EntityFrameworkCore;
using SIGEC.API.Contracts.Politicas;
using SIGEC.API.CQRS.Queries.Politicas;
using SIGEC.Infrastructure.Persistence;

namespace SIGEC.API.CQRS.Handlers.Politicas;

public class ObtenerHistorialPoliticasHandler : IRequestHandler<ObtenerHistorialPoliticasQuery, IReadOnlyList<PoliticaCreditoDto>>
{
    private readonly SigecDbContext _db;

    public ObtenerHistorialPoliticasHandler(SigecDbContext db)
    {
        _db = db;
    }

    public async Task<IReadOnlyList<PoliticaCreditoDto>> Handle(ObtenerHistorialPoliticasQuery request, CancellationToken cancellationToken)
    {
        var politicas = await _db.PoliticasCredito
            .AsNoTracking()
            .OrderByDescending(p => p.NumeroVersion)
            .ToListAsync(cancellationToken);

        return politicas.Select(PoliticaCreditoMapper.MapearDto).ToList();
    }
}
