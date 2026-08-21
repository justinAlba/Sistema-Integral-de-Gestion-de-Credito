import { apiClient } from './apiClient'
import type { GarantiaInput } from './solicitudesService'
import type { GarantiaInmuebleApi, GarantiaVehiculoApi } from './solicitudesApiTypes'

// ────────────────────────────────────────────────────────────────────────────
// Etapa 3 — Consentimiento y consulta de buró (Fase 4)
// ────────────────────────────────────────────────────────────────────────────

export interface ComportamientoMes {
  anioMes: number
  codigo: number | null
}

export interface ConsultaBuroCuenta {
  id: string
  acreedorId: number
  acreedorNombre: string | null
  tipoProducto: number
  numeroCuenta: string | null
  monedaId: number
  limiteCredito: number | null
  balanceActual: number
  balanceEnMora: number
  cuotaMinima: number
  fechaApertura: string | null
  fechaCierre: string | null
  estatus: number
  montoMaximoAprobado: number | null
  estaSaldada: boolean
  comportamientos: ComportamientoMes[]
}

export interface ConsultaBuro {
  id: string
  clienteId: string
  solicitudId: string
  proveedor: string
  score: number
  fechaConsulta: string
  cantidadCuentas: number
  reutilizada: boolean
  cuentas: ConsultaBuroCuenta[]
}

export const tipoProductoBuroLabels: Record<number, string> = {
  1: 'Tarjeta de crédito',
  2: 'Préstamo',
  3: 'Telecomunicaciones',
  4: 'Suplidor',
  5: 'Línea de crédito',
}

export const estatusCuentaBuroLabels: Record<number, string> = {
  1: 'Al día',
  2: 'Mora 30 días',
  3: 'Mora 60 días',
  4: 'Mora 90+ días',
  5: 'Castigada',
  6: 'Legal',
}

export const monedaSimbolo: Record<number, string> = { 1: 'RD$', 2: 'US$' }

export const buroService = {
  async otorgarConsentimiento(clienteId: string, solicitudId: string): Promise<void> {
    await apiClient.post('/v1/consentimientos-buro', { clienteId, solicitudId, medio: 1 })
  },

  async consultar(solicitudId: string): Promise<ConsultaBuro> {
    const { data } = await apiClient.post<ConsultaBuro>(`/v1/solicitudes/${solicitudId}/buro/consultar`)
    return data
  },

  async obtenerUltima(solicitudId: string): Promise<ConsultaBuro | null> {
    try {
      const { data } = await apiClient.get<ConsultaBuro>(`/v1/solicitudes/${solicitudId}/buro`)
      return data
    } catch {
      return null
    }
  },
}

// ────────────────────────────────────────────────────────────────────────────
// Etapa 4 — Capacidad de pago (Fase 5)
// ────────────────────────────────────────────────────────────────────────────

export interface RelacionadoIngreso {
  relacionadoId: string
  clienteId: string
  nombreCompleto: string
  tipoRelacionadoId: number
  computaIngreso: boolean
  ingresoMensual: number
}

export interface CuentaConsolidada {
  cuentaBuroId: string
  acreedorNombre: string
  cuotaCancelada: number
  balanceCancelado: number
}

/** Cuenta del buró que el analista excluyó de CargaExterna por estar ya reflejada en GastosDeclarados. */
export interface CuentaExcluida {
  cuentaBuroId: string
  acreedorNombre: string
  cuotaExcluida: number
  motivo: string
}

export interface CuentaExcluidaSeleccion {
  cuentaBuroId: string
  motivo: string
}

export interface CapacidadPago {
  id: string
  solicitudId: string
  destinoNombre: string
  ingresoGrupo: number
  gastosDeclarados: number
  cargaInterna: number
  cargaExterna: number
  cargaActual: number
  reintegro: number
  capacidadBase: number
  factorDestinoAplicado: number
  topeRatio: number
  topeResidual: number
  cuotaMaxima: number
  topeQueManda: 'Ratio' | 'Residual'
  cuotaSolicitada: number
  porcentajeEndeudamiento: number
  beneficioConsolidacion: number
  cabeEnCapacidad: boolean
  fechaCalculo: string
  deudasConsolidadas: CuentaConsolidada[]
  cuentasExcluidas: CuentaExcluida[]
  relacionadosIngreso: RelacionadoIngreso[]
}

