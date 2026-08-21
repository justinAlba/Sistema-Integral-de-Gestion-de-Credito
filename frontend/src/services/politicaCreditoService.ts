import { apiClient } from './apiClient'

/**
 * Política de crédito — los topes contra los que se juzgan capacidad de pago y evaluación
 * (Fase 13). "Editar" crea una versión nueva y archiva la vigente; nunca se muta una versión
 * ya usada por evaluaciones existentes, así ninguna evaluación pasada cambia retroactivamente.
 */
export interface PoliticaCredito {
  id: string
  numeroVersion: number
  esVigente: boolean
  umbralAprobacion: number
  minimoBaseEvaluable: number
  porcentajeMaxEndeudamiento: number
  porcentajeMaxComprometible: number
  factorDestinoMaximo: number
  factorDestinoMinimo: number
  factorCapacidadBase: number
  ajusteFactorAprecioGarantia: number
  ajusteFactorProductivo: number
  ajusteFactorGastosRecurrentes: number
  ajusteFactorConsume: number
  ajusteFactorDiscrecional: number
  vigenciaBuroDias: number
  fechaVigenciaDesde: string
  fechaVigenciaHasta: string | null
}

export interface NuevaVersionPoliticaCredito {
  umbralAprobacion: number
  minimoBaseEvaluable: number
  porcentajeMaxEndeudamiento: number
  porcentajeMaxComprometible: number
  factorDestinoMaximo: number
  factorDestinoMinimo: number
  factorCapacidadBase: number
  ajusteFactorAprecioGarantia: number
  ajusteFactorProductivo: number
  ajusteFactorGastosRecurrentes: number
  ajusteFactorConsume: number
  ajusteFactorDiscrecional: number
  vigenciaBuroDias: number
  motivo: string
}

export const politicaCreditoService = {
  async obtenerVigente(): Promise<PoliticaCredito> {
    const { data } = await apiClient.get<PoliticaCredito>('/v1/politica-credito/vigente')
    return data
  },

  async obtenerHistorial(): Promise<PoliticaCredito[]> {
    const { data } = await apiClient.get<PoliticaCredito[]>('/v1/politica-credito')
    return data
  },

  async crearVersion(datos: NuevaVersionPoliticaCredito): Promise<PoliticaCredito> {
    const { data } = await apiClient.post<PoliticaCredito>('/v1/politica-credito', datos)
    return data
  },
}
