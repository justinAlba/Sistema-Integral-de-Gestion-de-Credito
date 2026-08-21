using MediatR;
using Microsoft.EntityFrameworkCore;
using SIGEC.API.Contracts.Buro;
using SIGEC.API.CQRS.Queries.Buro;
using SIGEC.Domain.Entities;
using SIGEC.Domain.Exceptions;
using SIGEC.Infrastructure.Persistence;

namespace SIGEC.API.CQRS.Handlers.Buro;

public class ObtenerConsultaBuroPorIdHandler : IRequestHandler<ObtenerConsultaBuroPorIdQuery, ConsultaBuroDto>
{
    private readonly SigecDbContext _db;

    public ObtenerConsultaBuroPorIdHandler(SigecDbContext db)
    {
        _db = db;
    }

    public async Task<ConsultaBuroDto> Handle(ObtenerConsultaBuroPorIdQuery request, CancellationToken cancellationToken)
    {
        var consulta = await _db.ConsultasBuro
            .AsNoTracking()
            .Include(c => c.Cuentas).ThenInclude(cu => cu.Acreedor)
            .Include(c => c.Cuentas).ThenInclude(cu => cu.Comportamientos)
            .FirstOrDefaultAsync(c => c.Id == request.ConsultaId, cancellationToken);

        if (consulta is null)
        {
            throw new EntidadNoEncontradaException(nameof(ConsultaBuro), request.ConsultaId);
        }

        return consulta.ToDto(reutilizada: false);
    }
}
