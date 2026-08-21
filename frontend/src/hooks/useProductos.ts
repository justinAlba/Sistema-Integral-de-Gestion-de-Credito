import { useMutation, useQuery, useQueryClient } from '@tanstack/react-query'
import { productosService, type ProductoPayload } from '../services/productosService'

const CLAVE = ['productos']

export function useProductos() {
  return useQuery({ queryKey: CLAVE, queryFn: productosService.listar })
}

export function useProductoMutations() {
  const queryClient = useQueryClient()
  const invalidar = () => queryClient.invalidateQueries({ queryKey: CLAVE })

  const crear = useMutation({
    mutationFn: (payload: ProductoPayload) => productosService.crear(payload),
    onSuccess: invalidar,
  })

  const actualizar = useMutation({
    mutationFn: ({ id, payload }: { id: number; payload: ProductoPayload }) => productosService.actualizar(id, payload),
    onSuccess: invalidar,
  })

  const cambiarEstado = useMutation({
    mutationFn: ({ id, activo }: { id: number; activo: boolean }) => productosService.cambiarEstado(id, activo),
    onSuccess: invalidar,
  })

  const actualizarCargosSeguros = useMutation({
    mutationFn: ({ id, items }: { id: number; items: { configuracionCargoSeguroId: number; obligatorio: boolean }[] }) =>
      productosService.actualizarCargosSeguros(id, items),
    onSuccess: invalidar,
  })

  return { crear, actualizar, cambiarEstado, actualizarCargosSeguros }
}
