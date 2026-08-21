using MediatR;
using Microsoft.EntityFrameworkCore;
using SIGEC.API.Contracts.Solicitudes;
using SIGEC.API.CQRS.Commands.Solicitudes;
using SIGEC.Domain.Entities;
using SIGEC.Domain.Enums;
using SIGEC.Domain.Exceptions;
using SIGEC.Infrastructure.Persistence;

namespace SIGEC.API.CQRS.Handlers.Solicitudes;

/// <summary>Transición EnProceso/Análisis → Aceptada.</summary>
public class AceptarSolicitudHandler : IRequestHandler<AceptarSolicitudCommand, SolicitudDto>
{
    private const string PermisoRequerido = "Evaluacion.Decidir";

    private readonly SigecDbContext _db;

    public AceptarSolicitudHandler(SigecDbContext db)
    {
        _db = db;
    }

    public async Task<SolicitudDto> Handle(AceptarSolicitudCommand request, CancellationToken cancellationToken)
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
                "sólo puede aceptarse desde 'EnProceso' o 'Analisis'.");
        }

        await ExigirRecomendacionResueltaSiAplicaAsync(solicitud, cancellationToken);

        solicitud.Estado = EstadoSolicitud.Aceptada;
        solicitud.FechaDecision = DateTime.UtcNow;
        solicitud.UsuarioDecisionId = request.UsuarioDecisionId;
        solicitud.FechaModificacion = DateTime.UtcNow;

        await _db.SaveChangesAsync(cancellationToken);

        return solicitud.ToDto();
    }

    /// <summary>
    /// Etapa 6/7 del flujo: si la capacidad no cabe o la evaluación no supera el umbral, la
    /// recomendación es obligatoria (mismo criterio que <c>GenerarPropuestaHandler</c>) y no se
    /// puede aceptar "a mano" saltándosela. Exige una <c>PropuestaCredito</c> con respuesta del
    /// analista ya registrada (Acepto/MantuvoLoSolicitado/AjustoAMano); si la capacidad ni
    /// siquiera admite una recomendación viable, nunca llega a existir esa propuesta y el único
    /// camino que queda es rechazar.
    /// </summary>
    private async Task ExigirRecomendacionResueltaSiAplicaAsync(Solicitud solicitud, CancellationToken cancellationToken)
    {
        var capacidadPago = await _db.CapacidadPago
            .Where(cp => cp.SolicitudId == solicitud.Id)
            .OrderByDescending(cp => cp.FechaCalculo)
            .FirstOrDefaultAsync(cancellationToken);

        var evaluacion = await _db.Evaluaciones
            .Where(e => e.SolicitudId == solicitud.Id)
            .OrderByDescending(e => e.FechaApertura)
            .FirstOrDefaultAsync(cancellationToken);

        if (capacidadPago is null || evaluacion is null)
        {
            // Sin capacidad/evaluación no hay cómo saber si hace falta recomendación; el resto
            // del flujo (desembolso, etc.) ya exige esos pasos por su cuenta más adelante.
            return;
        }

        var politicaVigente = await _db.PoliticasCredito.FirstOrDefaultAsync(p => p.EsVigente, cancellationToken)
            ?? throw new EntidadNoEncontradaException(nameof(PoliticaCredito), "vigente");

        var noCabe = !capacidadPago.CabeEnCapacidad;
        var noAprueba = evaluacion.Porcentaje < politicaVigente.UmbralAprobacion;
        if (!noCabe && !noAprueba)
        {
            return;
        }

        var propuestaResuelta = await _db.Set<PropuestaCredito>()
            .AnyAsync(p => p.SolicitudId == solicitud.Id && p.RespuestaAnalista != RespuestaAnalista.Pendiente, cancellationToken);
        if (!propuestaResuelta)
        {
            throw new AceptacionRequiereRecomendacionException(solicitud.NumeroSolicitud);
        }
    }
}
