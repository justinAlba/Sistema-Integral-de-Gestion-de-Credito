/**
 * Origen de datos del motor de scoring v2.
 *
 * Hoy sirve un caso simulado; cuando exista `EvaluacionesController` sólo se
 * reemplaza el cuerpo de estos métodos, sin tocar hooks ni páginas (convención
 * del proyecto).
 *
 * El caso simulado NO es arbitrario: reproduce el ejemplo resuelto del modelo
 * semilla, con los mismos números de la pantalla de referencia (cuota 11,895.00
 * sobre ingresos 292,985.00). Sirve de demo y de caso de aceptación a la vez —
 * si el motor deja de dar 82/92, algo se rompió.
 */

import { conLatencia } from './mockLatency'
import {
  EstadoEvaluacion,
  EstadoResolucion,
  OrigenDato,
  TipoResolucion,
  type CapacidadPago,
  type EvaluacionMotor,
  type PoliticaCredito,
  type Recomendacion,
} from '../types/motorScoring'

/** Política v1, congelada en la evaluación de ejemplo. */
const POLITICA_SEMILLA: PoliticaCredito = {
  numeroVersion: 1,
  umbralAprobacion: 60,
  minimoBaseEvaluable: 70,
  porcentajeMaxEndeudamiento: 33,
  porcentajeMaxComprometible: 40,
  factorDestinoMaximo: 1.05,
  vigenciaBuroDias: 30,
}

const SOLICITUD_ID = 'sol-2026-00412'
const EVALUACION_ID = 'eva-2026-00389'

/** Fecha de consulta de buró: reciente, para que la evaluación no salga vencida. */
function fechaConsultaBuroReciente(): string {
  const fecha = new Date()
  fecha.setDate(fecha.getDate() - 2)
  return fecha.toISOString()
}

const capacidadSemilla: CapacidadPago = {
  solicitudId: SOLICITUD_ID,
  destinoNombre: 'Consolidación de deudas',
  factorDestino: 1.0,
  gastosDeclarados: 180000,
  cargaInterna: 0,
  cuotaSolicitada: 11895,
  permiteReintegro: true,

  relacionados: [
    {
      id: 'rel-1',
      nombre: 'Juan Pérez Martínez',
      tipoRelacionado: 'Titular',
      ingresoMensual: 210000,
      computaIngreso: true,
    },
    {
      id: 'rel-2',
      nombre: 'María Pérez Santos',
      tipoRelacionado: 'Cónyuge',
      ingresoMensual: 82985,
      computaIngreso: true,
    },
    {
      id: 'rel-3',
      nombre: 'Luis Rodríguez Gómez',
      tipoRelacionado: 'Fiador',
      ingresoMensual: 95000,
      // Un fiador puede respaldar sin que su ingreso entre al cálculo.
      computaIngreso: false,
    },
  ],

  cuentasBuro: [
    {
      id: 'cta-1',
      acreedor: 'Banco Popular',
      tipoProducto: 'Tarjeta',
      balanceActual: 148000,
      cuotaMinima: 6200,
      seConsolida: true,
    },
    {
      id: 'cta-2',
      acreedor: 'Banco BHD',
      tipoProducto: 'Préstamo',
      balanceActual: 96500,
      cuotaMinima: 4800,
      seConsolida: true,
    },
    {
      id: 'cta-3',
      acreedor: 'Financiera Motores',
      tipoProducto: 'Préstamo',
      balanceActual: 52300,
      cuotaMinima: 3100,
      seConsolida: true,
    },
    {
      id: 'cta-4',
      acreedor: 'Claro',
      tipoProducto: 'Telecom',
      balanceActual: 2100,
      cuotaMinima: 850,
      seConsolida: false,
    },
  ],
}

