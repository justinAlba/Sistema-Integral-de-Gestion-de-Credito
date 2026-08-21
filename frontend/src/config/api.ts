/**
 * Configuración base de la API consumida por el frontend.
 * La URL se toma de la variable de entorno VITE_API_BASE_URL (ver .env / .env.example).
 */
export const API_BASE_URL: string =
  import.meta.env.VITE_API_BASE_URL ?? 'http://localhost:5076/api'
