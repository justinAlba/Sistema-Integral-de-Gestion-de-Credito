import { useMutation, useQuery, useQueryClient } from '@tanstack/react-query'
import { prestamosService, type CrearDescuentoAutomaticoInput } from '../services/prestamosService'

/** Débitos automáticos (nómina/cuenta bancaria) configurados sobre un préstamo. */
export function useDescuentosAutomaticos(prestamoId: string | undefined) {
  return useQuery({
    queryKey: ['prestamos', prestamoId, 'descuentos-automaticos'],
    queryFn: () => prestamosService.listarDescuentosAutomaticos(prestamoId!),
    enabled: Boolean(prestamoId),
  })
}

export function useDescuentoAutomaticoMutations(prestamoId: string) {
  const queryClient = useQueryClient()
  const invalidar = () =>
    queryClient.invalidateQueries({ queryKey: ['prestamos', prestamoId, 'descuentos-automaticos'] })

  const crear = useMutation({
    mutationFn: (datos: CrearDescuentoAutomaticoInput) =>
      prestamosService.crearDescuentoAutomatico(prestamoId, datos),
    onSuccess: invalidar,
  })

  const desactivar = useMutation({
    mutationFn: (descuentoId: string) => prestamosService.desactivarDescuentoAutomatico(prestamoId, descuentoId),
    onSuccess: invalidar,
  })

  return { crear, desactivar }
}
