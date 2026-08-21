import { keepPreviousData, useQuery } from '@tanstack/react-query'
import { clientesService, type ObtenerClientesParams } from '../services/clientesService'

/** Listado paginado/filtrado de clientes. */
export function useClientes(params: ObtenerClientesParams) {
  return useQuery({
    queryKey: ['clientes', params],
    queryFn: () => clientesService.listar(params),
    placeholderData: keepPreviousData,
  })
}
