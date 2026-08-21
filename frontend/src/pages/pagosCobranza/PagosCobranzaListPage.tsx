import { useEffect, useState } from 'react'
import { Link } from 'react-router'
import { ArrowRight, Receipt } from 'lucide-react'
import { Badge, Card, FiltrosAvanzados, Pagination, Table, valoresFiltrosVacios } from '../../components/ui'
import type { CampoFiltro, TableColumn } from '../../components/ui'
import { usePrestamos, useResumenMora } from '../../hooks/usePrestamos'
import { estadoPrestamoBadgeVariant, estadoPrestamoLabels, type PrestamoResumen } from '../../services/prestamosService'

const formatoMoneda = new Intl.NumberFormat('es-DO', {
  style: 'currency',
  currency: 'DOP',
  minimumFractionDigits: 2,
})

const formatoCompacto = new Intl.NumberFormat('es-DO', {
  style: 'currency',
  currency: 'DOP',
  notation: 'compact',
  maximumFractionDigits: 1,
})

interface TramoMora {
  id: string
  etiqueta: string
  min: number
  max: number
  variant: 'success' | 'warning' | 'danger'
}

const TRAMOS_MORA: TramoMora[] = [
  { id: 'al-dia', etiqueta: 'Al día', min: 0, max: 0, variant: 'success' },
  { id: '1-30', etiqueta: '1–30 días', min: 1, max: 30, variant: 'warning' },
  { id: '31-60', etiqueta: '31–60 días', min: 31, max: 60, variant: 'warning' },
  { id: '61-90', etiqueta: '61–90 días', min: 61, max: 90, variant: 'danger' },
  { id: '90+', etiqueta: '90+ días', min: 91, max: Infinity, variant: 'danger' },
]

const tramoDe = (dias: number) => TRAMOS_MORA.find((t) => dias >= t.min && dias <= t.max) ?? TRAMOS_MORA[0]

const CAMPOS_FILTRO: CampoFiltro[] = [
  { campo: 'busqueda', label: 'Buscar', tipo: 'texto', placeholder: 'Cliente o No. préstamo…', ancho: 'lg' },
  {
    campo: 'estado',
    label: 'Estado',
    tipo: 'select',
    opciones: Object.entries(estadoPrestamoLabels)
      .filter(([valor]) => valor !== 'Cancelado')
      .map(([value, label]) => ({ value, label })),
  },
  {
    campo: 'tramoMora',
    label: 'Tramo de mora',
    tipo: 'select',
    opciones: TRAMOS_MORA.map((t) => ({ value: t.id, label: t.etiqueta })),
  },
]

/**
 * Cola de cobranza: préstamos vigentes/atrasados con saldo capital pendiente. Registrar el pago
 * se hace desde el detalle del préstamo (mismo endpoint real). El panel de mora agrupa la cartera
 * viva por tramo de días de atraso — ahora calculado en el servidor (`/v1/prestamos/resumen-mora`)
 * para que siga siendo correcto aunque la tabla de abajo esté paginada (docs/PLAN-Paginacion-Listados.md § 6.3).
 */
