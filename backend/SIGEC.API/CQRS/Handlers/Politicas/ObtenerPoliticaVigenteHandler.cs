using MediatR;
using Microsoft.EntityFrameworkCore;
using SIGEC.API.Contracts.Politicas;
using SIGEC.API.CQRS.Queries.Politicas;
using SIGEC.Domain.Entities;
using SIGEC.Domain.Exceptions;
using SIGEC.Infrastructure.Persistence;

namespace SIGEC.API.CQRS.Handlers.Politicas;

public class ObtenerPoliticaVigenteHandler : IRequestHandler<ObtenerPoliticaVigenteQuery, PoliticaCreditoDto>
{
    private readonly SigecDbContext _db;

    public ObtenerPoliticaVigenteHandler(SigecDbContext db)
    {
        _db = db;
    }

    public async Task<PoliticaCreditoDto> Handle(ObtenerPoliticaVigenteQuery request, CancellationToken cancellationToken)
    {
        var politica = await _db.PoliticasCredito.AsNoTracking().FirstOrDefaultAsync(p => p.EsVigente, cancellationToken);
        if (politica is null)
        {
            throw new EntidadNoEncontradaException(nameof(PoliticaCredito), "vigente");
        }
        return PoliticaCreditoMapper.MapearDto(politica);
    }
}
