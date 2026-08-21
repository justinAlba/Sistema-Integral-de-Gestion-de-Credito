import { apiClient } from './apiClient'
import type { SesionAuth } from '../types/auth'

interface LoginResponseApi {
  token: string
  expiraEn: string
  usuario: {
    id: string
    nombreUsuario: string
    nombres: string
    apellidos: string
    email: string
    roles: string[]
  }
}

/**
 * Autenticación real contra `SIGEC.API` (`AuthController`). El prototipo nunca tuvo login —
 * todo era mock en `localStorage` sin sesión — así que este servicio no tiene mock que
 * reemplazar; nace ya conectado (Fase 12).
 */
export const authService = {
  async login(nombreUsuario: string, contrasena: string): Promise<SesionAuth> {
    const { data } = await apiClient.post<LoginResponseApi>('/v1/auth/login', {
      nombreUsuario,
      contrasena,
    })
    return {
      token: data.token,
      expiraEn: data.expiraEn,
      usuario: data.usuario,
    }
  },
}
