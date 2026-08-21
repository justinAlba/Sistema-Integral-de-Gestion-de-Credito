using System.Globalization;
using MediatR;
using Microsoft.EntityFrameworkCore;
using SIGEC.API.Contracts.Evaluaciones;
using SIGEC.API.CQRS.Commands.Evaluaciones;
using SIGEC.Domain.Entities;
using SIGEC.Domain.Enums;
using SIGEC.Domain.Exceptions;
using SIGEC.Domain.Servicios;
using SIGEC.Infrastructure.Persistence;

namespace SIGEC.API.CQRS.Handlers.Evaluaciones;

/// <summary>
/// Etapa 5 del flujo — el motor de scoring. Congela modelo y política AL ABRIR (docs/PLAN-
/// Motor-Capacidad-Pago.md): una evaluación debe reimprimirse idéntica años después aunque el
/// modelo cambie. Lee capacidad de pago (etapa 4), buró (etapa 3) y expediente; sólo el
/// Criterio del Analista (Grupo D) es manual — todo lo demás lo resuelve <see cref="MotorScoring"/>.
/// </summary>
public class EvaluarSolicitudHandler : IRequestHandler<EvaluarSolicitudCommand, EvaluacionDto>
{
    private readonly SigecDbContext _db;

    public EvaluarSolicitudHandler(SigecDbContext db)
    {
        _db = db;
    }

