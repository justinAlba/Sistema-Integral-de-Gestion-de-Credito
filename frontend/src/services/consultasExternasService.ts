import { apiClient } from './apiClient'
import type { ConsultaExternaBuroApi, ValidacionCedulaApi } from './consultasExternasApiTypes'

/**
 * Servicio de Consultas Externas — conectado a `SIGEC.API` real desde el día uno (no hay
 * mock previo que migrar: el módulo se creó directo contra `ConsultasExternasController`).
 * Buró (simulado) y JCE (stub) por cédula, sin necesidad de una solicitud — ver
 * docs/PLAN-Motor-Capacidad-Pago.md §§ 4 y 7.
 */
export const consultasExternasService = {
  async consultarBuro(numeroCedula: string): Promise<ConsultaExternaBuroApi> {
    const { data } = await apiClient.post<ConsultaExternaBuroApi>('/v1/consultas-externas/buro', {
      numeroCedula,
    })
    return data
  },

  async historialBuro(numeroCedula: string): Promise<ConsultaExternaBuroApi[]> {
    const { data } = await apiClient.get<ConsultaExternaBuroApi[]>(
      `/v1/consultas-externas/buro/${numeroCedula}/historial`,
    )
    return data
  },

  async consultarJce(numeroCedula: string): Promise<ValidacionCedulaApi> {
    const { data } = await apiClient.post<ValidacionCedulaApi>('/v1/consultas-externas/jce', {
      numeroCedula,
      clienteId: null,
    })
    return data
  },
}
