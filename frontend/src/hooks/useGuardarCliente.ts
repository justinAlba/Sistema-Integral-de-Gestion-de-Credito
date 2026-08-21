import { useMutation, useQueryClient } from '@tanstack/react-query'
import { clientesService } from '../services/clientesService'
import type { ClienteFormValues } from '../schemas/clienteSchema'

/** Crea un cliente nuevo e invalida el listado. */
export function useCrearCliente() {
  const queryClient = useQueryClient()
  return useMutation({
    mutationFn: (payload: ClienteFormValues) => clientesService.crear(payload),
    onSuccess: () => {
      queryClient.invalidateQueries({ queryKey: ['clientes'] })
    },
  })
}

/** Actualiza un cliente existente e invalida el listado y su detalle. */
export function useActualizarCliente(id: string) {
  const queryClient = useQueryClient()
  return useMutation({
    mutationFn: (payload: ClienteFormValues) => clientesService.actualizar(id, payload),
    onSuccess: () => {
      queryClient.invalidateQueries({ queryKey: ['clientes'] })
    },
  })
}

/** Marca/desmarca AML — invalida el expediente y su historial de auditoría. */
export function useMarcarSospechoso(id: string) {
  const queryClient = useQueryClient()
  return useMutation({
    mutationFn: ({ enListaSospechosos, nota }: { enListaSospechosos: boolean; nota?: string }) =>
      clientesService.marcarSospechoso(id, enListaSospechosos, nota),
    onSuccess: () => {
      queryClient.invalidateQueries({ queryKey: ['clientes', id] })
      queryClient.invalidateQueries({ queryKey: ['clientes', id, 'historial'] })
    },
  })
}
