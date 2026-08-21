import { ChevronsLeft, ChevronLeft, ChevronRight, ChevronsRight } from 'lucide-react'
import { Select } from './Select'

const TAMANOS_PAGINA_DEFECTO = [10, 25, 50, 100]

interface PaginationProps {
  page: number
  totalPages: number
  totalCount: number
  pageSize: number
  onPageChange: (page: number) => void
  /** Si se omite, no se muestra el selector — la pantalla usa un tamaño fijo. */
  onPageSizeChange?: (pageSize: number) => void
  pageSizeOptions?: number[]
  /** Sustantivo plural para el texto "Mostrando registros X a Y de Z <etiqueta>". */
  etiqueta?: string
}

/**
 * Barra de paginación homologada — primero/anterior/página actual/siguiente/último +
 * selector de tamaño de página + "Mostrando registros X a Y de Z". Reemplaza la paginación
 * escrita a mano en `ClientesListPage` (única pantalla que la tenía) para que el resto de
 * listados (`docs/PLAN-Paginacion-Listados.md`) la reutilicen tal cual en vez de reinventar
 * el texto/espaciado cada vez. Se oculta sola si no hay registros.
 */
export function Pagination({
  page,
  totalPages,
  totalCount,
  pageSize,
  onPageChange,
  onPageSizeChange,
  pageSizeOptions = TAMANOS_PAGINA_DEFECTO,
  etiqueta = 'registros',
}: PaginationProps) {
  if (totalCount === 0) return null

  const desde = (page - 1) * pageSize + 1
  const hasta = Math.min(page * pageSize, totalCount)
  const esPrimera = page <= 1
  const esUltima = page >= totalPages

  return (
    <div
      className="mt-4 flex flex-col gap-3 border-t border-navy-100 pt-4 text-sm text-navy-500 sm:flex-row sm:items-center sm:justify-between dark:border-gray-700 dark:text-gray-400"
      aria-live="polite"
    >
      <div className="flex items-center gap-1">
        <button
          type="button"
          onClick={() => onPageChange(1)}
          disabled={esPrimera}
          aria-label="Primera página"
          className="rounded-md p-1.5 text-navy-500 hover:bg-navy-50 disabled:cursor-not-allowed disabled:opacity-40 dark:text-gray-400 dark:hover:bg-gray-800"
        >
          <ChevronsLeft size={16} />
        </button>
        <button
          type="button"
          onClick={() => onPageChange(Math.max(1, page - 1))}
          disabled={esPrimera}
          aria-label="Página anterior"
          className="rounded-md p-1.5 text-navy-500 hover:bg-navy-50 disabled:cursor-not-allowed disabled:opacity-40 dark:text-gray-400 dark:hover:bg-gray-800"
        >
          <ChevronLeft size={16} />
        </button>
        <span
          aria-current="page"
          className="min-w-8 rounded-md bg-navy-800 px-2.5 py-1 text-center text-sm font-medium text-white dark:bg-navy-600"
        >
          {page}
        </span>
        <button
          type="button"
          onClick={() => onPageChange(Math.min(totalPages, page + 1))}
          disabled={esUltima}
          aria-label="Página siguiente"
          className="rounded-md p-1.5 text-navy-500 hover:bg-navy-50 disabled:cursor-not-allowed disabled:opacity-40 dark:text-gray-400 dark:hover:bg-gray-800"
        >
          <ChevronRight size={16} />
        </button>
        <button
          type="button"
          onClick={() => onPageChange(totalPages)}
          disabled={esUltima}
          aria-label="Última página"
          className="rounded-md p-1.5 text-navy-500 hover:bg-navy-50 disabled:cursor-not-allowed disabled:opacity-40 dark:text-gray-400 dark:hover:bg-gray-800"
        >
          <ChevronsRight size={16} />
        </button>
      </div>

      <div className="flex items-center gap-3">
        {onPageSizeChange && (
          <Select
            aria-label="Registros por página"
            value={pageSize}
            onChange={(e) => onPageSizeChange(Number(e.target.value))}
            className="!py-1 text-sm"
          >
            {pageSizeOptions.map((tamano) => (
              <option key={tamano} value={tamano}>
                {tamano}
              </option>
            ))}
          </Select>
        )}
        <span>
          Mostrando {etiqueta} {desde} a {hasta} de {totalCount}
        </span>
      </div>
    </div>
  )
}
