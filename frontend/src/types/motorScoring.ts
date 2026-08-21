// Motor de capacidad de pago y scoring — modelo v2.
//
// Refleja el diseño de docs/PLAN-Motor-Capacidad-Pago.md. Convive con
// types/evaluacion.ts (modelo v1) mientras se migra: v1 sigue sirviendo las
// pantallas viejas, v2 sirve el proceso estratégico.
//
// Enums como objetos `as const` — el proyecto corre con erasableSyntaxOnly.

/* ────────────────────────────────────────────────────────────────────────────
   Origen del dato
   ──────────────────────────────────────────────────────────────────────────── */

/**
 * De dónde bebe cada indicador. Determina qué debe estar disponible antes de
 * poder evaluar, y es lo que permite decir "faltan 2 indicadores porque no se
 * ha consultado el buró" en vez de simplemente puntuar 0.
 */
export const OrigenDato = {
  Expediente: 1,
  Core: 2,
  Buro: 3,
  Solicitud: 4,
  Garantia: 5,
  Calculo: 6,
} as const
export type OrigenDato = (typeof OrigenDato)[keyof typeof OrigenDato]

export const origenDatoLabels: Record<OrigenDato, string> = {
  [OrigenDato.Expediente]: 'Expediente',
  [OrigenDato.Core]: 'Core',
  [OrigenDato.Buro]: 'Buró',
  [OrigenDato.Solicitud]: 'Solicitud',
  [OrigenDato.Garantia]: 'Garantía',
  [OrigenDato.Calculo]: 'Cálculo',
}

/** Si la ausencia del origen impide completar la evaluación. */
export const origenBloqueaEvaluacion: Record<OrigenDato, boolean> = {
  [OrigenDato.Expediente]: true,
  [OrigenDato.Core]: false,
  [OrigenDato.Buro]: true,
  [OrigenDato.Solicitud]: true,
  [OrigenDato.Garantia]: false,
  [OrigenDato.Calculo]: true,
}

/* ────────────────────────────────────────────────────────────────────────────
   Estado de resolución — el corazón del cálculo del porcentaje
   ──────────────────────────────────────────────────────────────────────────── */

/**
 * Distingue "no tengo el dato" de "esto no aplica aquí", que es la corrección
 * central del modelo v2.
 *
 * - `Resuelta`  suma puntos y suma al denominador
 * - `Ausente`   suma 0 puntos y SÍ suma al denominador (penaliza)
 * - `NoAplica`  sale del denominador por completo
 * - `SinEspecificar` aún no se resolvió; cuenta contra la completitud
 *
 * Sin `NoAplica`, un socio sin garantía en un producto que no la exige se ve
 * igual que uno cuya garantía es mala.
 */
export const EstadoResolucion = {
  Resuelta: 1,
  Ausente: 2,
  NoAplica: 3,
  SinEspecificar: 4,
} as const
export type EstadoResolucion = (typeof EstadoResolucion)[keyof typeof EstadoResolucion]

export const estadoResolucionLabels: Record<EstadoResolucion, string> = {
  [EstadoResolucion.Resuelta]: 'Resuelta',
  [EstadoResolucion.Ausente]: 'Dato ausente',
  [EstadoResolucion.NoAplica]: 'No aplica',
  [EstadoResolucion.SinEspecificar]: 'Sin especificar',
}

/** Sólo `NoAplica` sale del denominador. */
export function cuentaEnDenominador(estado: EstadoResolucion): boolean {
  return estado !== EstadoResolucion.NoAplica
}

export const TipoResolucion = {
  Automatica: 1,
  Manual: 2,
} as const
export type TipoResolucion = (typeof TipoResolucion)[keyof typeof TipoResolucion]

/* ────────────────────────────────────────────────────────────────────────────
   Estructura del modelo
   ──────────────────────────────────────────────────────────────────────────── */

export interface GrupoIndicador {
  letra: 'A' | 'B' | 'C' | 'D'
  nombre: string
  descripcion: string
  puntajeMaximo: number
}

