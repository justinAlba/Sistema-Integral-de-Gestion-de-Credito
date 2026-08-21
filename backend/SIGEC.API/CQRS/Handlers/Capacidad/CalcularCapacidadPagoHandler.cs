using MediatR;
using Microsoft.EntityFrameworkCore;
using SIGEC.API.Contracts.Capacidad;
using SIGEC.API.CQRS.Commands.Capacidad;
using SIGEC.Domain.Entities;
using SIGEC.Domain.Enums;
using SIGEC.Domain.Exceptions;
using SIGEC.Domain.Servicios;
using SIGEC.Infrastructure.Persistence;

namespace SIGEC.API.CQRS.Handlers.Capacidad;

/// <summary>
/// Etapa 4 del flujo — calcula y archiva la capacidad de pago. Es una desnormalización
/// deliberada (docs/MODELO-DATOS.md §3.4): se guarda el resultado calculado, no una
/// referencia, porque una decisión de crédito debe poder reimprimirse idéntica años
/// después aunque el expediente cambie.
///
/// Requiere, en este orden: condiciones solicitadas, al menos un titular con ingreso,
/// y una <see cref="ConsultaBuro"/> vigente PROPIA de esta solicitud — no se reutiliza
/// la de otra solicitud del mismo cliente, porque el trigger
/// <c>TR_DeudasConsolidadas_ValidarConsulta</c> exige que la cuenta a consolidar
/// pertenezca a la consulta de la MISMA solicitud.
/// </summary>
public class CalcularCapacidadPagoHandler : IRequestHandler<CalcularCapacidadPagoCommand, CapacidadPagoDto>
{
    private readonly SigecDbContext _db;

    public CalcularCapacidadPagoHandler(SigecDbContext db)
    {
        _db = db;
    }

