using MediatR;
using Microsoft.EntityFrameworkCore;
using SIGEC.API.Contracts.Evaluaciones;
using SIGEC.API.CQRS.Queries.ModeloScoring;
using SIGEC.Domain.Exceptions;
using SIGEC.Infrastructure.Persistence;

namespace SIGEC.API.CQRS.Handlers.ModeloScoring;

public class ObtenerVersionModeloHandler : IRequestHandler<ObtenerVersionModeloQuery, ModeloScoringDto>
{
    private readonly SigecDbContext _db;

    public ObtenerVersionModeloHandler(SigecDbContext db)
    {
        _db = db;
    }

    public async Task<ModeloScoringDto> Handle(ObtenerVersionModeloQuery request, CancellationToken cancellationToken)
    {
        var modelo = await _db.ModelosScoring
            .AsNoTracking()
            .Include(m => m.GruposIndicador).ThenInclude(g => g.VariablesScoring).ThenInclude(v => v.Tramos)
            .Include(m => m.BandasRiesgo)
            .FirstOrDefaultAsync(m => m.Id == request.Id, cancellationToken)
            ?? throw new EntidadNoEncontradaException(nameof(SIGEC.Domain.Entities.ModeloScoring), request.Id);

        return ModeloScoringMapper.MapearDto(modelo);
    }
}
