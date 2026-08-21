import { useQuery } from '@tanstack/react-query'
import { prestamosService } from '../services/prestamosService'

export function usePrestamo(id: string | undefined) {
  return useQuery({
    queryKey: ['prestamos', id],
    queryFn: () => prestamosService.obtenerPorId(id!),
    enabled: Boolean(id),
  })
}