    public async Task<CapacidadPagoDto> Handle(CalcularCapacidadPagoCommand request, CancellationToken cancellationToken)
    {
        var solicitud = await _db.Solicitudes
            .Include(s => s.DestinoCredito)
            .Include(s => s.CondicionesCredito)
            .Include(s => s.Relacionados).ThenInclude(r => r.Cliente).ThenInclude(c => c.ActividadEconomica)
            .FirstOrDefaultAsync(s => s.Id == request.SolicitudId, cancellationToken);
        if (solicitud is null)
        {
            throw new EntidadNoEncontradaException(nameof(Solicitud), request.SolicitudId);
        }

        var condicionSolicitada = solicitud.CondicionesCredito
            .FirstOrDefault(c => c.Tipo == TipoCondicionCredito.Solicitada);
        if (condicionSolicitada is null)
        {
            throw new EntidadNoEncontradaException("CondicionCredito (Solicitada)", request.SolicitudId);
        }

        var titular = solicitud.Relacionados.FirstOrDefault(r => r.EsTitular);
        if (titular is null)
        {
            throw new TitularInconsistenteException(
                $"La solicitud '{solicitud.Id}' no tiene un titular entre sus relacionados.");
        }

        // Buró propio de ESTA solicitud, vigente según la política actual.
        var politicaVigente = await _db.PoliticasCredito.FirstOrDefaultAsync(p => p.EsVigente, cancellationToken);
        var vigenciaDias = politicaVigente?.VigenciaBuroDias ?? 30;
        var limiteVigencia = DateTime.UtcNow.AddDays(-vigenciaDias);

        var consultaBuro = await _db.ConsultasBuro
            .Include(c => c.Cuentas).ThenInclude(cu => cu.Acreedor)
            .Where(c => c.SolicitudId == solicitud.Id && c.FechaConsulta >= limiteVigencia)
            .OrderByDescending(c => c.FechaConsulta)
            .FirstOrDefaultAsync(cancellationToken);
        if (consultaBuro is null)
        {
            throw new ConsultaBuroFaltanteException(solicitud.NumeroSolicitud);
        }

        // Ingreso del grupo: sólo relacionados que computan ingreso. IngresoReconocido
        // (ajuste del analista) manda sobre el declarado en el expediente si viene informado.
        var ingresoGrupo = solicitud.Relacionados
            .Where(r => r.ComputaIngreso)
            .Sum(r => r.IngresoReconocido
                ?? ((r.Cliente.ActividadEconomica?.IngresoMensual ?? 0)
                    + (r.Cliente.ActividadEconomica?.OtrosIngresos ?? 0)
                    + (r.Cliente.ActividadEconomica?.Remesas ?? 0)));

        // Gastos declarados: suma de TODOS los relacionados que computan ingreso, no sólo el
        // titular — si el ingreso del grupo suma al aval/cónyuge, sus gastos también deben
        // restar de la capacidad base, igual que ya se hace con su ingreso y su carga (buró).
        var gastosDeclarados = solicitud.Relacionados
            .Where(r => r.ComputaIngreso)
            .Sum(r => r.Cliente.ActividadEconomica?.GastosMensuales ?? 0);

        // Cuentas que el analista marcó como "ya reflejadas en los gastos declarados" —
        // se excluyen de CargaExterna para no restar esa cuota dos veces (p. ej. un préstamo
        // o un pago de telecom que el cliente ya declaró a mano en el expediente).
        var cuentasExcluidasIds = request.Datos.CuentasExcluidas.Select(c => c.CuentaBuroId).ToHashSet();
        var solapeConConsolidar = cuentasExcluidasIds.Intersect(request.Datos.CuentasAConsolidar).ToList();
        if (solapeConConsolidar.Count > 0)
        {
            throw new CuentaBuroInvalidaParaConsolidarException(solapeConConsolidar[0]);
        }

        var cuentasExcluidas = new List<(CuentaBuro Cuenta, string Motivo)>();
        foreach (var exclusion in request.Datos.CuentasExcluidas)
        {
            var cuenta = consultaBuro.Cuentas.FirstOrDefault(c => c.Id == exclusion.CuentaBuroId);
            if (cuenta is null)
            {
                throw new CuentaBuroInvalidaParaConsolidarException(exclusion.CuentaBuroId);
            }
            cuentasExcluidas.Add((cuenta, exclusion.Motivo));
        }

        // Carga externa: cuotas de TODAS las cuentas de la consulta del titular, menos las
        // excluidas explícitamente. Simplificación documentada: Fase 4 sólo consulta el buró
        // del titular (no de cada cosolicitante), así que por ahora es la única fuente de
        // carga externa disponible.
        var cargaExterna = consultaBuro.Cuentas
            .Where(c => !cuentasExcluidasIds.Contains(c.Id))
            .Sum(c => c.CuotaMinima);

        // Carga interna: cuotas de préstamos internos vigentes de los relacionados que computan
        // ingreso. Los préstamos (Fase 11) todavía no se originan en el sistema, así que hoy da
        // siempre 0 — el cálculo ya está listo para cuando existan.
        var clienteIds = solicitud.Relacionados.Where(r => r.ComputaIngreso).Select(r => r.ClienteId).ToList();
        var cargaInterna = await _db.Prestamos
            .Where(p => clienteIds.Contains(p.ClienteId) && p.Estado == EstadoPrestamo.Vigente)
            .Include(p => p.CondicionCredito)
            .SumAsync(p => p.CondicionCredito.CuotaCalculada ?? 0, cancellationToken);

        // Reintegro: sólo si el destino lo permite, y sólo cuentas de la consulta de ESTA solicitud
        // (mismo invariante que el trigger de base de datos, verificado aquí para dar un error
        // de dominio claro en vez de una excepción SQL).
        decimal reintegro = 0;
        var cuentasParaConsolidar = new List<CuentaBuro>();
        if (request.Datos.CuentasAConsolidar.Count > 0)
        {
            if (!solicitud.DestinoCredito.PermiteReintegro)
            {
                throw new DestinoNoPermiteReintegroException(solicitud.DestinoCredito.Nombre);
            }

            foreach (var cuentaId in request.Datos.CuentasAConsolidar)
            {
                var cuenta = consultaBuro.Cuentas.FirstOrDefault(c => c.Id == cuentaId);
                if (cuenta is null)
                {
                    throw new CuentaBuroInvalidaParaConsolidarException(cuentaId);
                }
                cuentasParaConsolidar.Add(cuenta);
                reintegro += cuenta.CuotaMinima;
            }
        }

        // Factor de destino, acotado por la política vigente (§4.4 del plan: el tope se apaga
        // desde PoliticasCredito, no editando el catálogo de destinos).
        var factorMaximo = politicaVigente?.FactorDestinoMaximo ?? 1.05m;
        var factorDestinoAplicado = Math.Min(solicitud.DestinoCredito.FactorCapacidad, factorMaximo);

        // Cuota solicitada: si ya se calculó y quedó archivada, se reutiliza (reproducibilidad);
        // si no, se calcula ahora con el método francés y se archiva en la condición.
        if (condicionSolicitada.CuotaCalculada is null)
        {
            condicionSolicitada.CuotaCalculada = GeneradorAmortizacion.CalcularCuota(
                condicionSolicitada.Monto, condicionSolicitada.TasaAnual, condicionSolicitada.PlazoMeses);
        }
        var cuotaSolicitada = condicionSolicitada.CuotaCalculada.Value;

        var porcentajeMaxEndeudamiento = politicaVigente?.PorcentajeMaxEndeudamiento ?? 33m;
        var porcentajeMaxComprometible = politicaVigente?.PorcentajeMaxComprometible ?? 40m;

        var resultado = CalculadoraCapacidadPago.Calcular(new EntradaCapacidadPago(
            IngresoGrupo: ingresoGrupo,
            GastosDeclarados: gastosDeclarados,
            CargaInterna: cargaInterna,
            CargaExterna: cargaExterna,
            Reintegro: reintegro,
            FactorDestinoAplicado: factorDestinoAplicado,
            CuotaSolicitada: cuotaSolicitada,
            PorcentajeMaxEndeudamiento: porcentajeMaxEndeudamiento,
            PorcentajeMaxComprometible: porcentajeMaxComprometible));

        var capacidadPago = new CapacidadPago
        {
            SolicitudId = solicitud.Id,
            CondicionCreditoId = condicionSolicitada.Id,
            PoliticaCreditoId = politicaVigente?.Id ?? throw new EntidadNoEncontradaException(nameof(PoliticaCredito), "vigente"),
            DestinoCreditoId = solicitud.DestinoCreditoId,
            IngresoGrupo = ingresoGrupo,
            GastosDeclarados = gastosDeclarados,
            CargaInterna = cargaInterna,
            CargaExterna = cargaExterna,
            Reintegro = reintegro,
            CapacidadBase = resultado.CapacidadBase,
            FactorDestinoAplicado = factorDestinoAplicado,
            TopeRatio = resultado.TopeRatio,
            TopeResidual = resultado.TopeResidual,
            CuotaMaxima = resultado.CuotaMaxima,
            CuotaSolicitada = cuotaSolicitada,
            PorcentajeEndeudamiento = resultado.PorcentajeEndeudamiento,
            BeneficioConsolidacion = resultado.BeneficioConsolidacion,
            CabeEnCapacidad = resultado.CabeEnCapacidad,
            FechaCalculo = DateTime.UtcNow,
        };

        foreach (var cuenta in cuentasParaConsolidar)
        {
            capacidadPago.DeudasConsolidadas.Add(new DeudaConsolidada
            {
                CuentaBuroId = cuenta.Id,
                CuotaCancelada = cuenta.CuotaMinima,
                BalanceCancelado = cuenta.BalanceActual,
            });
        }

        foreach (var (cuenta, motivo) in cuentasExcluidas)
        {
            capacidadPago.CuentasExcluidas.Add(new CuentaExcluidaCarga
            {
                CuentaBuroId = cuenta.Id,
                CuotaExcluida = cuenta.CuotaMinima,
                Motivo = motivo,
            });
        }

        _db.CapacidadPago.Add(capacidadPago);
        await _db.SaveChangesAsync(cancellationToken);

        return MapearDto(
            capacidadPago, solicitud.DestinoCredito.Nombre, cuentasParaConsolidar,
            cuentasExcluidas, ConstruirRelacionadosIngreso(solicitud));
    }

