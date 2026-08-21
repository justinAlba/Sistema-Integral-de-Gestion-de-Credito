import { useQuery } from '@tanstack/react-query'
import { solicitudesService } from '../services/solicitudesService'

export function useSolicitud(id: string | undefined) {
  return useQuery({
    queryKey: ['solicitudes', id],
    queryFn: () => solicitudesService.obtenerPorId(id!),
    enabled: Boolean(id),
  })
}
