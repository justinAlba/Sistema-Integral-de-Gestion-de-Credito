/**
 * Simula la latencia de una llamada real a la API para que los estados de
 * carga/loading de la UI se comporten igual que cuando se conecte el backend
 * real de Solicitudes/Préstamos.
 */
export function conLatencia<T>(valor: T, ms = 350): Promise<T> {
  return new Promise((resolve) => setTimeout(() => resolve(valor), ms))
}