    /// <summary>Mismo criterio que el cálculo de IngresoGrupo más arriba, pero por persona — para que la pantalla muestre el desglose real.</summary>
    internal static List<RelacionadoIngresoDto> ConstruirRelacionadosIngreso(Solicitud solicitud) =>
        solicitud.Relacionados.Select(r => new RelacionadoIngresoDto(
            r.Id,
            r.ClienteId,
            $"{r.Cliente.Nombres} {r.Cliente.Apellidos}",
            r.TipoRelacionadoId,
            r.ComputaIngreso,
            r.IngresoReconocido ?? ((r.Cliente.ActividadEconomica?.IngresoMensual ?? 0) + (r.Cliente.ActividadEconomica?.OtrosIngresos ?? 0) + (r.Cliente.ActividadEconomica?.Remesas ?? 0))
        )).ToList();

    internal static CapacidadPagoDto MapearDto(
        CapacidadPago capacidadPago, string destinoNombre, IReadOnlyList<CuentaBuro> cuentasConsolidadas,
        IReadOnlyList<(CuentaBuro Cuenta, string Motivo)> cuentasExcluidas,
        IReadOnlyList<RelacionadoIngresoDto> relacionadosIngreso) => new(
        capacidadPago.Id,
        capacidadPago.SolicitudId,
        capacidadPago.CondicionCreditoId,
        capacidadPago.DestinoCreditoId,
        destinoNombre,
        capacidadPago.IngresoGrupo,
        capacidadPago.GastosDeclarados,
        capacidadPago.CargaInterna,
        capacidadPago.CargaExterna,
        capacidadPago.CargaInterna + capacidadPago.CargaExterna,
        capacidadPago.Reintegro,
        capacidadPago.CapacidadBase,
        capacidadPago.FactorDestinoAplicado,
        capacidadPago.TopeRatio,
        capacidadPago.TopeResidual,
        capacidadPago.CuotaMaxima,
        capacidadPago.TopeRatio <= capacidadPago.TopeResidual ? "Ratio" : "Residual",
        capacidadPago.CuotaSolicitada,
        capacidadPago.PorcentajeEndeudamiento,
        capacidadPago.BeneficioConsolidacion,
        capacidadPago.CabeEnCapacidad,
        capacidadPago.FechaCalculo,
        cuentasConsolidadas.Select(c => new CuentaConsolidadaDto(c.Id, c.Acreedor?.Nombre ?? string.Empty, c.CuotaMinima, c.BalanceActual)).ToList(),
        cuentasExcluidas.Select(e => new CuentaExcluidaDto(e.Cuenta.Id, e.Cuenta.Acreedor?.Nombre ?? string.Empty, e.Cuenta.CuotaMinima, e.Motivo)).ToList(),
        relacionadosIngreso);
}
