import { useMutation, useQueryClient } from '@tanstack/react-query'
import { prestamosService, type DatosPago } from '../services/prestamosService'

export function useRegistrarPago(prestamoId: string) {
  const queryClient = useQueryClient()
  return useMutation({
    mutationFn: (datos: DatosPago) => prestamosService.registrarPago(prestamoId, datos),
    onSuccess: () => {
      queryClient.invalidateQueries({ queryKey: ['prestamos'] })
    },
  })
}
