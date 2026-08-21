using MediatR;
using Microsoft.EntityFrameworkCore;
using SIGEC.API.Contracts.Evaluaciones;
using SIGEC.API.CQRS.Queries.ModeloScoring;
using SIGEC.Infrastructure.Persistence;

namespace SIGEC.API.CQRS.Handlers.ModeloScoring;

public class ObtenerHistorialModelosHandler : IRequestHandler<ObtenerHistorialModelosQuery, IReadOnlyList<ModeloScoringResumenDto>>
{
    private readonly SigecDbContext _db;

    public ObtenerHistorialModelosHandler(SigecDbContext db)
    {
        _db = db;
    }

    public async Task<IReadOnlyList<ModeloScoringResumenDto>> Handle(ObtenerHistorialModelosQuery request, CancellationToken cancellationToken)
    {
        var modelos = await _db.ModelosScoring
            .AsNoTracking()
            .OrderByDescending(m => m.NumeroVersion)
            .ToListAsync(cancellationToken);

        return modelos.Select(ModeloScoringMapper.MapearResumenDto).ToList();
    }
}
