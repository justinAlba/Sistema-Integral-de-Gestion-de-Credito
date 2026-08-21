/**
 * Cálculo de capacidad de pago y consolidación del puntaje.
 *
 * Estas funciones son la referencia de la lógica hasta que el backend .NET la
 * reemplace (`SIGEC.Domain.CalculadoraCapacidadPago` y `MotorScoring`). Se
 * mantienen puras a propósito: reciben datos, devuelven datos, no leen estado
 * ni fechas. Eso es lo que las hace reproducibles — la misma entrada da la
 * misma salida hoy y dentro de cinco años.
 *
 * Ver docs/PLAN-Motor-Capacidad-Pago.md §4.3 y §5.bis.
 */

import {
  BandaRiesgoCodigo,
  EstadoResolucion,
  cuentaEnDenominador,
  type CapacidadPago,
  type EvaluacionMotor,
  type PoliticaCredito,
  type ResultadoCapacidad,
  type ResultadoEvaluacion,
} from '../types/motorScoring'

/* ────────────────────────────────────────────────────────────────────────────
   Capacidad de pago
   ──────────────────────────────────────────────────────────────────────────── */

/**
 * Los dos topes de política aplican a la vez y manda el menor.
 *
 * - `topeRatio` es la regla visible al socio: 33% del ingreso bruto.
 * - `topeResidual` impide prestar a quien ya tiene el ingreso comprometido,
 *   aunque el ratio de la cuota nueva se vea holgado.
 *
 * Simetría del grupo: la carga externa suma las cuotas del buró de los MISMOS
 * relacionados cuyo ingreso entra al numerador. Sumar ingresos sin sumar deudas
 * infla la capacidad de forma sistemática.
 */
export function calcularCapacidad(
  capacidad: CapacidadPago,
  politica: PoliticaCredito,
): ResultadoCapacidad {
  const ingresoGrupo = capacidad.relacionados
    .filter((r) => r.computaIngreso)
    .reduce((total, r) => total + r.ingresoMensual, 0)

  const cargaExterna = capacidad.cuentasBuro.reduce((total, c) => total + c.cuotaMinima, 0)
  const cargaActual = capacidad.cargaInterna + cargaExterna

  // Reintegro ⊆ CargaActual: sólo cuentas ya contadas en la carga pueden
  // marcarse para consolidar, así que sumarlo de vuelta no es doble conteo.
  const reintegro = capacidad.permiteReintegro
    ? capacidad.cuentasBuro.filter((c) => c.seConsolida).reduce((t, c) => t + c.cuotaMinima, 0)
    : 0

  const capacidadBase = ingresoGrupo - capacidad.gastosDeclarados - cargaActual

  const topeRatio = ingresoGrupo * (politica.porcentajeMaxEndeudamiento / 100)
  const topeResidual =
    (capacidadBase + reintegro) *
    capacidad.factorDestino *
    (politica.porcentajeMaxComprometible / 100)

  const cuotaMaxima = Math.min(topeRatio, topeResidual)
  const topeQueManda = topeRatio <= topeResidual ? 'ratio' : 'residual'

  // El indicador siempre se calcula sobre el ingreso BRUTO del grupo, no sobre
  // la capacidad residual. Es la misma base que ve el socio.
  const porcentajeEndeudamiento =
    ingresoGrupo > 0 ? (capacidad.cuotaSolicitada / ingresoGrupo) * 100 : 0

  return {
    ingresoGrupo,
    cargaExterna,
    cargaActual,
    reintegro,
    capacidadBase,
    topeRatio,
    topeResidual,
    cuotaMaxima,
    topeQueManda,
    porcentajeEndeudamiento,
    beneficioConsolidacion: reintegro - capacidad.cuotaSolicitada,
    cabeEnCapacidad: capacidad.cuotaSolicitada <= cuotaMaxima,
  }
}

/* ────────────────────────────────────────────────────────────────────────────
   Consolidación del puntaje
   ──────────────────────────────────────────────────────────────────────────── */

/**
 * El umbral y las bandas se leen sobre el PORCENTAJE (obtenido ÷ máximo
 * aplicable), no sobre el puntaje absoluto. Cuando todas las variables aplican,
 * el máximo vale 100 y ambas cifras coinciden.
 *
 * El candado de `minimoBaseEvaluable` existe porque un porcentaje calculado
 * sobre una base pequeña deja de ser comparable: 3 de 3 puntos es 100% y no
 * significa nada. Sin él, marcar variables como "no aplica" sería la puerta
 * trasera del umbral.
 */
export function calcularResultadoEvaluacion(evaluacion: EvaluacionMotor): ResultadoEvaluacion {
  const { indicadores, politica } = evaluacion

  const aplicables = indicadores.filter((i) => cuentaEnDenominador(i.estadoResolucion))

  const puntajeObtenido = indicadores.reduce((total, i) => total + i.puntajeObtenido, 0)
  const maximoAplicable = aplicables.reduce((total, i) => total + i.puntajeMaximo, 0)
  const maximoTotal = indicadores.reduce((total, i) => total + i.puntajeMaximo, 0)

  const porcentaje = maximoAplicable > 0 ? (puntajeObtenido / maximoAplicable) * 100 : 0
  const porcentajeSobreCien = maximoTotal > 0 ? (puntajeObtenido / maximoTotal) * 100 : 0

  const variablesResueltas = aplicables.filter(
    (i) => i.estadoResolucion !== EstadoResolucion.SinEspecificar,
  ).length

  const permiteAprobacionAutomatica = maximoAplicable >= politica.minimoBaseEvaluable

  return {
    puntajeObtenido,
    maximoAplicable,
    porcentaje,
    porcentajeSobreCien,
    variablesResueltas,
    variablesAplicables: aplicables.length,
    aprobado: porcentaje >= politica.umbralAprobacion,
    banda: clasificarBanda(porcentaje),
    permiteAprobacionAutomatica,
    cantidadNoAplica: indicadores.length - aplicables.length,
  }
}

/** Bandas del modelo semilla: [80,100] · [60,80) · [0,60). */
export function clasificarBanda(porcentaje: number): BandaRiesgoCodigo {
  if (porcentaje >= 80) return BandaRiesgoCodigo.BajoRiesgo
  if (porcentaje >= 60) return BandaRiesgoCodigo.RiesgoModerado
  return BandaRiesgoCodigo.AltoRiesgo
}

/** Puntos obtenidos y máximo aplicable de un grupo (A/B/C/D). */
export function totalesDelGrupo(
  evaluacion: EvaluacionMotor,
  letra: 'A' | 'B' | 'C' | 'D',
): { obtenido: number; maximo: number } {
  const delGrupo = evaluacion.indicadores.filter((i) => i.grupo === letra)
  return {
    obtenido: delGrupo.reduce((t, i) => t + i.puntajeObtenido, 0),
    maximo: delGrupo
      .filter((i) => cuentaEnDenominador(i.estadoResolucion))
      .reduce((t, i) => t + i.puntajeMaximo, 0),
  }
}

/**
 * La consulta de buró vence a los N días de política. El estado `Vencida` no se
 * persiste: se deriva aquí, porque persistirlo obligaría a un proceso que
 * recorra las evaluaciones y entre ejecución y ejecución la base mentiría.
 */
export function buroVencido(
  fechaConsultaIso: string,
  vigenciaDias: number,
  ahora = new Date(),
): boolean {
  const consulta = new Date(fechaConsultaIso)
  const diasTranscurridos = (ahora.getTime() - consulta.getTime()) / (1000 * 60 * 60 * 24)
  return diasTranscurridos > vigenciaDias
}
