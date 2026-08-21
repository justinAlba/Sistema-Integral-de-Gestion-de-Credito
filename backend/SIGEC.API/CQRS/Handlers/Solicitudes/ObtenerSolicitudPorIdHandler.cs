using MediatR;
using Microsoft.EntityFrameworkCore;
using SIGEC.API.Contracts.Solicitudes;
using SIGEC.API.CQRS.Queries.Solicitudes;
using SIGEC.Domain.Entities;
using SIGEC.Domain.Exceptions;
using SIGEC.Infrastructure.Persistence;

namespace SIGEC.API.CQRS.Handlers.Solicitudes;

public class ObtenerSolicitudPorIdHandler : IRequestHandler<ObtenerSolicitudPorIdQuery, SolicitudDto>
{
    private readonly SigecDbContext _db;

    public ObtenerSolicitudPorIdHandler(SigecDbContext db)
    {
        _db = db;
    }

    public async Task<SolicitudDto> Handle(ObtenerSolicitudPorIdQuery request, CancellationToken cancellationToken)
    {
        var solicitud = await _db.Solicitudes
            .AsNoTracking()
            .Include(s => s.Cliente)
            .Include(s => s.CondicionesCredito)
            .Include(s => s.Relacionados).ThenInclude(r => r.Cliente)
            .Include(s => s.Garantias).ThenInclude(g => g.Garante)
            .Include(s => s.Garantias).ThenInclude(g => g.DatosVehiculo)
            .Include(s => s.Garantias).ThenInclude(g => g.DatosInmueble!).ThenInclude(i => i.Provincia)
            .Include(s => s.Garantias).ThenInclude(g => g.DatosInmueble!).ThenInclude(i => i.Municipio)
            .FirstOrDefaultAsync(s => s.Id == request.Id, cancellationToken);

        if (solicitud is null)
        {
            throw new EntidadNoEncontradaException(nameof(Solicitud), request.Id);
        }

        return solicitud.ToDto();
    }
}