export function PagosCobranzaListPage() {
  const { data: resumenPorTramoApi } = useResumenMora()
  const [filtros, setFiltros] = useState<Record<string, string>>(valoresFiltrosVacios(['busqueda', 'estado', 'tramoMora']))
  const [busquedaAplicada, setBusquedaAplicada] = useState('')
  const [page, setPage] = useState(1)
  const [pageSize, setPageSize] = useState(10)

  useEffect(() => {
    const timeout = setTimeout(() => {
      setBusquedaAplicada(filtros.busqueda)
      setPage(1)
    }, 400)
    return () => clearTimeout(timeout)
  }, [filtros.busqueda])

  const tramoSeleccionado = TRAMOS_MORA.find((t) => t.id === filtros.tramoMora)

  const { data, isLoading, isError } = usePrestamos({
    page,
    pageSize,
    busqueda: busquedaAplicada || undefined,
    estado: filtros.estado || undefined,
    soloCarteraViva: !filtros.estado,
    diasMoraMin: tramoSeleccionado?.min,
    diasMoraMax: Number.isFinite(tramoSeleccionado?.max) ? tramoSeleccionado?.max : undefined,
  })

  const resumenPorTramo = TRAMOS_MORA.map((tramo) => {
    const agregado = resumenPorTramoApi?.find((r) => r.tramoId === tramo.id)
    return { tramo, cantidad: agregado?.cantidad ?? 0, saldoTotal: agregado?.saldoTotal ?? 0 }
  })

  const columns: TableColumn<PrestamoResumen>[] = [
    {
      header: 'No. Préstamo',
      accessor: (row) => (
        <Link
          to={`/prestamos/${row.id}`}
          className="font-medium text-navy-800 hover:underline dark:text-navy-400"
        >
          {row.numeroPrestamo}
        </Link>
      ),
    },
    { header: 'Cliente', accessor: (row) => row.clienteNombre },
    { header: 'Saldo capital', accessor: (row) => formatoMoneda.format(row.saldoCapital) },
    {
      header: 'Mora',
      accessor: (row) => {
        const tramo = tramoDe(row.diasMoraActual)
        return row.diasMoraActual > 0 ? (
          <Badge variant={tramo.variant}>{row.diasMoraActual} día(s) · {tramo.etiqueta}</Badge>
        ) : (
          <span className="text-navy-400 dark:text-gray-500">Al día</span>
        )
      },
    },
    {
      header: 'Estado',
      accessor: (row) => <Badge variant={estadoPrestamoBadgeVariant[row.estado]}>{estadoPrestamoLabels[row.estado]}</Badge>,
    },
    {
      header: '',
      accessor: (row) => (
        <Link
          to={`/prestamos/${row.id}`}
          className="inline-flex items-center gap-1 text-sm font-medium text-navy-800 hover:underline dark:text-navy-400"
        >
          Registrar pago
          <ArrowRight size={14} />
        </Link>
      ),
    },
  ]

  return (
    <div className="flex flex-col gap-4">
      <div>
        <h1 className="flex items-center gap-2 text-xl font-semibold text-navy-950 dark:text-gray-50">
          <Receipt size={20} className="text-navy-500 dark:text-gray-400" />
          Pagos y Cobranza
        </h1>
        <p className="text-sm text-navy-500 dark:text-gray-400">Cartera viva agrupada por tramo de mora.</p>
      </div>

      <div className="grid grid-cols-2 gap-3 sm:grid-cols-3 lg:grid-cols-5">
        {resumenPorTramo.map(({ tramo, cantidad, saldoTotal }) => {
          const activo = filtros.tramoMora === tramo.id
          return (
            <button
              key={tramo.id}
              type="button"
              onClick={() => {
                setFiltros((prev) => ({ ...prev, tramoMora: activo ? '' : tramo.id }))
                setPage(1)
              }}
              className={`flex flex-col items-start gap-1 rounded-lg border p-3 text-left transition-colors ${
                activo
                  ? 'border-navy-800 bg-navy-50 dark:border-navy-400 dark:bg-gray-800'
                  : 'border-navy-100 bg-white hover:bg-navy-50/60 dark:border-gray-700 dark:bg-gray-800/60 dark:hover:bg-gray-800'
              }`}
            >
              <Badge variant={tramo.variant}>{tramo.etiqueta}</Badge>
              <span className="text-lg font-semibold text-navy-950 dark:text-gray-50">{cantidad}</span>
              <span className="text-xs text-navy-500 dark:text-gray-400">{formatoCompacto.format(saldoTotal)} en saldo</span>
            </button>
          )
        })}
      </div>

      <FiltrosAvanzados
        campos={CAMPOS_FILTRO}
        valores={filtros}
        onCambiar={(campo, valor) => {
          setFiltros((prev) => ({ ...prev, [campo]: valor }))
          if (campo !== 'busqueda') setPage(1)
        }}
        onLimpiar={() => {
          setFiltros(valoresFiltrosVacios(['busqueda', 'estado', 'tramoMora']))
          setPage(1)
        }}
      />

      <Card>
        {isError ? (
          <p className="py-6 text-center text-sm text-red-700 dark:text-red-400">
            No se pudo cargar la cola de cobranza.
          </p>
        ) : (
          <>
            <Table
              columns={columns}
              data={data?.items ?? []}
              keyField={(row) => row.id}
              emptyMessage={isLoading ? 'Cargando…' : 'No hay préstamos que coincidan con los filtros.'}
            />
            <Pagination
              page={data?.page ?? page}
              totalPages={data?.totalPages ?? 0}
              totalCount={data?.totalCount ?? 0}
              pageSize={pageSize}
              onPageChange={setPage}
              onPageSizeChange={(nuevoTamano) => {
                setPageSize(nuevoTamano)
                setPage(1)
              }}
              etiqueta="préstamos"
            />
          </>
        )}
      </Card>
    </div>
  )
}