export const capacidadService = {
  async calcular(
    solicitudId: string,
    cuentasAConsolidar: string[] = [],
    cuentasExcluidas: CuentaExcluidaSeleccion[] = [],
  ): Promise<CapacidadPago> {
    const { data } = await apiClient.post<CapacidadPago>(
      `/v1/solicitudes/${solicitudId}/capacidad/calcular`,
      { cuentasAConsolidar, cuentasExcluidas },
    )
    return data
  },

  async obtenerUltima(solicitudId: string): Promise<CapacidadPago | null> {
    try {
      const { data } = await apiClient.get<CapacidadPago>(`/v1/solicitudes/${solicitudId}/capacidad`)
      return data
    } catch {
      return null
    }
  },
}

// ────────────────────────────────────────────────────────────────────────────
// Etapa 5 — Evaluación / motor de scoring (Fase 6-7)
// ────────────────────────────────────────────────────────────────────────────

export interface DetalleEvaluacion {
  id: string
  variableScoringId: string
  codigo: string
  nombre: string
  grupo: 'A' | 'B' | 'C' | 'D'
  estado: 'Resuelta' | 'Ausente' | 'NoAplica' | 'SinEspecificar'
  tramo: string | null
  puntaje: number
  puntajeMaximo: number
  motivoNoAplica: string | null
  valorFormateado: string | null
  justificacionCalculo: string | null
  origenDatoCodigo: string
  origenDatoNombre: string
  permiteSobrescritura: boolean
  fueSobrescrito: boolean
  esManual: boolean
}

export interface Evaluacion {
  id: string
  numeroEvaluacion: string
  solicitudId: string
  modeloScoringVersion: number
  politicaCreditoVersion: number
  estado: string
  puntajeObtenido: number
  maximoAplicable: number
  porcentaje: number
  variablesResueltas: number
  variablesAplicables: number
  aprobado: boolean
  permiteAprobacionAutomatica: boolean
  bandaRiesgo: string | null
  decisionBanda: string | null
  fechaApertura: string
  fechaCierre: string | null
  detalles: DetalleEvaluacion[]
}

export const evaluacionApiService = {
  async evaluar(solicitudId: string, criterioAnalistaCodigo: string, justificacionCriterio?: string): Promise<Evaluacion> {
    const { data } = await apiClient.post<Evaluacion>(`/v1/solicitudes/${solicitudId}/evaluacion`, {
      criterioAnalistaCodigo,
      justificacionCriterio: justificacionCriterio || null,
    })
    return data
  },

  async obtenerUltima(solicitudId: string): Promise<Evaluacion | null> {
    try {
      const { data } = await apiClient.get<Evaluacion>(`/v1/solicitudes/${solicitudId}/evaluacion`)
      return data
    } catch {
      return null
    }
  },

  async sobrescribir(
    solicitudId: string,
    evaluacionId: string,
    detalleId: string,
    tramoAsignadoId: string,
    justificacion: string,
  ): Promise<Evaluacion> {
    const { data } = await apiClient.post<Evaluacion>(
      `/v1/solicitudes/${solicitudId}/evaluacion/${evaluacionId}/detalles/${detalleId}/sobrescribir`,
      { tramoAsignadoId, justificacion },
    )
    return data
  },
}

// El modelo de scoring vigente (para ofrecer las opciones de tramo al sobrescribir) vive en
// modeloScoringApiService — no duplicar el tipo acá, ya divergía en nombres de campo del DTO real
// (gruposIndicador/variablesScoring vs. grupos/variables) y rompía en runtime contra el backend.

// ────────────────────────────────────────────────────────────────────────────
// Etapa 6 — Recomendación (Fase 8)
// ────────────────────────────────────────────────────────────────────────────

export interface CondicionPropuesta {
  id: string
  tipo: string
  monto: number
  plazoMeses: number
  tasaAnual: number
  cuotaCalculada: number | null
}

export interface Propuesta {
  id: string
  solicitudId: string
  evaluacionId: string
  solicitada: CondicionPropuesta
  recomendada: CondicionPropuesta | null
  aprobada: CondicionPropuesta | null
  motivoRecomendacion: string | null
  respuestaAnalista: 'Pendiente' | 'Acepto' | 'MantuvoLoSolicitado' | 'AjustoAMano'
  fechaPropuesta: string
}

