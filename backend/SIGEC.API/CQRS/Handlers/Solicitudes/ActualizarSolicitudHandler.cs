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
/// Completa o corrige una solicitud: condiciones, producto/destino, relacionados y garantías,
/// por reemplazo completo. Además de Temporal/Creada (antes de enviar a evaluación), también se
/// permite con la solicitud ya en evaluación (EnProceso/Analisis) — igual que
/// <see cref="ActualizarComputaIngresoHandler"/>, no invalida la <c>CapacidadPago</c>/
/// <c>Evaluacion</c> ya archivadas (docs/MODELO-DATOS.md §3.4: lo calculado se conserva); sólo
/// marca <see cref="Solicitud.FechaModificacion"/>, que el frontend compara contra
/// <c>CapacidadPago.FechaCalculo</c>/<c>Evaluacion.FechaApertura</c> para avisar que hay que
/// recalcular (ver <c>BannerSolicitudModificada</c> en <c>EvaluacionDetallePage.tsx</c>).
/// </summary>
public class ActualizarSolicitudHandler : IRequestHandler<ActualizarSolicitudCommand, SolicitudDto>
{
    private readonly SigecDbContext _db;

    public ActualizarSolicitudHandler(SigecDbContext db)
    {
        _db = db;
    }

    public async Task<SolicitudDto> Handle(ActualizarSolicitudCommand request, CancellationToken cancellationToken)
    {
        var solicitud = await _db.Solicitudes
            .Include(s => s.CondicionesCredito)
            .Include(s => s.Relacionados)
            .Include(s => s.Garantias)
            .FirstOrDefaultAsync(s => s.Id == request.Id, cancellationToken);

        if (solicitud is null)
        {
            throw new EntidadNoEncontradaException(nameof(Solicitud), request.Id);
        }

        if (solicitud.Estado is not (EstadoSolicitud.Temporal or EstadoSolicitud.Creada
            or EstadoSolicitud.EnProceso or EstadoSolicitud.Analisis))
        {
            throw new TransicionEstadoInvalidaException(
                $"La solicitud '{solicitud.NumeroSolicitud}' está en estado '{solicitud.Estado}' " +
                "y ya no puede editarse; sólo se editan solicitudes Temporal, Creada, EnProceso o Analisis " +
                "(antes de la decisión de Aceptar/Rechazar).");
        }

        var datos = request.Datos;

        await ValidacionesSolicitud.ExigirActividadEconomicaDeRelacionadosAsync(_db, datos.Relacionados, cancellationToken);

        var titulares = datos.Relacionados.Where(r => r.EsTitular).ToList();
        if (titulares.Count > 1)
        {
            throw new TitularInconsistenteException(
                "Una solicitud no puede tener más de un cosolicitante marcado como titular.");
        }
        if (titulares.Count == 1 && titulares[0].ClienteId != solicitud.ClienteId)
        {
            throw new TitularInconsistenteException(
                "El cosolicitante marcado como titular (EsTitular=true) debe ser el mismo cliente de la solicitud.");
        }

        solicitud.TipoProductoId = datos.TipoProductoId;
        solicitud.DestinoCreditoId = datos.DestinoCreditoId;
        solicitud.ClasificacionPrestamoId = datos.ClasificacionPrestamoId;
        solicitud.NotasAdicionales = datos.NotasAdicionales;
        solicitud.FechaModificacion = DateTime.UtcNow;

        var condicionSolicitada = solicitud.CondicionesCredito
            .FirstOrDefault(c => c.Tipo == TipoCondicionCredito.Solicitada);

        if (datos.Condiciones is null)
        {
            if (condicionSolicitada is not null)
            {
                _db.Remove(condicionSolicitada);
                solicitud.CondicionesCredito.Remove(condicionSolicitada);
            }
        }
        else if (condicionSolicitada is null)
        {
            solicitud.CondicionesCredito.Add(datos.Condiciones.ToEntity(TipoCondicionCredito.Solicitada));
        }
        else
        {
            condicionSolicitada.UpdateFrom(datos.Condiciones);
        }

        // Estrategia simple: reemplazar por completo relacionados y garantías, igual que Clientes con empresas.
        _db.RelacionadosSolicitud.RemoveRange(solicitud.Relacionados);
        solicitud.Relacionados.Clear();
        foreach (var relacionado in datos.Relacionados)
        {
            solicitud.Relacionados.Add(relacionado.ToEntity());
        }

        _db.Garantias.RemoveRange(solicitud.Garantias);
        solicitud.Garantias.Clear();
        foreach (var garantia in datos.Garantias)
        {
            solicitud.Garantias.Add(garantia.ToEntity());
        }

        var estaCompleta = datos.Condiciones is not null && titulares.Count == 1;
        if (solicitud.Estado == EstadoSolicitud.Temporal && estaCompleta)
        {
            solicitud.Estado = EstadoSolicitud.Creada;
        }

        await _db.SaveChangesAsync(cancellationToken);

        return await CargarDtoAsync(solicitud.Id, cancellationToken);
    }

    private async Task<SolicitudDto> CargarDtoAsync(Guid id, CancellationToken cancellationToken)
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
            .FirstAsync(s => s.Id == id, cancellationToken);

        return solicitud.ToDto();
    }
}
