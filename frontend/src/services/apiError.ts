import { isAxiosError } from 'axios'

/**
 * El backend responde errores de negocio como ProblemDetails
 * (`{ title, status, detail }`, ver SIGEC.API.Middleware.DomainExceptionHandler).
 * Esta función extrae un mensaje legible para mostrar en la UI.
 */
export function getApiErrorMessage(error: unknown, fallback = 'Ocurrió un error inesperado.'): string {
  if (isAxiosError(error)) {
    const detail = error.response?.data?.detail
    if (typeof detail === 'string') return detail
  }
  // Los servicios simulados (ver clientesService) lanzan Error con el mismo
  // mensaje que devolvería el backend, en vez de una respuesta HTTP.
  if (error instanceof Error && error.message) return error.message
  return fallback
}
