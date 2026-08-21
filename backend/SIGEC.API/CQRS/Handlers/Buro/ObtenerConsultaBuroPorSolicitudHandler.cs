using MediatR;
using Microsoft.EntityFrameworkCore;
using SIGEC.API.Contracts.Buro;
using SIGEC.API.CQRS.Queries.Buro;
using SIGEC.Domain.Entities;
using SIGEC.Domain.Exceptions;
using SIGEC.Infrastructure.Persistence;

namespace SIGEC.API.CQRS.Handlers.Buro;

public class ObtenerConsultaBuroPorSolicitudHandler : IRequestHandler<ObtenerConsultaBuroPorSolicitudQuery, ConsultaBuroDto>
{
    private readonly SigecDbContext _db;

    public ObtenerConsultaBuroPorSolicitudHandler(SigecDbContext db)
    {
        _db = db;
    }

    public async Task<ConsultaBuroDto> Handle(ObtenerConsultaBuroPorSolicitudQuery request, CancellationToken cancellationToken)
    {
        var consulta = await _db.ConsultasBuro
            .AsNoTracking()
            .Include(c => c.Cuentas).ThenInclude(cu => cu.Acreedor)
            .Include(c => c.Cuentas).ThenInclude(cu => cu.Comportamientos)
            .Where(c => c.SolicitudId == request.SolicitudId)
            .OrderByDescending(c => c.FechaConsulta)
            .FirstOrDefaultAsync(cancellationToken);

        if (consulta is null)
        {
            throw new EntidadNoEncontradaException(nameof(ConsultaBuro), request.SolicitudId);
        }

        return consulta.ToDto(reutilizada: true);
    }
}
