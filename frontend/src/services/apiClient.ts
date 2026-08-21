import axios from 'axios'
import { API_BASE_URL } from '../config/api'
import { useAuthStore } from '../store/useAuthStore'

/**
 * Cliente Axios base para consumir SIGEC.API.
 * Los servicios de cada dominio deben importar esta instancia en vez de
 * crear clientes Axios propios.
 */
export const apiClient = axios.create({
  baseURL: API_BASE_URL,
  headers: {
    'Content-Type': 'application/json',
  },
})

// Adjunta el JWT de la sesión (ver useAuthStore) a toda petición — casi todos los
// controladores de SIGEC.API exigen [Authorize]. `/v1/auth/login` no lo necesita, pero
// mandar el header de más no le hace daño (no hay token todavía en ese momento).
apiClient.interceptors.request.use((config) => {
  const token = useAuthStore.getState().token
  if (token) {
    config.headers.Authorization = `Bearer ${token}`
  }
  return config
})

// 401 con sesión que creíamos vigente = el token venció o el backend lo rechazó por otra
// razón. Se cierra sesión y se manda a /login — sin esto, la UI se queda mostrando
// pantallas a medio cargar con errores crípticos en vez de pedir credenciales de nuevo.
apiClient.interceptors.response.use(
  (response) => response,
  (error) => {
    if (axios.isAxiosError(error) && error.response?.status === 401 && useAuthStore.getState().token) {
      useAuthStore.getState().cerrarSesion()
      if (window.location.pathname !== '/login') {
        window.location.assign('/login')
      }
    }
    return Promise.reject(error)
  },
)