export const GRUPOS_INDICADOR: GrupoIndicador[] = [
  {
    letra: 'A',
    nombre: 'Capacidad de Pago',
    descripcion: '¿Le da el bolsillo?',
    puntajeMaximo: 35,
  },
  {
    letra: 'B',
    nombre: 'Facilidad de Pago',
    descripcion: '¿Paga cuando puede?',
    puntajeMaximo: 35,
  },
  {
    letra: 'C',
    nombre: 'Rentabilidad de Ingresos',
    descripcion: '¿El ingreso se mantiene?',
    puntajeMaximo: 20,
  },
  {
    letra: 'D',
    nombre: 'Otros Criterios',
    descripcion: 'Juicio del analista y contexto',
    puntajeMaximo: 10,
  },
]

/** Opción cualitativa de una variable manual. */
export interface OpcionManual {
  codigo: string
  etiqueta: string
  puntaje: number
}

/**
 * Un indicador ya resuelto dentro de una evaluación concreta.
 *
 * Guarda el valor crudo Y el tramo que aplicó, porque son dos cosas distintas
 * (§3.0 del plan): `resolverCampoFuente` produce "780 puntos DataCrédito",
 * `encontrarTramo` produce "Riesgo bajo = 9 pts". Mostrar sólo el segundo deja
 * al analista sin poder explicar el resultado.
 */
export interface IndicadorEvaluado {
  id: string
  codigo: string
  nombre: string
  descripcion: string
  grupo: 'A' | 'B' | 'C' | 'D'
  origen: OrigenDato
  tipoResolucion: TipoResolucion
  estadoResolucion: EstadoResolucion
  /** Valor en su unidad natural: 780, 4.06, 60. `null` si no se resolvió. */
  valorCrudo: string | null
  /** Unidad del valor crudo, para mostrarla junto al dato. */
  unidadNatural: string | null
  /** Lectura del tramo aplicado: "Riesgo bajo [700, 800)". */
  etiquetaTramo: string | null
  puntajeObtenido: number
  puntajeMaximo: number
  /** Por qué no aplica. Se muestra en vez de un cero sin explicación. */
  motivoNoAplica: string | null
  /** Términos visibles del cálculo: "(11,895.00 / 292,985.00) = 4.06%". */
  justificacionCalculo: string | null
  /** Candado a nivel del modelo. El otro candado es el permiso del rol. */
  permiteSobrescritura: boolean
  fueSobrescrito: boolean
  /** Sólo en variables manuales. */
  opcionesManuales: OpcionManual[] | null
  opcionManualSeleccionada: string | null
}

/* ────────────────────────────────────────────────────────────────────────────
   Resultado
   ──────────────────────────────────────────────────────────────────────────── */

export const BandaRiesgoCodigo = {
  BajoRiesgo: 1,
  RiesgoModerado: 2,
  AltoRiesgo: 3,
} as const
export type BandaRiesgoCodigo = (typeof BandaRiesgoCodigo)[keyof typeof BandaRiesgoCodigo]

export const bandaLabels: Record<BandaRiesgoCodigo, string> = {
  [BandaRiesgoCodigo.BajoRiesgo]: 'Bajo riesgo',
  [BandaRiesgoCodigo.RiesgoModerado]: 'Riesgo moderado',
  [BandaRiesgoCodigo.AltoRiesgo]: 'Alto riesgo',
}

export const bandaDecisionLabels: Record<BandaRiesgoCodigo, string> = {
  [BandaRiesgoCodigo.BajoRiesgo]: 'Aprobación automática',
  [BandaRiesgoCodigo.RiesgoModerado]: 'Aprobación condicionada',
  [BandaRiesgoCodigo.AltoRiesgo]: 'Revisión manual obligatoria',
}

export const bandaBadgeVariant: Record<BandaRiesgoCodigo, 'success' | 'warning' | 'danger'> = {
  [BandaRiesgoCodigo.BajoRiesgo]: 'success',
  [BandaRiesgoCodigo.RiesgoModerado]: 'warning',
  [BandaRiesgoCodigo.AltoRiesgo]: 'danger',
}

export const EstadoEvaluacion = {
  SinEvaluar: 1,
  EnProceso: 2,
  Completa: 3,
} as const
export type EstadoEvaluacion = (typeof EstadoEvaluacion)[keyof typeof EstadoEvaluacion]