export const propuestaService = {
  async generar(solicitudId: string): Promise<Propuesta> {
    const { data } = await apiClient.post<Propuesta>(`/v1/solicitudes/${solicitudId}/propuesta`)
    return data
  },

  async responder(
    solicitudId: string,
    propuestaId: string,
    respuesta: 'Acepto' | 'MantuvoLoSolicitado' | 'AjustoAMano',
    ajuste?: { monto: number; plazoMeses: number; tasaAnual: number },
  ): Promise<Propuesta> {
    const { data } = await apiClient.post<Propuesta>(
      `/v1/solicitudes/${solicitudId}/propuesta/${propuestaId}/responder`,
      { respuesta, ajuste: ajuste ?? null },
    )
    return data
  },
}

// ────────────────────────────────────────────────────────────────────────────
// Etapa 8 — Garantía y desembolso (Fase 9)
// ────────────────────────────────────────────────────────────────────────────

export interface ValidacionGarantia {
  id: string
  garantiaId: string
  existe: boolean
  tasacionVigente: boolean
  cubreMonto: boolean
  documentacionCompleta: boolean
  aprobada: boolean
  observaciones: string | null
  fechaValidacion: string
}

export interface GarantiaCreada {
  id: string
  solicitudId: string
  tipoGarantiaId: number
  tipoGarantiaNombre: string
  grupoGarantiaId: number
  grupoGarantiaNombre: string
  descripcion: string
  valorTasado: number
  fechaTasacion: string | null
  fechaVencimientoTasacion: string | null
  estado: string
  idAlterno: string | null
  direccionPropiedad: string | null
  numeroRegistro: string | null
  esNueva: boolean
  fechaRecibida: string | null
  anioConstruccion: number | null
  propietario: string | null
  garanteId: string | null
  garanteNombre: string | null
  carpetaImagenes: string | null
  notas: string | null
  asegurada: boolean
  aseguradora: string | null
  numeroPoliza: string | null
  fechaPoliza: string | null
  vencePoliza: string | null
  datosVehiculo: GarantiaVehiculoApi | null
  datosInmueble: GarantiaInmuebleApi | null
}

export const garantiaProcesoService = {
  async crear(solicitudId: string, datos: GarantiaInput): Promise<GarantiaCreada> {
    const { data } = await apiClient.post<GarantiaCreada>(`/v1/solicitudes/${solicitudId}/garantias`, datos)
    return data
  },

  async validar(
    solicitudId: string,
    garantiaId: string,
    documentacionCompleta: boolean,
    observaciones?: string,
  ): Promise<ValidacionGarantia> {
    const { data } = await apiClient.post<ValidacionGarantia>(
      `/v1/solicitudes/${solicitudId}/garantias/${garantiaId}/validar`,
      { documentacionCompleta, observaciones: observaciones || null },
    )
    return data
  },
}

export interface PrestamoDesembolsado {
  id: string
  numeroPrestamo: string
  solicitudId: string
  montoDesembolsado: number
  montoNetoDesembolsado: number
  fechaDesembolso: string
  metodoDesembolso: string
  cuentaDestino: string | null
  referencia: string | null
  saldoCapital: number
  estado: string
  cantidadCuotas: number
}

export const desembolsoProcesoService = {
  /**
   * Cuenta destino y referencia sólo aplican con Transferencia — con Efectivo no hay cuenta ni
   * transacción que registrar; el backend las exige/las descarta según el método
   * (`DesembolsarSolicitudHandler`), esto sólo evita mandar basura cuando no corresponde.
   */
  async desembolsar(
    solicitudId: string,
    metodoDesembolso: number,
    cuentaDestino?: string,
    referencia?: string,
  ): Promise<PrestamoDesembolsado> {
    const { data } = await apiClient.post<PrestamoDesembolsado>(`/v1/solicitudes/${solicitudId}/desembolso`, {
      metodoDesembolso,
      cuentaDestino: cuentaDestino || null,
      referencia: referencia || null,
      comisionADescontar: 0,
    })
    return data
  },
}
