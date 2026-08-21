import { apiClient } from './apiClient'

// Forma exacta de SIGEC.API.Contracts.Catalogos.DestinoCreditoDto.
export interface DestinoCreditoApi {
  id: number
  codigo: string
  nombre: string
  activo: boolean
  bienSeAprecia: boolean
  bienSeConsume: boolean
  sirveComoGarantia: boolean
  generaGastosRecurrentes: boolean
  esProductivo: boolean
  esDiscrecional: boolean
  riesgoDeterioro: boolean
  permiteReintegro: boolean
  factorCapacidad: number
  requiereGarantia: boolean
  requiereSeguro: boolean
  requiereEvidenciaUso: boolean
  puntajeScoring: number
}

export interface DestinoCreditoPayload {
  codigo: string
  nombre: string
  bienSeAprecia: boolean
  bienSeConsume: boolean
  sirveComoGarantia: boolean
  generaGastosRecurrentes: boolean
  esProductivo: boolean
  esDiscrecional: boolean
  riesgoDeterioro: boolean
  permiteReintegro: boolean
  requiereGarantia: boolean
  requiereSeguro: boolean
  requiereEvidenciaUso: boolean
  puntajeScoring: number
}

/**
 * Mantenimiento de Destino de crédito / finalidad del préstamo (`/api/v1/destinos-credito`) — a
 * diferencia de `catalogosService.destinosCredito()` (sólo lectura, para el selector de la
 * solicitud), este administra el catálogo completo: alta, edición y activar/inactivar.
 * `puntajeScoring` es el puntaje del indicador FINALIDAD que el motor usa directo — puntúa desde
 * la próxima evaluación en cuanto se guarda, sin editar el modelo de scoring aparte.
 * `factorCapacidad` no se manda: el backend lo deriva de los 6 atributos booleanos.
 */
export const destinosCreditoService = {
  async listar(): Promise<DestinoCreditoApi[]> {
    const { data } = await apiClient.get<DestinoCreditoApi[]>('/v1/destinos-credito')
    return data
  },

  async obtener(id: number): Promise<DestinoCreditoApi> {
    const { data } = await apiClient.get<DestinoCreditoApi>(`/v1/destinos-credito/${id}`)
    return data
  },

  async crear(payload: DestinoCreditoPayload): Promise<DestinoCreditoApi> {
    const { data } = await apiClient.post<DestinoCreditoApi>('/v1/destinos-credito', payload)
    return data
  },

  async actualizar(id: number, payload: DestinoCreditoPayload): Promise<DestinoCreditoApi> {
    const { data } = await apiClient.put<DestinoCreditoApi>(`/v1/destinos-credito/${id}`, payload)
    return data
  },

  async cambiarEstado(id: number, activo: boolean): Promise<DestinoCreditoApi> {
    const { data } = await apiClient.patch<DestinoCreditoApi>(`/v1/destinos-credito/${id}/estado`, { activo })
    return data
  },
}
