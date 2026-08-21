import { useQuery } from '@tanstack/react-query'
import { motorScoringService } from '../services/motorScoringService'

export function useEvaluacionMotor(solicitudId: string | undefined) {
  return useQuery({
    queryKey: ['motor', 'evaluacion', solicitudId],
    queryFn: () => motorScoringService.obtenerEvaluacion(solicitudId!),
    enabled: Boolean(solicitudId),
  })
}

export function useCapacidadPago(solicitudId: string | undefined) {
  return useQuery({
    queryKey: ['motor', 'capacidad', solicitudId],
    queryFn: () => motorScoringService.obtenerCapacidad(solicitudId!),
    enabled: Boolean(solicitudId),
  })
}

export function usePoliticaCredito() {
  return useQuery({
    queryKey: ['motor', 'politica'],
    queryFn: () => motorScoringService.obtenerPolitica(),
  })
}

export function useRecomendacion(solicitudId: string | undefined) {
  return useQuery({
    queryKey: ['motor', 'recomendacion', solicitudId],
    queryFn: () => motorScoringService.obtenerRecomendacion(solicitudId!),
    enabled: Boolean(solicitudId),
  })
}
