using MediatR;
using Microsoft.EntityFrameworkCore;
using SIGEC.API.Contracts.Solicitudes;
using SIGEC.API.CQRS.Commands.Solicitudes;
using SIGEC.Domain.Entities;
using SIGEC.Domain.Enums;
using SIGEC.Domain.Exceptions;
using SIGEC.Infrastructure.Persistence;

namespace SIGEC.API.CQRS.Handlers.Solicitudes;

/// <summary>Transición EnProceso/Análisis → Rechazada. MotivoRechazo es obligatorio (CHECK de BD).</summary>
public class RechazarSolicitudHandler : IRequestHandler<RechazarSolicitudCommand, SolicitudDto>
{
    private const string PermisoRequerido = "Evaluacion.Decidir";

    private readonly SigecDbContext _db;

    public RechazarSolicitudHandler(SigecDbContext db)
    {
        _db = db;
    }

    public async Task<SolicitudDto> Handle(RechazarSolicitudCommand request, CancellationToken cancellationToken)
    {
        await PermisosSolicitud.ExigirPermisoAsync(_db, request.RolesUsuario, PermisoRequerido, cancellationToken);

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

        if (solicitud.Estado is not (EstadoSolicitud.EnProceso or EstadoSolicitud.Analisis))
        {
            throw new TransicionEstadoInvalidaException(
                $"La solicitud '{solicitud.NumeroSolicitud}' está en estado '{solicitud.Estado}'; " +
                "sólo puede rechazarse desde 'EnProceso' o 'Analisis'.");
        }

        var razonExiste = await _db.RazonesRechazo.AnyAsync(r => r.Id == request.Datos.RazonRechazoId, cancellationToken);
        if (!razonExiste)
        {
            throw new EntidadNoEncontradaException(nameof(RazonRechazo), request.Datos.RazonRechazoId);
        }

        solicitud.Estado = EstadoSolicitud.Rechazada;
        solicitud.RazonRechazoId = request.Datos.RazonRechazoId;
        solicitud.MotivoRechazo = request.Datos.MotivoRechazo;
        solicitud.FechaDecision = DateTime.UtcNow;
        solicitud.UsuarioDecisionId = request.UsuarioDecisionId;
        solicitud.FechaModificacion = DateTime.UtcNow;

        await _db.SaveChangesAsync(cancellationToken);

        return solicitud.ToDto();
    }
}
