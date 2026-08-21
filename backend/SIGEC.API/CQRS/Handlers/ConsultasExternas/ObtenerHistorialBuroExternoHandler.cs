using MediatR;
using Microsoft.EntityFrameworkCore;
using SIGEC.API.Contracts.ConsultasExternas;
using SIGEC.API.CQRS.Queries.ConsultasExternas;
using SIGEC.Infrastructure.Persistence;

namespace SIGEC.API.CQRS.Handlers.ConsultasExternas;

public class ObtenerHistorialBuroExternoHandler : IRequestHandler<ObtenerHistorialBuroExternoQuery, List<ConsultaExternaBuroDto>>
{
    private readonly SigecDbContext _db;

    public ObtenerHistorialBuroExternoHandler(SigecDbContext db)
    {
        _db = db;
    }

    public async Task<List<ConsultaExternaBuroDto>> Handle(ObtenerHistorialBuroExternoQuery request, CancellationToken cancellationToken)
    {
        var consultas = await _db.ConsultasExternasBuro
            .Where(c => c.NumeroCedula == request.NumeroCedula)
            .OrderByDescending(c => c.FechaConsulta)
            .ToListAsync(cancellationToken);

        var nombresAcreedores = await _db.Acreedores.ToDictionaryAsync(a => a.Id, a => a.Nombre, cancellationToken);

        return consultas.Select(c => c.ToDto(reutilizada: false, nombresAcreedores)).ToList();
    }
}
