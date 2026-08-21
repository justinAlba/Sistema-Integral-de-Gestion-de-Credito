import { apiClient } from './apiClient'

// Forma exacta de SIGEC.API.Contracts.RazonesRechazo.RazonRechazoDto (camelCase de ASP.NET Core).
export interface RazonRechazoApi {
  id: number
  nombre: string
  activo: boolean
}

/**
 * Catálogo configurable de razones de rechazo (`/api/v1/razones-rechazo`). A diferencia de
 * `catalogosService`, admite alta y baja desde la UI — no se cachea en memoria de sesión.
 */
export const razonesRechazoService = {
  async listar(): Promise<RazonRechazoApi[]> {
    const { data } = await apiClient.get<RazonRechazoApi[]>('/v1/razones-rechazo')
    return data
  },

  async crear(nombre: string): Promise<RazonRechazoApi> {
    const { data } = await apiClient.post<RazonRechazoApi>('/v1/razones-rechazo', { nombre })
    return data
  },

  async eliminar(id: number): Promise<void> {
    await apiClient.delete(`/v1/razones-rechazo/${id}`)
  },

  async cambiarEstado(id: number, activo: boolean): Promise<RazonRechazoApi> {
    const { data } = await apiClient.patch<RazonRechazoApi>(`/v1/razones-rechazo/${id}/estado`, { activo })
    return data
  },
}
