import { apiClient } from './apiClient'

// Forma exacta de SIGEC.API.Contracts.Roles.* (camelCase de ASP.NET Core).
export interface PermisoApi {
  id: number
  codigo: string
  nombre: string
  modulo: string
  descripcion: string | null
  activo: boolean
}

export interface RolApi {
  id: number
  codigo: string
  nombre: string
  descripcion: string | null
  activo: boolean
  permisos: PermisoApi[]
}

/**
 * Fase 14 — Usuarios y roles, ampliada en docs/PLAN-Productos-Cargos-Roles.md §3: Permisos sigue
 * siendo un catálogo fijo (sembrado por migración, sólo el código sabe verificarlos), pero Roles
 * ya admite alta y activar/inactivar desde la UI — es sólo una etiqueta + set de permisos.
 */
export const rolesService = {
  async listar(): Promise<RolApi[]> {
    const { data } = await apiClient.get<RolApi[]>('/v1/roles')
    return data
  },

  async listarPermisos(): Promise<PermisoApi[]> {
    const { data } = await apiClient.get<PermisoApi[]>('/v1/permisos')
    return data
  },

  async actualizarPermisos(rolId: number, permisosIds: number[]): Promise<RolApi> {
    const { data } = await apiClient.put<RolApi>(`/v1/roles/${rolId}/permisos`, { permisosIds })
    return data
  },

  async crear(payload: { codigo: string; nombre: string; descripcion?: string; permisosIds: number[] }): Promise<RolApi> {
    const { data } = await apiClient.post<RolApi>('/v1/roles', payload)
    return data
  },

  async cambiarEstado(rolId: number, activo: boolean): Promise<RolApi> {
    const { data } = await apiClient.patch<RolApi>(`/v1/roles/${rolId}/estado`, { activo })
    return data
  },
}
