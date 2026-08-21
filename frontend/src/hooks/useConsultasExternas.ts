import { useMutation, useQuery, useQueryClient } from '@tanstack/react-query'
import { consultasExternasService } from '../services/consultasExternasService'

export function useConsultarBuroExterno() {
  const queryClient = useQueryClient()
  return useMutation({
    mutationFn: (numeroCedula: string) => consultasExternasService.consultarBuro(numeroCedula),
    onSuccess: (_data, numeroCedula) => {
      queryClient.invalidateQueries({ queryKey: ['consultas-externas', 'buro', 'historial', numeroCedula] })
    },
  })
}

export function useHistorialBuroExterno(numeroCedula: string | null) {
  return useQuery({
    queryKey: ['consultas-externas', 'buro', 'historial', numeroCedula],
    queryFn: () => consultasExternasService.historialBuro(numeroCedula!),
    enabled: Boolean(numeroCedula),
  })
}

export function useConsultarJceExterno() {
  return useMutation({
    mutationFn: (numeroCedula: string) => consultasExternasService.consultarJce(numeroCedula),
  })
}
