import { useMutation, useQuery, useQueryClient } from '@tanstack/react-query'
import { razonesRechazoService } from '../services/razonesRechazoService'

const CLAVE = ['razones-rechazo']

export function useRazonesRechazo() {
  return useQuery({ queryKey: CLAVE, queryFn: razonesRechazoService.listar })
}

export function useRazonesRechazoMutations() {
  const queryClient = useQueryClient()
  const invalidar = () => queryClient.invalidateQueries({ queryKey: CLAVE })

  const crear = useMutation({
    mutationFn: (nombre: string) => razonesRechazoService.crear(nombre),
    onSuccess: invalidar,
  })

  const eliminar = useMutation({
    mutationFn: (id: number) => razonesRechazoService.eliminar(id),
    onSuccess: invalidar,
  })

  const cambiarEstado = useMutation({
    mutationFn: ({ id, activo }: { id: number; activo: boolean }) => razonesRechazoService.cambiarEstado(id, activo),
    onSuccess: invalidar,
  })

  return { crear, eliminar, cambiarEstado }
}
