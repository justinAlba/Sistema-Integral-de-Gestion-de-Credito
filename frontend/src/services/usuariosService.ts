import { apiClient } from './apiClient'

// Forma exacta de SIGEC.API.Contracts.Usuarios.* (camelCase de ASP.NET Core).
export interface RolResumenApi {
  id: number
  codigo: string
  nombre: string
}

export interface UsuarioApi {
  id: string
  nombreUsuario: string
  nombres: string
  apellidos: string
  email: string
  codigoEmpleado: string
  activo: boolean
  fechaUltimoAcceso: string | null
  fechaCreacion: string
  roles: RolResumenApi[]
}

export interface CrearUsuarioPayload {
  nombreUsuario: string
  contrasena: string
  nombres: string
  apellidos: string
  email: string
  codigoEmpleado: string
  rolesIds: number[]
}

export interface ActualizarUsuarioPayload {
  nombres: string
  apellidos: string
  email: string
  codigoEmpleado: string
}

/**
 * Fase 14 — Usuarios y roles. Empleados que operan el sistema (`/api/v1/usuarios`). El alta y
 * la edición exigen el permiso de negocio 'Usuarios.Administrar' (verificado en el backend).
 */
export const usuariosService = {
  async listar(): Promise<UsuarioApi[]> {
    const { data } = await apiClient.get<UsuarioApi[]>('/v1/usuarios')
    return data
  },

  async crear(payload: CrearUsuarioPayload): Promise<UsuarioApi> {
    const { data } = await apiClient.post<UsuarioApi>('/v1/usuarios', payload)
    return data
  },

  async actualizar(id: string, payload: ActualizarUsuarioPayload): Promise<UsuarioApi> {
    const { data } = await apiClient.put<UsuarioApi>(`/v1/usuarios/${id}`, payload)
    return data
  },

  async cambiarEstado(id: string, activo: boolean): Promise<UsuarioApi> {
    const { data } = await apiClient.patch<UsuarioApi>(`/v1/usuarios/${id}/estado`, { activo })
    return data
  },

  async resetearContrasena(id: string, contrasenaNueva: string): Promise<void> {
    await apiClient.post(`/v1/usuarios/${id}/resetear-contrasena`, { contrasenaNueva })
  },

  async asignarRoles(id: string, rolesIds: number[]): Promise<UsuarioApi> {
    const { data } = await apiClient.put<UsuarioApi>(`/v1/usuarios/${id}/roles`, { rolesIds })
    return data
  },
}
