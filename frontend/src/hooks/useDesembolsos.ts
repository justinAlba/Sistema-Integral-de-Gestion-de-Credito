import { useQuery } from '@tanstack/react-query'
import { prestamosService } from '../services/prestamosService'

/** Histórico de desembolsos = listado de préstamos ya nacidos (Fase 9/11, API real). */
/** TODO(docs/PLAN-Paginacion-Listados.md § 2.1): sin paginación propia todavía —
 * pageSize:100 preserva el comportamiento previo (traía todo) ahora que el endpoint pagina. */
export function useDesembolsosHistorico() {
  return useQuery({
    queryKey: ['prestamos', 'historico-desembolsos'],
    queryFn: () => prestamosService.listar({ pageSize: 100 }),
    select: (data) => data.items,
  })
}
