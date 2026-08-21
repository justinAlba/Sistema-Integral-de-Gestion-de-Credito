using MediatR;
using Microsoft.EntityFrameworkCore;
using SIGEC.API.Contracts.Evaluaciones;
using SIGEC.API.CQRS.Queries.ModeloScoring;
using SIGEC.Domain.Exceptions;
using SIGEC.Infrastructure.Persistence;

namespace SIGEC.API.CQRS.Handlers.ModeloScoring;

public class ObtenerModeloVigenteHandler : IRequestHandler<ObtenerModeloVigenteQuery, ModeloScoringDto>
{
    private readonly SigecDbContext _db;

    public ObtenerModeloVigenteHandler(SigecDbContext db)
    {
        _db = db;
    }

    public async Task<ModeloScoringDto> Handle(ObtenerModeloVigenteQuery request, CancellationToken cancellationToken)
    {
        var modelo = await _db.ModelosScoring
            .AsNoTracking()
            .Include(m => m.GruposIndicador).ThenInclude(g => g.VariablesScoring).ThenInclude(v => v.Tramos)
            .Include(m => m.BandasRiesgo)
            .FirstOrDefaultAsync(m => m.EsVigente, cancellationToken)
            ?? throw new EntidadNoEncontradaException(nameof(SIGEC.Domain.Entities.ModeloScoring), "vigente");

        return ModeloScoringMapper.MapearDto(modelo);
    }
}