const evaluacionSemilla: EvaluacionMotor = {
  id: EVALUACION_ID,
  numeroEvaluacion: 'EVA-2026-00389',
  solicitudId: SOLICITUD_ID,
  numeroSolicitud: 'SOL-2026-00412',
  clienteNombre: 'Juan Pérez Martínez',
  destinoNombre: 'Consolidación de deudas',
  productoNombre: 'Préstamo de consolidación',

  modeloVersion: 2,
  politica: POLITICA_SEMILLA,

  estado: EstadoEvaluacion.Completa,
  fechaApertura: new Date().toISOString(),
  fechaConsultaBuro: fechaConsultaBuroReciente(),
  analista: 'Justin Vargas',

  indicadores: [
    /* ── A. Capacidad de Pago ─────────────────────────────────────────── */
    {
      id: 'ind-a1',
      codigo: 'CUOTA_INGRESOS',
      nombre: 'Cuota / Ingresos',
      descripcion: 'Endeudamiento: cuota del préstamo sobre el ingreso del grupo',
      grupo: 'A',
      origen: OrigenDato.Calculo,
      tipoResolucion: TipoResolucion.Automatica,
      estadoResolucion: EstadoResolucion.Resuelta,
      valorCrudo: '4.06',
      unidadNatural: '%',
      etiquetaTramo: 'BUENA [0, 33)',
      puntajeObtenido: 20,
      puntajeMaximo: 20,
      motivoNoAplica: null,
      justificacionCalculo: '(11,895.00 / 292,985.00) = 4.06%',
      permiteSobrescritura: false,
      fueSobrescrito: false,
      opcionesManuales: null,
      opcionManualSeleccionada: null,
    },
    {
      id: 'ind-a2',
      codigo: 'EXCEDENTE_INGRESOS',
      nombre: 'Excedente ingresos vs gastos',
      descripcion: 'Proporción del ingreso que queda libre después de los gastos declarados',
      grupo: 'A',
      origen: OrigenDato.Expediente,
      tipoResolucion: TipoResolucion.Automatica,
      estadoResolucion: EstadoResolucion.Resuelta,
      valorCrudo: '38.56',
      unidadNatural: '%',
      etiquetaTramo: 'Holgado [30, ∞)',
      puntajeObtenido: 10,
      puntajeMaximo: 10,
      motivoNoAplica: null,
      justificacionCalculo: '(292,985.00 − 180,000.00) / 292,985.00 = 38.56%',
      permiteSobrescritura: false,
      fueSobrescrito: false,
      opcionesManuales: null,
      opcionManualSeleccionada: null,
    },
    {
      id: 'ind-a3',
      codigo: 'VALOR_INICIAL',
      nombre: 'Valor de inicial',
      descripcion: 'Inicial aportada por el socio sobre el monto solicitado',
      grupo: 'A',
      origen: OrigenDato.Solicitud,
      tipoResolucion: TipoResolucion.Automatica,
      estadoResolucion: EstadoResolucion.NoAplica,
      valorCrudo: null,
      unidadNatural: '%',
      etiquetaTramo: null,
      puntajeObtenido: 0,
      puntajeMaximo: 5,
      motivoNoAplica: 'El producto Consolidación no admite inicial.',
      justificacionCalculo: null,
      permiteSobrescritura: false,
      fueSobrescrito: false,
      opcionesManuales: null,
      opcionManualSeleccionada: null,
    },

    /* ── B. Facilidad de Pago ──────────────────────────────────────────── */
    {
      id: 'ind-b1',
      codigo: 'SCORE_CREDITO',
      nombre: 'Score de Crédito',
      descripcion: 'Score actual de la persona evaluada en DataCrédito',
      grupo: 'B',
      origen: OrigenDato.Buro,
      tipoResolucion: TipoResolucion.Automatica,
      estadoResolucion: EstadoResolucion.Resuelta,
      valorCrudo: '780',
      unidadNatural: 'puntos (escala 150–950)',
      etiquetaTramo: 'Riesgo bajo [700, 800)',
      puntajeObtenido: 9,
      puntajeMaximo: 12,
      motivoNoAplica: null,
      justificacionCalculo: null,
      permiteSobrescritura: true,
      fueSobrescrito: false,
      opcionesManuales: null,
      opcionManualSeleccionada: null,
    },
    {
      id: 'ind-b2',
      codigo: 'PEOR_CASTIGO_LEGAL',
      nombre: 'Peor castigo legal',
      descripcion: 'Peor posición del vector de comportamiento en cualquier cuenta reportada',
      grupo: 'B',
      origen: OrigenDato.Buro,
      tipoResolucion: TipoResolucion.Automatica,
      estadoResolucion: EstadoResolucion.Resuelta,
      valorCrudo: '2',
      unidadNatural: 'código (60 días)',
      etiquetaTramo: 'Mora 60 días',
      puntajeObtenido: 4,
      puntajeMaximo: 8,
      motivoNoAplica: null,
      justificacionCalculo: 'Peor posición en 4 cuentas · ninguna en estatus Castigada o Legal',
      permiteSobrescritura: true,
      fueSobrescrito: false,
      opcionesManuales: null,
      opcionManualSeleccionada: null,
    },
    {
      id: 'ind-b3',
      codigo: 'CUOTAS_ATRASADAS_ACTUAL',
      nombre: 'Cuotas atrasadas actualmente',
      descripcion: 'Cuotas en mora vigentes en préstamos internos',
      grupo: 'B',
      origen: OrigenDato.Core,
      tipoResolucion: TipoResolucion.Automatica,
      estadoResolucion: EstadoResolucion.Resuelta,
      valorCrudo: '0',
      unidadNatural: 'cuotas',
      etiquetaTramo: 'Al día',
      puntajeObtenido: 8,
      puntajeMaximo: 8,
      motivoNoAplica: null,
      justificacionCalculo: null,
      permiteSobrescritura: false,
      fueSobrescrito: false,
      opcionesManuales: null,
      opcionManualSeleccionada: null,
    },
    {
      id: 'ind-b4',
      codigo: 'ATRASOS_EXTERNO_6M',
      nombre: 'Atrasos en historial externo (6 m)',
      descripcion: 'Posiciones del vector del buró mayores que cero en los últimos 6 meses',
      grupo: 'B',
      origen: OrigenDato.Buro,
      tipoResolucion: TipoResolucion.Automatica,
      estadoResolucion: EstadoResolucion.Resuelta,
      valorCrudo: '1',
      unidadNatural: 'atrasos',
      etiquetaTramo: 'Un atraso [1, 2)',
      puntajeObtenido: 3,
      puntajeMaximo: 4,
      motivoNoAplica: null,
      justificacionCalculo: null,
      permiteSobrescritura: true,
      fueSobrescrito: false,
      opcionesManuales: null,
      opcionManualSeleccionada: null,
    },
    {
      id: 'ind-b5',
      codigo: 'ATRASOS_INTERNO_6M',
      nombre: 'Atrasos en historial interno (6 m)',
      descripcion: 'Cuotas atrasadas en préstamos con la institución en los últimos 6 meses',
      grupo: 'B',
      origen: OrigenDato.Core,
      tipoResolucion: TipoResolucion.Automatica,
      estadoResolucion: EstadoResolucion.Resuelta,
      valorCrudo: '0',
      unidadNatural: 'atrasos',
      etiquetaTramo: 'Sin atrasos [0, 1)',
      puntajeObtenido: 3,
      puntajeMaximo: 3,
      motivoNoAplica: null,
      justificacionCalculo: null,
      permiteSobrescritura: false,
      fueSobrescrito: false,
      opcionesManuales: null,
      opcionManualSeleccionada: null,
    },

    /* ── C. Rentabilidad de Ingresos ────────────────────────────────── */
    {
      id: 'ind-c1',
      codigo: 'SITUACION_LABORAL',
      nombre: 'Situación laboral',
      descripcion: 'Estabilidad del empleo declarado en el expediente',
      grupo: 'C',
      origen: OrigenDato.Expediente,
      tipoResolucion: TipoResolucion.Automatica,
      estadoResolucion: EstadoResolucion.Resuelta,
      valorCrudo: 'Empleado, 4 años en la misma empresa',
      unidadNatural: null,
      etiquetaTramo: 'ESTABLE: 2 o más años en la misma empresa',
      puntajeObtenido: 10,
      puntajeMaximo: 10,
      motivoNoAplica: null,
      justificacionCalculo: null,
      permiteSobrescritura: true,
      fueSobrescrito: false,
      opcionesManuales: null,
      opcionManualSeleccionada: null,
    },
    {
      id: 'ind-c2',
      codigo: 'MESES_EXPERIENCIA',
      nombre: 'Meses de experiencia crediticia',
      descripcion: 'Antigüedad del préstamo o tarjeta más antiguo reportado',
      grupo: 'C',
      origen: OrigenDato.Buro,
      tipoResolucion: TipoResolucion.Automatica,
      estadoResolucion: EstadoResolucion.Resuelta,
      valorCrudo: '60',
      unidadNatural: 'meses',
      etiquetaTramo: 'Más de 4 años [48, ∞)',
      puntajeObtenido: 5,
      puntajeMaximo: 5,
      motivoNoAplica: null,
      justificacionCalculo: 'Cuenta más antigua: Banco Popular, apertura 12/04/2019',
      permiteSobrescritura: false,
      fueSobrescrito: false,
      opcionesManuales: null,
      opcionManualSeleccionada: null,
    },
    {
      id: 'ind-c3',
      codigo: 'AHORROS_EN_CUOTAS',
      nombre: 'Ahorros',
      descripcion: 'Ahorros acumulados expresados en cuotas del préstamo solicitado',
      grupo: 'C',
      origen: OrigenDato.Expediente,
      tipoResolucion: TipoResolucion.Automatica,
      estadoResolucion: EstadoResolucion.Resuelta,
      valorCrudo: '2',
      unidadNatural: 'cuotas',
      etiquetaTramo: 'Dos a tres cuotas [2, 4)',
      puntajeObtenido: 3,
      puntajeMaximo: 5,
      motivoNoAplica: null,
      justificacionCalculo: '35,000.00 / 11,895.00 = 2.94 cuotas',
      permiteSobrescritura: false,
      fueSobrescrito: false,
      opcionesManuales: null,
      opcionManualSeleccionada: null,
    },

    /* ── D. Otros Criterios ───────────────────────────────────────────── */
    {
      id: 'ind-d1',
      codigo: 'SCORING_GARANTIA',
      nombre: 'Scoring de garantía',
      descripcion: 'Grupo de garantía asignado a la solicitud',
      grupo: 'D',
      origen: OrigenDato.Garantia,
      tipoResolucion: TipoResolucion.Automatica,
      estadoResolucion: EstadoResolucion.NoAplica,
      valorCrudo: null,
      unidadNatural: null,
      etiquetaTramo: null,
      puntajeObtenido: 0,
      puntajeMaximo: 3,
      motivoNoAplica: 'El producto Consolidación no exige garantía.',
      justificacionCalculo: null,
      permiteSobrescritura: false,
      fueSobrescrito: false,
      opcionesManuales: null,
      opcionManualSeleccionada: null,
    },
    {
      id: 'ind-d2',
      codigo: 'FINALIDAD',
      nombre: 'Finalidad del préstamo',
      descripcion: 'Destino declarado, del catálogo cerrado',
      grupo: 'D',
      origen: OrigenDato.Solicitud,
      tipoResolucion: TipoResolucion.Automatica,
      estadoResolucion: EstadoResolucion.Resuelta,
      valorCrudo: 'Consolidación de deudas',
      unidadNatural: null,
      etiquetaTramo: 'Consolidación · factor 1.00',
      puntajeObtenido: 4,
      puntajeMaximo: 4,
      motivoNoAplica: null,
      justificacionCalculo: null,
      permiteSobrescritura: false,
      fueSobrescrito: false,
      opcionesManuales: null,
      opcionManualSeleccionada: null,
    },
    {
      id: 'ind-d3',
      codigo: 'CRITERIO_ANALISTA',
      nombre: 'Criterio del analista',
      descripcion: 'Juicio sobre lo que el dato no captura. Única variable manual del modelo',
      grupo: 'D',
      origen: OrigenDato.Expediente,
      tipoResolucion: TipoResolucion.Manual,
      estadoResolucion: EstadoResolucion.Resuelta,
      valorCrudo: null,
      unidadNatural: null,
      etiquetaTramo: 'FAVORABLE',
      puntajeObtenido: 3,
      puntajeMaximo: 3,
      motivoNoAplica: null,
      justificacionCalculo: null,
      permiteSobrescritura: false,
      fueSobrescrito: false,
      opcionesManuales: [
        {
          codigo: 'FAVORABLE',
          etiqueta: 'FAVORABLE: referencias verificadas, sin observaciones',
          puntaje: 3,
        },
        { codigo: 'NEUTRO', etiqueta: 'NEUTRO: sin elementos a favor ni en contra', puntaje: 2 },
        {
          codigo: 'CON_RESERVAS',
          etiqueta: 'CON RESERVAS: hay una observación que dejar constando',
          puntaje: 0,
        },
      ],
      opcionManualSeleccionada: 'FAVORABLE',
    },
  ],
}

