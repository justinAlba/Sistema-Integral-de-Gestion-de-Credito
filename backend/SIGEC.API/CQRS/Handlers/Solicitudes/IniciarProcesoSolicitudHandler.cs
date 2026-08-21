using MediatR;
using Microsoft.EntityFrameworkCore;
using SIGEC.API.Contracts.Solicitudes;
using SIGEC.API.CQRS.Commands.Solicitudes;
using SIGEC.Domain.Entities;
using SIGEC.Domain.Enums;
using SIGEC.Domain.Exceptions;
using SIGEC.Infrastructure.Persistence;

namespace SIGEC.API.CQRS.Handlers.Solicitudes;

/// <summary>Transición Creada → EnProceso.</summary>
public class IniciarProcesoSolicitudHandler : IRequestHandler<IniciarProcesoSolicitudCommand, SolicitudDto>
{
    private readonly SigecDbContext _db;

    public IniciarProcesoSolicitudHandler(SigecDbContext db)
    {
        _db = db;
    }

    public async Task<SolicitudDto> Handle(IniciarProcesoSolicitudCommand request, CancellationToken cancellationToken)
    {
        var solicitud = await _db.Solicitudes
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

        if (solicitud.Estado != EstadoSolicitud.Creada)
        {
            throw new TransicionEstadoInvalidaException(
                $"La solicitud '{solicitud.NumeroSolicitud}' está en estado '{solicitud.Estado}'; " +
                "sólo puede iniciar proceso desde 'Creada'.");
        }

        solicitud.Estado = EstadoSolicitud.EnProceso;
        solicitud.FechaModificacion = DateTime.UtcNow;

        await _db.SaveChangesAsync(cancellationToken);

        return solicitud.ToDto();
    }
}