    public async Task<EvaluacionDto> Handle(EvaluarSolicitudCommand request, CancellationToken cancellationToken)
    {
        var solicitud = await _db.Solicitudes
            .Include(s => s.TipoProducto)
            .Include(s => s.DestinoCredito)
            .Include(s => s.Garantias).ThenInclude(g => g.GrupoGarantia)
            .Include(s => s.CondicionesCredito)
            .Include(s => s.Relacionados).ThenInclude(r => r.Cliente).ThenInclude(c => c.ActividadEconomica).ThenInclude(ae => ae!.SituacionLaboral)
            .FirstOrDefaultAsync(s => s.Id == request.SolicitudId, cancellationToken);
        if (solicitud is null)
        {
            throw new EntidadNoEncontradaException(nameof(Solicitud), request.SolicitudId);
        }

        var titular = solicitud.Relacionados.FirstOrDefault(r => r.EsTitular);
        if (titular is null)
        {
            throw new TitularInconsistenteException($"La solicitud '{solicitud.Id}' no tiene un titular entre sus relacionados.");
        }

        var condicionSolicitada = solicitud.CondicionesCredito.FirstOrDefault(c => c.Tipo == TipoCondicionCredito.Solicitada);
        if (condicionSolicitada is null)
        {
            throw new EntidadNoEncontradaException("CondicionCredito (Solicitada)", request.SolicitudId);
        }

        var capacidadPago = await _db.CapacidadPago
            .Where(cp => cp.SolicitudId == solicitud.Id)
            .OrderByDescending(cp => cp.FechaCalculo)
            .FirstOrDefaultAsync(cancellationToken);
        if (capacidadPago is null)
        {
            throw new CapacidadPagoFaltanteException(solicitud.NumeroSolicitud);
        }

        var politicaVigente = await _db.PoliticasCredito.FirstOrDefaultAsync(p => p.EsVigente, cancellationToken)
            ?? throw new EntidadNoEncontradaException(nameof(PoliticaCredito), "vigente");
        var vigenciaDias = politicaVigente.VigenciaBuroDias;
        var limiteVigencia = DateTime.UtcNow.AddDays(-vigenciaDias);

        var consultaBuro = await _db.ConsultasBuro
            .Include(c => c.Cuentas)
            .Where(c => c.SolicitudId == solicitud.Id && c.FechaConsulta >= limiteVigencia)
            .OrderByDescending(c => c.FechaConsulta)
            .FirstOrDefaultAsync(cancellationToken);
        if (consultaBuro is null)
        {
            throw new ConsultaBuroFaltanteException(solicitud.NumeroSolicitud);
        }

        var modeloVigente = await _db.ModelosScoring
            .Include(m => m.VariablesScoring).ThenInclude(v => v.GrupoIndicador)
            .Include(m => m.VariablesScoring).ThenInclude(v => v.Tramos)
            .Include(m => m.BandasRiesgo)
            .FirstOrDefaultAsync(m => m.EsVigente, cancellationToken)
            ?? throw new EntidadNoEncontradaException(nameof(ModeloScoring), "vigente");

        var variableCriterio = modeloVigente.VariablesScoring.First(v => v.Codigo == "CRITERIO_ANALISTA");
        if (!variableCriterio.Tramos.Any(t => string.Equals(t.ValorCategorico, request.Datos.CriterioAnalistaCodigo, StringComparison.OrdinalIgnoreCase)))
        {
            throw new CriterioAnalistaInvalidoException(request.Datos.CriterioAnalistaCodigo);
        }
        if (string.Equals(request.Datos.CriterioAnalistaCodigo, "CON_RESERVAS", StringComparison.OrdinalIgnoreCase)
            && string.IsNullOrWhiteSpace(request.Datos.JustificacionCriterio))
        {
            throw new JustificacionRequeridaException("El Criterio del Analista 'CON_RESERVAS'");
        }

        var valores = await ConstruirValoresAsync(_db, solicitud, titular, condicionSolicitada, capacidadPago, consultaBuro, request.Datos, cancellationToken);

        var resultado = MotorScoring.Evaluar(modeloVigente.VariablesScoring, valores);

        var porcentaje = resultado.Porcentaje;
        var aprobado = porcentaje >= politicaVigente.UmbralAprobacion;
        var permiteAutomatica = resultado.MaximoAplicable >= politicaVigente.MinimoBaseEvaluable;
        var banda = modeloVigente.BandasRiesgo.FirstOrDefault(b =>
            porcentaje >= b.PorcentajeDesde && (porcentaje < b.PorcentajeHasta || b.PorcentajeHasta == 100));

        var evaluacion = new Evaluacion
        {
            NumeroEvaluacion = await GenerarNumeroEvaluacionAsync(cancellationToken),
            SolicitudId = solicitud.Id,
            ModeloScoringId = modeloVigente.Id,
            PoliticaCreditoId = politicaVigente.Id,
            CapacidadPagoId = capacidadPago.Id,
            ConsultaBuroId = consultaBuro.Id,
            BandaRiesgoId = banda?.Id,
            Estado = EstadoEvaluacion.Completa,
            PuntajeObtenido = resultado.PuntajeObtenido,
            MaximoAplicable = resultado.MaximoAplicable,
            Porcentaje = resultado.Porcentaje,
            VariablesResueltas = resultado.VariablesResueltas,
            VariablesAplicables = resultado.VariablesAplicables,
            Aprobado = aprobado,
            PermiteAprobacionAutomatica = permiteAutomatica,
            AnalistaId = request.AnalistaId,
            FechaApertura = DateTime.UtcNow,
            FechaCierre = DateTime.UtcNow,
        };

        var variablesPorId = modeloVigente.VariablesScoring.ToDictionary(v => v.Id);
        foreach (var detalle in resultado.Detalles)
        {
            evaluacion.Detalles.Add(new DetalleEvaluacion
            {
                VariableScoringId = detalle.VariableScoringId,
                TramoScoringId = detalle.TramoScoringId,
                EstadoResolucion = detalle.Estado,
                ValorCrudo = detalle.ValorFormateado,
                ValorFormateado = detalle.ValorFormateado,
                EtiquetaTramo = detalle.EtiquetaTramo,
                PuntajeObtenido = detalle.Puntaje,
                PuntajeMaximo = detalle.PuntajeMaximo,
                MotivoNoAplica = detalle.MotivoNoAplica,
                JustificacionCalculo = detalle.JustificacionCalculo,
                EsManual = variablesPorId[detalle.VariableScoringId].TipoResolucion == TipoResolucionVariable.Manual,
            });
        }

        _db.Evaluaciones.Add(evaluacion);
        await _db.SaveChangesAsync(cancellationToken);

        return await CargarDtoAsync(evaluacion.Id, cancellationToken);
    }

