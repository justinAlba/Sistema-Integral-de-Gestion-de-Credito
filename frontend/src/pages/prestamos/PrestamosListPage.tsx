import { useEffect, useState } from 'react'
import { Link } from 'react-router'
import { Badge, Card, FiltrosAvanzados, Pagination, Table, valoresFiltrosVacios } from '../../components/ui'
import type { CampoFiltro, TableColumn } from '../../components/ui'
import { usePrestamos } from '../../hooks/usePrestamos'
import { estadoPrestamoBadgeVariant, estadoPrestamoLabels, type PrestamoResumen } from '../../services/prestamosService'

const formatoMoneda = new Intl.NumberFormat('es-DO', { style: 'currency', currency: 'DOP', minimumFractionDigits: 0 })

const CAMPOS_FILTRO: CampoFiltro[] = [
  { campo: 'busqueda', label: 'Buscar', tipo: 'texto', placeholder: 'Cliente o No. préstamo…', ancho: 'lg' },
  {
    campo: 'estado',
    label: 'Estado',
    tipo: 'select',
    opciones: Object.entries(estadoPrestamoLabels).map(([value, label]) => ({ value, label })),
  },
]

export function PrestamosListPage() {
  const [filtros, setFiltros] = useState<Record<string, string>>(valoresFiltrosVacios(['busqueda', 'estado']))
  const [busquedaAplicada, setBusquedaAplicada] = useState('')
  const [page, setPage] = useState(1)
  const [pageSize, setPageSize] = useState(10)

  // Debounce del texto libre — el resto de los filtros ya paginan/consultan al servidor.
  useEffect(() => {
    const timeout = setTimeout(() => {
      setBusquedaAplicada(filtros.busqueda)
      setPage(1)
    }, 400)
    return () => clearTimeout(timeout)
  }, [filtros.busqueda])

  const { data, isLoading, isError } = usePrestamos({
    page,
    pageSize,
    busqueda: busquedaAplicada || undefined,
    estado: filtros.estado || undefined,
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
    { header: 'Monto desembolsado', accessor: (row) => formatoMoneda.format(row.montoDesembolsado) },
    { header: 'Saldo capital', accessor: (row) => formatoMoneda.format(row.saldoCapital) },
    { header: 'Fecha de desembolso', accessor: (row) => new Date(row.fechaDesembolso).toLocaleDateString('es-DO') },
    { header: 'Días de mora', accessor: (row) => row.diasMoraActual || '—' },
    {
      header: 'Estado',
      accessor: (row) => <Badge variant={estadoPrestamoBadgeVariant[row.estado]}>{estadoPrestamoLabels[row.estado]}</Badge>,
    },
  ]

  return (
    <div className="flex flex-col gap-4">
      <div>
        <h1 className="text-xl font-semibold text-navy-950 dark:text-gray-50">Préstamos</h1>
      </div>

      <FiltrosAvanzados
        campos={CAMPOS_FILTRO}
        valores={filtros}
        onCambiar={(campo, valor) => {
          setFiltros((prev) => ({ ...prev, [campo]: valor }))
          if (campo !== 'busqueda') setPage(1)
        }}
        onLimpiar={() => {
          setFiltros(valoresFiltrosVacios(['busqueda', 'estado']))
          setPage(1)
        }}
      />

      <Card>
        {isError ? (
          <p className="py-6 text-center text-sm text-red-700 dark:text-red-400">
            No se pudo cargar el listado de préstamos.
          </p>
        ) : (
          <>
            <Table
              columns={columns}
              data={data?.items ?? []}
              keyField={(row) => row.id}
              emptyMessage={isLoading ? 'Cargando préstamos…' : 'No hay préstamos que coincidan con los filtros.'}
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
