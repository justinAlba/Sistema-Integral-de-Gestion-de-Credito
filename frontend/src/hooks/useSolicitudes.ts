import { keepPreviousData, useQuery } from '@tanstack/react-query'
import { solicitudesService, type FiltroSolicitudes } from '../services/solicitudesService'

export function useSolicitudes(filtro: FiltroSolicitudes = {}) {
  return useQuery({
    queryKey: ['solicitudes', filtro],
    queryFn: () => solicitudesService.listar(filtro),
    placeholderData: keepPreviousData,
  })
}
