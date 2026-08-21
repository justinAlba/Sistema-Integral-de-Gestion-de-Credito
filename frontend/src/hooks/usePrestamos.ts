import { keepPreviousData, useQuery } from '@tanstack/react-query'
import { prestamosService, type FiltroPrestamos } from '../services/prestamosService'

/** Listado paginado/filtrado de préstamos. */
export function usePrestamos(filtro: FiltroPrestamos = {}) {
  return useQuery({
    queryKey: ['prestamos', filtro],
    queryFn: () => prestamosService.listar(filtro),
    placeholderData: keepPreviousData,
  })
}

/** Agregado por tramo de mora de la cartera viva — calculado en el servidor, no en el navegador
 * (paginar el listado de préstamos rompería este total si se calculara sobre una sola página). */
export function useResumenMora() {
  return useQuery({
    queryKey: ['prestamos', 'resumen-mora'],
    queryFn: () => prestamosService.resumenMora(),
  })
}