    /// <summary>
    /// Traduce los datos ya archivados (capacidad, buró, expediente, solicitud) al formato
    /// crudo que espera <see cref="MotorScoring"/>. Es la única capa que sabe leer EF; el
    /// motor en sí es puro.
    /// </summary>
    private static async Task<Dictionary<string, ValorVariable>> ConstruirValoresAsync(
        SigecDbContext db, Solicitud solicitud, RelacionadoSolicitud titular, CondicionCredito condicionSolicitada,
        CapacidadPago capacidadPago, ConsultaBuro consultaBuro, EvaluarSolicitudRequest datos, CancellationToken cancellationToken)
    {
        var valores = new Dictionary<string, ValorVariable>();
        var ic = CultureInfo.InvariantCulture;

        // A. Capacidad de pago
        valores["CUOTA_INGRESOS"] = new("CUOTA_INGRESOS", true, null,
            capacidadPago.PorcentajeEndeudamiento, null,
            $"{capacidadPago.PorcentajeEndeudamiento:F2}%",
            $"({capacidadPago.CuotaSolicitada:N2} / {capacidadPago.IngresoGrupo:N2}) = {capacidadPago.PorcentajeEndeudamiento:F2}%");

        var excedentePct = capacidadPago.IngresoGrupo == 0
            ? 0m
            : Math.Round((capacidadPago.IngresoGrupo - capacidadPago.GastosDeclarados) / capacidadPago.IngresoGrupo * 100, 2);
        valores["EXCEDENTE_INGRESOS_GASTOS"] = new("EXCEDENTE_INGRESOS_GASTOS", true, null,
            excedentePct, null, $"{excedentePct:F2}%",
            $"(({capacidadPago.IngresoGrupo:N2} - {capacidadPago.GastosDeclarados:N2}) / {capacidadPago.IngresoGrupo:N2}) = {excedentePct:F2}%");

        var admiteInicial = solicitud.TipoProducto.AdmiteInicial;
        if (admiteInicial)
        {
            var pctInicial = condicionSolicitada.Monto == 0 ? 0m : Math.Round(condicionSolicitada.MontoInicial / condicionSolicitada.Monto * 100, 2);
            valores["VALOR_INICIAL"] = new("VALOR_INICIAL", true, null, pctInicial, null, $"{pctInicial:F2}%", null);
        }
        else
        {
            valores["VALOR_INICIAL"] = new("VALOR_INICIAL", false, "El producto no admite inicial.", null, null, null, null);
        }

        // B. Voluntad de pago
        valores["SCORE_CREDITO"] = new("SCORE_CREDITO", true, null, consultaBuro.Score, null, consultaBuro.Score.ToString(ic), null);

        var peorCastigo = consultaBuro.Cuentas
            .SelectMany(c => c.Comportamientos)
            .Where(m => m.Codigo.HasValue)
            .Select(m => (int)m.Codigo!.Value)
            .DefaultIfEmpty(0)
            .Max();
        valores["PEOR_CASTIGO_LEGAL"] = new("PEOR_CASTIGO_LEGAL", true, null, null, peorCastigo.ToString(ic), $"código {peorCastigo}", null);

        // Historial interno (Fase 11 — "el ciclo se cierra": docs/FLUJO-Solicitud-Credito.md §
        // Etapa 9): sólo aplica si algún relacionado que computa ingreso ya tuvo un préstamo
        // interno alguna vez. Si nunca tuvo, NoAplica — no se le puede pedir historial a quien
        // nunca fue sujeto de crédito aquí; eso es distinto de Ausente, que penaliza.
        var clienteIds = solicitud.Relacionados.Where(r => r.ComputaIngreso).Select(r => r.ClienteId).ToList();
        var tienePrestamosInternos = await db.Set<Prestamo>().AnyAsync(p => clienteIds.Contains(p.ClienteId), cancellationToken);

        if (!tienePrestamosInternos)
        {
            valores["CUOTAS_ATRASADAS_ACTUALES"] = new("CUOTAS_ATRASADAS_ACTUALES", false, "El socio no tiene préstamos internos previos.", null, null, null, null);
            valores["ATRASOS_HISTORIAL_INTERNO_6M"] = new("ATRASOS_HISTORIAL_INTERNO_6M", false, "El socio no tiene préstamos internos previos.", null, null, null, null);
        }
        else
        {
            var cuotasAtrasadasActuales = await db.Set<Cuota>()
                .Where(c => clienteIds.Contains(c.Prestamo.ClienteId) && c.Estado == EstadoCuota.Atrasada)
                .CountAsync(cancellationToken);
            valores["CUOTAS_ATRASADAS_ACTUALES"] = new("CUOTAS_ATRASADAS_ACTUALES", true, null, cuotasAtrasadasActuales, null, cuotasAtrasadasActuales.ToString(ic), null);

            // Atrasos en historial (6 meses): cuotas que vencieron en la ventana y siguen (o
            // llegaron a estar) en mora — proxy razonable sin una bitácora de eventos aparte,
            // ya que Cuota.Estado=Atrasada es la única señal de mora que persiste el sistema.
            var limiteHistorial = DateOnly.FromDateTime(DateTime.UtcNow.AddMonths(-6));
            var atrasosInterno = await db.Set<Cuota>()
                .Where(c => clienteIds.Contains(c.Prestamo.ClienteId) && c.Estado == EstadoCuota.Atrasada && c.FechaVencimiento >= limiteHistorial)
                .CountAsync(cancellationToken);
            valores["ATRASOS_HISTORIAL_INTERNO_6M"] = new("ATRASOS_HISTORIAL_INTERNO_6M", true, null, atrasosInterno, null, atrasosInterno.ToString(ic), null);
        }

        if (consultaBuro.Cuentas.Count > 0)
        {
            var ultimosSeisMeses = UltimosAnioMes(6);
            var atrasosExterno = consultaBuro.Cuentas
                .SelectMany(c => c.Comportamientos)
                .Count(m => ultimosSeisMeses.Contains(m.AnioMes) && m.Codigo is > 0);
            valores["ATRASOS_HISTORIAL_EXTERNO_6M"] = new("ATRASOS_HISTORIAL_EXTERNO_6M", true, null, atrasosExterno, null, atrasosExterno.ToString(ic), null);
        }
        else
        {
            valores["ATRASOS_HISTORIAL_EXTERNO_6M"] = new("ATRASOS_HISTORIAL_EXTERNO_6M", false, "El buró no reporta ninguna cuenta con vector disponible.", null, null, null, null);
        }

        // C. Sostenibilidad de ingresos
        var actividadTitular = titular.Cliente.ActividadEconomica;
        valores["SITUACION_LABORAL"] = new("SITUACION_LABORAL", true, null, null,
            actividadTitular?.SituacionLaboral.Codigo, actividadTitular?.SituacionLaboral.Nombre, null);

        var fechaMasAntigua = consultaBuro.Cuentas.Where(c => c.FechaApertura.HasValue).Select(c => c.FechaApertura!.Value).OrderBy(f => f).FirstOrDefault();
        var mesesExperiencia = fechaMasAntigua == default
            ? 0
            : (DateOnly.FromDateTime(DateTime.UtcNow).DayNumber - fechaMasAntigua.DayNumber) / 30;
        valores["MESES_EXPERIENCIA_CREDITICIA"] = new("MESES_EXPERIENCIA_CREDITICIA", true, null, mesesExperiencia, null, $"{mesesExperiencia} meses", null);

        var cuotaSolicitada = condicionSolicitada.CuotaCalculada ?? capacidadPago.CuotaSolicitada;
        var ahorrosEnCuotas = cuotaSolicitada == 0 ? 0m : Math.Round((actividadTitular?.Ahorros ?? 0) / cuotaSolicitada, 2);
        valores["AHORROS"] = new("AHORROS", true, null, ahorrosEnCuotas, null, $"{ahorrosEnCuotas:F2} cuotas",
            $"({actividadTitular?.Ahorros ?? 0:N2} / {cuotaSolicitada:N2}) = {ahorrosEnCuotas:F2} cuotas");

        // D. Otros criterios
        if (solicitud.TipoProducto.ExigeGarantia)
        {
            var grupoGarantia = solicitud.Garantias.FirstOrDefault()?.GrupoGarantia;
            valores["SCORING_GARANTIA"] = grupoGarantia is null
                ? new("SCORING_GARANTIA", true, null, null, null, null, "El producto exige garantía pero la solicitud no tiene ninguna registrada.")
                : new("SCORING_GARANTIA", true, null, null, grupoGarantia.Codigo, grupoGarantia.Nombre, null);
        }
        else
        {
            valores["SCORING_GARANTIA"] = new("SCORING_GARANTIA", false, "El producto no exige garantía.", null, null, null, null);
        }

        // El puntaje de FINALIDAD lo trae el propio catálogo de destinos
        // (DestinoCredito.PuntajeScoring), no un tramo categórico del modelo — así, dar de alta
        // un destino nuevo (o retocar su puntaje) desde su mantenimiento puntúa de inmediato,
        // sin editar el modelo de scoring aparte. Ver PuntajeDirecto en MotorScoring.
        valores["FINALIDAD"] = new("FINALIDAD", true, null, null, solicitud.DestinoCredito.Codigo,
            solicitud.DestinoCredito.Nombre, null, PuntajeDirecto: solicitud.DestinoCredito.PuntajeScoring);

        valores["CRITERIO_ANALISTA"] = new("CRITERIO_ANALISTA", true, null, null, datos.CriterioAnalistaCodigo,
            datos.CriterioAnalistaCodigo, datos.JustificacionCriterio);

        return valores;
    }

