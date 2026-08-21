import { useQuery } from '@tanstack/react-query'
import { clientesService } from '../services/clientesService'

/** Expediente completo de un cliente por id. */
export function useCliente(id: string | undefined) {
  return useQuery({
    queryKey: ['clientes', id],
    queryFn: () => clientesService.obtenerPorId(id!),
    enabled: Boolean(id),
  })
}

/** Historial de auditoría del expediente (marcas AML y futuros cambios de campo). */
export function useHistorialCliente(id: string | undefined) {
  return useQuery({
    queryKey: ['clientes', id, 'historial'],
    queryFn: () => clientesService.historial(id!),
    enabled: Boolean(id),
  })
}