/**
 * Recomendación de ejemplo. Se dispara cuando la cuota solicitada excede la
 * capacidad, NO cuando el puntaje es bajo — la distinción es el concepto
 * central del motor.
 */
const recomendacionSemilla: Recomendacion = {
  solicitudId: SOLICITUD_ID,
  numeroSolicitud: 'SOL-2026-00412',
  motivo: 'La cuota solicitada excede la cuota máxima soportable',
  // MIN(topeRatio 96,685.05 ; topeResidual 44,854.00) — manda el residual.
  cuotaObjetivo: 44854,
  plazoMaximoProducto: 60,
  porcentajeScoring: 89.13,
  solicitado: {
    monto: 1500000,
    plazoMeses: 36,
    tasaAnual: 18.5,
    cuotaMensual: 54605.57,
    // Sólo 18.64% del ingreso bruto: el ratio del 33% se ve holgado y aun así
    // NO cabe, porque el tope que manda es el residual. Es el caso que
    // justifica el MIN de los dos topes.
    porcentajeEndeudamiento: 18.64,
    aprobado: false,
  },
  recomendado: {
    // No hace falta bajar el monto: basta alargar el plazo.
    monto: 1500000,
    plazoMeses: 48,
    tasaAnual: 18.5,
    cuotaMensual: 44455.37,
    porcentajeEndeudamiento: 15.17,
    aprobado: true,
  },
}