    private static HashSet<int> UltimosAnioMes(int meses)
    {
        var conjunto = new HashSet<int>();
        var fecha = DateTime.UtcNow;
        for (var i = 0; i < meses; i++)
        {
            var f = fecha.AddMonths(-i);
            conjunto.Add(f.Year * 100 + f.Month);
        }
        return conjunto;
    }

    private async Task<string> GenerarNumeroEvaluacionAsync(CancellationToken cancellationToken)
    {
        var anio = DateTime.UtcNow.Year;
        var prefijo = $"EVA-{anio}-";

        var ultimoNumero = await _db.Evaluaciones
            .Where(e => e.NumeroEvaluacion.StartsWith(prefijo))
            .Select(e => e.NumeroEvaluacion)
            .OrderByDescending(n => n)
            .FirstOrDefaultAsync(cancellationToken);

        var siguienteCorrelativo = 1;
        if (ultimoNumero is not null && int.TryParse(ultimoNumero.AsSpan(prefijo.Length), out var ultimoCorrelativo))
        {
            siguienteCorrelativo = ultimoCorrelativo + 1;
        }

        return $"{prefijo}{siguienteCorrelativo:D5}";
    }

    internal async Task<EvaluacionDto> CargarDtoAsync(Guid evaluacionId, CancellationToken cancellationToken)
    {
        var evaluacion = await _db.Evaluaciones
            .AsNoTracking()
            .Include(e => e.ModeloScoring)
            .Include(e => e.PoliticaCredito)
            .Include(e => e.BandaRiesgo)
            .Include(e => e.Detalles).ThenInclude(d => d.VariableScoring).ThenInclude(v => v.GrupoIndicador)
            .Include(e => e.Detalles).ThenInclude(d => d.VariableScoring).ThenInclude(v => v.OrigenDato)
            .FirstAsync(e => e.Id == evaluacionId, cancellationToken);

        return MapearDto(evaluacion);
    }

