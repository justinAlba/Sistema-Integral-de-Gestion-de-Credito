import { useMutation, useQuery, useQueryClient } from '@tanstack/react-query'
import { destinosCreditoService, type DestinoCreditoPayload } from '../services/destinosCreditoService'

const CLAVE = ['destinos-credito']

export function useDestinosCredito() {
  return useQuery({ queryKey: CLAVE, queryFn: destinosCreditoService.listar })
}

export function useDestinoCreditoMutations() {
  const queryClient = useQueryClient()
  const invalidar = () => queryClient.invalidateQueries({ queryKey: CLAVE })

  const crear = useMutation({
    mutationFn: (payload: DestinoCreditoPayload) => destinosCreditoService.crear(payload),
    onSuccess: invalidar,
  })

  const actualizar = useMutation({
    mutationFn: ({ id, payload }: { id: number; payload: DestinoCreditoPayload }) => destinosCreditoService.actualizar(id, payload),
    onSuccess: invalidar,
  })

  const cambiarEstado = useMutation({
    mutationFn: ({ id, activo }: { id: number; activo: boolean }) => destinosCreditoService.cambiarEstado(id, activo),
    onSuccess: invalidar,
  })

  return { crear, actualizar, cambiarEstado }
}