export const estadoEvaluacionLabels: Record<EstadoEvaluacion, string> = {
  [EstadoEvaluacion.SinEvaluar]: 'Sin evaluar',
  [EstadoEvaluacion.EnProceso]: 'En proceso',
  [EstadoEvaluacion.Completa]: 'Completa',
}

/** Parámetros de política, congelados al abrir la evaluación. */
export interface PoliticaCredito {
  numeroVersion: number
  umbralAprobacion: number
  minimoBaseEvaluable: number
  porcentajeMaxEndeudamiento: number
  porcentajeMaxComprometible: number
  factorDestinoMaximo: number
  vigenciaBuroDias: number
}

export interface EvaluacionMotor {
  id: string
  numeroEvaluacion: string
  solicitudId: string
  numeroSolicitud: string
  clienteNombre: string
  destinoNombre: string
  productoNombre: string

  /** Versiones congeladas AL ABRIR la evaluación, no al completarla. */
  modeloVersion: number
  politica: PoliticaCredito

  estado: EstadoEvaluacion
  fechaApertura: string
  /** Fecha de la consulta de buró que la sustenta. Determina si está vencida. */
  fechaConsultaBuro: string
  analista: string

  indicadores: IndicadorEvaluado[]
}

/** Resultado derivado. Se calcula, no se persiste desde el mock. */
export interface ResultadoEvaluacion {
  puntajeObtenido: number
  maximoAplicable: number
  /** puntajeObtenido / maximoAplicable × 100 */
  porcentaje: number
  /** Lo que daría contando las NoAplica como cero. Para la nota comparativa. */
  porcentajeSobreCien: number
  variablesResueltas: number
  variablesAplicables: number
  aprobado: boolean
  banda: BandaRiesgoCodigo
  permiteAprobacionAutomatica: boolean
  cantidadNoAplica: number
}

/* ────────────────────────────────────────────────────────────────────────────
   Capacidad de pago
   ──────────────────────────────────────────────────────────────────────────── */

export interface RelacionadoSolicitud {
  id: string
  nombre: string
  tipoRelacionado: string
  ingresoMensual: number
  /** Define el denominador de Cuota/Ingresos. Si computa, sus deudas también entran. */
  computaIngreso: boolean
}

export interface CuentaBuro {
  id: string
  acreedor: string
  tipoProducto: string
  balanceActual: number
  cuotaMinima: number
  /** Marcada por el analista para cancelarse con el préstamo. */
  seConsolida: boolean
}

export interface CapacidadPago {
  solicitudId: string
  destinoNombre: string
  factorDestino: number

  relacionados: RelacionadoSolicitud[]
  cuentasBuro: CuentaBuro[]

  gastosDeclarados: number
  cargaInterna: number
  cuotaSolicitada: number
  permiteReintegro: boolean
}

/** Todo lo derivado del cálculo. Se recalcula en vivo al marcar casillas. */
export interface ResultadoCapacidad {
  ingresoGrupo: number
  cargaExterna: number
  cargaActual: number
  reintegro: number
  capacidadBase: number
  topeRatio: number
  topeResidual: number
  /** MIN(topeRatio, topeResidual) — los dos aplican, manda el menor. */
  cuotaMaxima: number
  /** Cuál de los dos topes mandó. */
  topeQueManda: 'ratio' | 'residual'
  porcentajeEndeudamiento: number
  beneficioConsolidacion: number
  cabeEnCapacidad: boolean
}

/* ────────────────────────────────────────────────────────────────────────────
   Recomendación
   ──────────────────────────────────────────────────────────────────────────── */

export interface CondicionesCredito {
  monto: number
  plazoMeses: number
  tasaAnual: number
  cuotaMensual: number
  porcentajeEndeudamiento: number
  aprobado: boolean
}

export interface Recomendacion {
  solicitudId: string
  numeroSolicitud: string
  motivo: string
  solicitado: CondicionesCredito
  recomendado: CondicionesCredito
  cuotaObjetivo: number
  plazoMaximoProducto: number
  /** Porcentaje del scoring, que NO es el problema cuando se dispara por capacidad. */
  porcentajeScoring: number
}