    internal static EvaluacionDto MapearDto(Evaluacion evaluacion) => new(
        evaluacion.Id,
        evaluacion.NumeroEvaluacion,
        evaluacion.SolicitudId,
        evaluacion.ModeloScoring.NumeroVersion,
        evaluacion.PoliticaCredito.NumeroVersion,
        evaluacion.Estado.ToString(),
        evaluacion.PuntajeObtenido,
        evaluacion.MaximoAplicable,
        evaluacion.Porcentaje,
        evaluacion.VariablesResueltas,
        evaluacion.VariablesAplicables,
        evaluacion.Aprobado,
        evaluacion.PermiteAprobacionAutomatica,
        evaluacion.BandaRiesgo?.Nombre,
        evaluacion.BandaRiesgo?.Decision.ToString(),
        evaluacion.FechaApertura,
        evaluacion.FechaCierre,
        evaluacion.Detalles
            .OrderBy(d => d.VariableScoring.GrupoIndicador.Orden).ThenBy(d => d.VariableScoring.Orden)
            .Select(d => new DetalleEvaluacionDto(
                d.Id, d.VariableScoringId, d.VariableScoring.Codigo, d.VariableScoring.Nombre, d.VariableScoring.GrupoIndicador.Letra,
                d.EstadoResolucion.ToString(), d.EtiquetaTramo, d.PuntajeObtenido, d.PuntajeMaximo,
                d.MotivoNoAplica, d.ValorFormateado, d.JustificacionCalculo,
                d.VariableScoring.OrigenDato.Codigo, d.VariableScoring.OrigenDato.Nombre,
                d.VariableScoring.PermiteSobrescritura, d.FueSobrescrito, d.EsManual))
            .ToList());
}