export const motorScoringService = {
  obtenerEvaluacion(_solicitudId: string): Promise<EvaluacionMotor> {
    return conLatencia(structuredClone(evaluacionSemilla))
  },

  obtenerCapacidad(_solicitudId: string): Promise<CapacidadPago> {
    return conLatencia(structuredClone(capacidadSemilla))
  },

  obtenerPolitica(): Promise<PoliticaCredito> {
    return conLatencia(POLITICA_SEMILLA, 120)
  },

  obtenerRecomendacion(_solicitudId: string): Promise<Recomendacion> {
    return conLatencia(structuredClone(recomendacionSemilla))
  },
}

/** Id de la solicitud de demostración, para enlazar desde el menú. */
export const SOLICITUD_DEMO_ID = SOLICITUD_ID

/**
 * Id de la evaluación de demostración. Es el punto de entrada real al proceso
 * estratégico: se accede desde la bandeja de Evaluaciones, no desde
 * Solicitudes — cuando exista `EvaluacionesController`, cada evaluación de la
 * bandeja resuelve aquí su solicitud, buró, capacidad y recomendación bajo
 * un mismo id, sin que el analista tenga que saber de antemano a qué
 * solicitud pertenece.
 */
export const EVALUACION_DEMO_ID = EVALUACION_ID
