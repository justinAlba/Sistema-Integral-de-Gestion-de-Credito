using MediatR;
using Microsoft.EntityFrameworkCore;
using SIGEC.API.Contracts.Solicitudes;
using SIGEC.API.CQRS.Commands.Solicitudes;
using SIGEC.Domain.Entities;
using SIGEC.Domain.Enums;
using SIGEC.Domain.Exceptions;
using SIGEC.Infrastructure.Persistence;

namespace SIGEC.API.CQRS.Handlers.Solicitudes;

/// <summary>
/// Etapa 4-5 — permite corregir quiénes computan ingreso mientras la solicitud ya está en
/// evaluación (EnProceso o Analisis), sin reabrir condiciones, garantías ni la lista de
/// relacionados. Cambia sólo el booleano ComputaIngreso por persona y marca
/// <see cref="Solicitud.FechaModificacion"/> — la capacidad de pago y la evaluación ya
/// calculadas quedan desactualizadas frente a esa fecha; el frontend lo detecta comparando
/// contra CapacidadPago.FechaCalculo / Evaluacion.FechaApertura y pide recalcular, en vez de
/// invalidar el cálculo archivado (docs/MODELO-DATOS.md §3.4: lo calculado se conserva).
/// </summary>
public class ActualizarComputaIngresoHandler : IRequestHandler<ActualizarComputaIngresoCommand, SolicitudDto>
{
    private readonly SigecDbContext _db;

    public ActualizarComputaIngresoHandler(SigecDbContext db)
    {
        _db = db;
    }

    public async Task<SolicitudDto> Handle(ActualizarComputaIngresoCommand request, CancellationToken cancellationToken)
    {
        var solicitud = await _db.Solicitudes
            .Include(s => s.Relacionados)
            .FirstOrDefaultAsync(s => s.Id == request.SolicitudId, cancellationToken);

        if (solicitud is null)
        {
            throw new EntidadNoEncontradaException(nameof(Solicitud), request.SolicitudId);
        }

        if (solicitud.Estado is not (EstadoSolicitud.EnProceso or EstadoSolicitud.Analisis))
        {
            throw new TransicionEstadoInvalidaException(
                $"La solicitud '{solicitud.NumeroSolicitud}' está en estado '{solicitud.Estado}'; " +
                "quiénes computan ingreso sólo se ajusta con la evaluación en curso (EnProceso o Analisis). " +
                "Si todavía no se envió a evaluación, edite la solicitud completa.");
        }

        var relacionadosPorId = solicitud.Relacionados.ToDictionary(r => r.Id);
        foreach (var item in request.Datos.Relacionados)
        {
            if (!relacionadosPorId.TryGetValue(item.RelacionadoId, out var relacionado))
            {
                throw new EntidadNoEncontradaException(nameof(RelacionadoSolicitud), item.RelacionadoId);
            }
            relacionado.ComputaIngreso = item.ComputaIngreso;
            relacionado.FechaModificacion = DateTime.UtcNow;
        }

        solicitud.FechaModificacion = DateTime.UtcNow;
        await _db.SaveChangesAsync(cancellationToken);

        var recargada = await _db.Solicitudes
            .AsNoTracking()
            .Include(s => s.Cliente)
            .Include(s => s.CondicionesCredito)
            .Include(s => s.Relacionados).ThenInclude(r => r.Cliente)
            .Include(s => s.Garantias).ThenInclude(g => g.Garante)
            .Include(s => s.Garantias).ThenInclude(g => g.DatosVehiculo)
            .Include(s => s.Garantias).ThenInclude(g => g.DatosInmueble!).ThenInclude(i => i.Provincia)
            .Include(s => s.Garantias).ThenInclude(g => g.DatosInmueble!).ThenInclude(i => i.Municipio)
            .FirstAsync(s => s.Id == solicitud.Id, cancellationToken);

        return recargada.ToDto();
    }
}
