import { Search, SlidersHorizontal, X } from 'lucide-react'
import { Input, Select } from '.'

export interface CampoFiltro {
  campo: string
  label: string
  tipo: 'texto' | 'select'
  opciones?: { value: string; label: string }[]
  placeholder?: string
  /** Ancho relativo dentro de la fila — por defecto todos comparten el espacio disponible. */
  ancho?: 'sm' | 'md' | 'lg'
}

interface FiltrosAvanzadosProps {
  campos: CampoFiltro[]
  valores: Record<string, string>
  onCambiar: (campo: string, valor: string) => void
  onLimpiar: () => void
}

const ANCHOS: Record<NonNullable<CampoFiltro['ancho']>, string> = {
  sm: 'w-36',
  md: 'w-52',
  lg: 'w-72',
}

/**
 * Barra de filtros avanzados reutilizable — un `campo` de texto se trata como búsqueda libre
 * (ícono de lupa), el resto son `<select>` de catálogo. Diseñada para vivir arriba de cualquier
 * `Table` de listado: un `useMemo` en la página filtra `data` en memoria contra `valores`, sin
 * tocar el fetch (los listados de SIGEC hoy son bajos en volumen — no justifica paginar/filtrar
 * en el servidor todavía, ver nota de Fase 12 en docs/PLAN-DESARROLLO.md sobre el mismo criterio
 * aplicado a EvaluacionesListPage). Cuenta cuántos filtros están activos para que "Limpiar" no
 * aparezca cuando no hace falta.
 */
export function FiltrosAvanzados({ campos, valores, onCambiar, onLimpiar }: FiltrosAvanzadosProps) {
  const activos = Object.values(valores).filter((v) => v.trim() !== '').length

  return (
    <div className="flex flex-col gap-3 rounded-lg border border-navy-100 bg-navy-50/40 p-3 dark:border-gray-700 dark:bg-gray-800/40">
      <div className="flex items-center justify-between">
        <span className="flex items-center gap-1.5 text-xs font-semibold uppercase tracking-wide text-navy-500 dark:text-gray-400">
          <SlidersHorizontal size={13} />
          Filtros
          {activos > 0 && (
            <span className="rounded-full bg-navy-800 px-1.5 py-0.5 text-[10px] font-semibold text-white dark:bg-navy-500">
              {activos}
            </span>
          )}
        </span>
        {activos > 0 && (
          <button
            type="button"
            onClick={onLimpiar}
            className="inline-flex items-center gap-1 text-xs font-medium text-navy-600 hover:underline dark:text-gray-300"
          >
            <X size={12} />
            Limpiar filtros
          </button>
        )}
      </div>

      <div className="flex flex-wrap items-end gap-3">
        {campos.map((c) => {
          const ancho = ANCHOS[c.ancho ?? 'md']
          if (c.tipo === 'texto') {
            return (
              <div key={c.campo} className={`relative ${ancho}`}>
                <Input
                  label={c.label}
                  value={valores[c.campo] ?? ''}
                  onChange={(e) => onCambiar(c.campo, e.target.value)}
                  placeholder={c.placeholder}
                  className="pl-8"
                />
                <Search size={14} className="absolute bottom-2.5 left-2.5 text-navy-400 dark:text-gray-500" />
              </div>
            )
          }
          return (
            <Select
              key={c.campo}
              label={c.label}
              value={valores[c.campo] ?? ''}
              onChange={(e) => onCambiar(c.campo, e.target.value)}
              className={ancho}
            >
              <option value="">Todos</option>
              {c.opciones?.map((o) => (
                <option key={o.value} value={o.value}>
                  {o.label}
                </option>
              ))}
            </Select>
          )
        })}
      </div>
    </div>
  )
}
