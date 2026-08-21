using MediatR;
using Microsoft.EntityFrameworkCore;
using SIGEC.API.Contracts.Evaluaciones;
using SIGEC.API.CQRS.Commands.Evaluaciones;
using SIGEC.API.CQRS.Handlers.Solicitudes;
using SIGEC.Domain.Entities;
using SIGEC.Domain.Enums;
using SIGEC.Domain.Exceptions;
using SIGEC.Infrastructure.Persistence;

namespace SIGEC.API.CQRS.Handlers.Evaluaciones;

/// <summary>
/// Sobrescribe el tramo de un indicador automático. Doble candado: el modelo debe permitirlo
/// (<c>VariableScoring.PermiteSobrescritura</c>) y el usuario debe tener el permiso de negocio
/// (<c>Evaluacion.Sobrescribir</c>) — si cualquiera de los dos falla, no hay sobrescritura.
/// Recalcula el total de la evaluación (puntaje, porcentaje, banda, aprobación) con el nuevo
/// tramo, sin volver a correr el motor completo: el resto de los indicadores no cambia.
/// </summary>
public class SobrescribirDetalleHandler : IRequestHandler<SobrescribirDetalleCommand, EvaluacionDto>
{
    private readonly SigecDbContext _db;

    public SobrescribirDetalleHandler(SigecDbContext db)
    {
        _db = db;
    }

    public async Task<EvaluacionDto> Handle(SobrescribirDetalleCommand request, CancellationToken cancellationToken)
    {
        await PermisosSolicitud.ExigirPermisoAsync(_db, request.RolesUsuario, "Evaluacion.Sobrescribir", cancellationToken);

        var evaluacion = await _db.Evaluaciones
            .Include(e => e.ModeloScoring).ThenInclude(m => m.BandasRiesgo)
            .Include(e => e.PoliticaCredito)
            .Include(e => e.Detalles).ThenInclude(d => d.VariableScoring).ThenInclude(v => v.Tramos)
            .Include(e => e.Detalles).ThenInclude(d => d.VariableScoring).ThenInclude(v => v.GrupoIndicador)
            .FirstOrDefaultAsync(e => e.Id == request.EvaluacionId, cancellationToken);
        if (evaluacion is null)
        {
            throw new EntidadNoEncontradaException(nameof(Evaluacion), request.EvaluacionId);
        }

        var detalle = evaluacion.Detalles.FirstOrDefault(d => d.Id == request.DetalleId);
        if (detalle is null)
        {
            throw new EntidadNoEncontradaException(nameof(DetalleEvaluacion), request.DetalleId);
        }

        if (!detalle.VariableScoring.PermiteSobrescritura)
        {
            throw new PermisoInsuficienteException($"Evaluacion.Sobrescribir (variable '{detalle.VariableScoring.Codigo}' no lo permite en este modelo)");
        }

        var tramoAsignado = detalle.VariableScoring.Tramos.FirstOrDefault(t => t.Id == request.Datos.TramoAsignadoId);
        if (tramoAsignado is null)
        {
            throw new EntidadNoEncontradaException(nameof(TramoScoring), request.Datos.TramoAsignadoId);
        }

        if (string.IsNullOrWhiteSpace(request.Datos.Justificacion))
        {
            throw new JustificacionRequeridaException($"Sobrescribir '{detalle.VariableScoring.Codigo}'");
        }

        var puntajeOriginal = detalle.PuntajeObtenido;
        var tramoOriginalId = detalle.TramoScoringId;

        _db.Set<SobrescrituraEvaluacion>().Add(new SobrescrituraEvaluacion
        {
            DetalleEvaluacionId = detalle.Id,
            TramoOriginalId = tramoOriginalId,
            TramoAsignadoId = tramoAsignado.Id,
            PuntajeOriginal = puntajeOriginal,
            PuntajeAsignado = tramoAsignado.Puntaje,
            UsuarioId = request.UsuarioId,
            Justificacion = request.Datos.Justificacion,
            FechaSobrescritura = DateTime.UtcNow,
        });

        detalle.TramoScoringId = tramoAsignado.Id;
        detalle.EtiquetaTramo = tramoAsignado.Etiqueta;
        detalle.PuntajeObtenido = tramoAsignado.Puntaje;
        detalle.EstadoResolucion = EstadoResolucionVariable.Resuelta;
        detalle.FueSobrescrito = true;

        // Recalcula el total con el nuevo tramo. El resto de los indicadores no cambia — no se
        // vuelve a correr el motor completo, sólo se reagregan los mismos estados de resolución.
        var resueltas = evaluacion.Detalles.Where(d => d.EstadoResolucion is EstadoResolucionVariable.Resuelta or EstadoResolucionVariable.Ausente).ToList();
        evaluacion.PuntajeObtenido = resueltas.Sum(d => d.PuntajeObtenido);
        evaluacion.MaximoAplicable = resueltas.Sum(d => d.PuntajeMaximo);
        evaluacion.VariablesResueltas = evaluacion.Detalles.Count(d => d.EstadoResolucion == EstadoResolucionVariable.Resuelta);
        evaluacion.VariablesAplicables = resueltas.Count;
        evaluacion.Porcentaje = evaluacion.MaximoAplicable == 0 ? 0 : Math.Round(evaluacion.PuntajeObtenido / evaluacion.MaximoAplicable * 100, 2);
        evaluacion.Aprobado = evaluacion.Porcentaje >= evaluacion.PoliticaCredito.UmbralAprobacion;
        evaluacion.PermiteAprobacionAutomatica = evaluacion.MaximoAplicable >= evaluacion.PoliticaCredito.MinimoBaseEvaluable;
        evaluacion.BandaRiesgoId = evaluacion.ModeloScoring.BandasRiesgo.FirstOrDefault(b =>
            evaluacion.Porcentaje >= b.PorcentajeDesde && (evaluacion.Porcentaje < b.PorcentajeHasta || b.PorcentajeHasta == 100))?.Id;

        await _db.SaveChangesAsync(cancellationToken);

        var evaluacionActualizada = await _db.Evaluaciones
            .AsNoTracking()
            .Include(e => e.ModeloScoring)
            .Include(e => e.PoliticaCredito)
            .Include(e => e.BandaRiesgo)
            .Include(e => e.Detalles).ThenInclude(d => d.VariableScoring).ThenInclude(v => v.GrupoIndicador)
            .Include(e => e.Detalles).ThenInclude(d => d.VariableScoring).ThenInclude(v => v.OrigenDato)
            .FirstAsync(e => e.Id == evaluacion.Id, cancellationToken);

        return EvaluarSolicitudHandler.MapearDto(evaluacionActualizada);
    }
}
