import { useEffect, useState } from 'react'
import { Link } from 'react-router'
import { ArrowRight, PlayCircle, Plus } from 'lucide-react'
import { Badge, Button, Card, Input, Pagination, Select, Table } from '../../components/ui'
import type { TableColumn } from '../../components/ui'
import { useSolicitudes } from '../../hooks/useSolicitudes'
import { useSolicitudMutations } from '../../hooks/useSolicitudMutations'
import { SolicitudFormModal } from './SolicitudFormModal'
import {
  EstadoSolicitud,
  estadoSolicitudBadgeVariant,
  estadoSolicitudLabels,
} from '../../types/solicitud'
import type { SolicitudListItem } from '../../types/solicitud'

const estadoFiltroOptions: { value: '' | EstadoSolicitud; label: string }[] = [
  { value: '', label: 'Todos los estados' },
  ...Object.entries(estadoSolicitudLabels).map(([value, label]) => ({
    value: Number(value) as EstadoSolicitud,
    label,
  })),
]

const formatoMoneda = new Intl.NumberFormat('es-DO', {
  style: 'currency',
  currency: 'DOP',
  minimumFractionDigits: 0,
})

const botonAccion =
  'inline-flex items-center justify-center rounded-md p-1.5 text-navy-500 hover:bg-navy-50 hover:text-navy-800 dark:text-gray-400 dark:hover:bg-gray-800 dark:hover:text-gray-100 disabled:cursor-not-allowed disabled:opacity-40'

/** Acciones rápidas de una fila: iniciar proceso (Creada), o ir al detalle para el resto del flujo. */
function AccionesRapidas({ solicitud }: { solicitud: SolicitudListItem }) {
  const { iniciarProceso } = useSolicitudMutations()

  if (solicitud.estado === EstadoSolicitud.Creada) {
    return (
      <button
        type="button"
        onClick={() => iniciarProceso.mutate(solicitud.id)}
        title="Iniciar proceso"
        className={botonAccion}
      >
        <PlayCircle size={16} />
      </button>
    )
  }

  return (
    <Link to={`/solicitudes/${solicitud.id}`} title="Ver detalle" className={botonAccion}>
      <ArrowRight size={16} />
    </Link>
  )
}

export function SolicitudesListPage() {
  const [estado, setEstado] = useState<'' | EstadoSolicitud>('')
  const [busquedaInput, setBusquedaInput] = useState('')
  const [busqueda, setBusqueda] = useState('')
  const [page, setPage] = useState(1)
  const [pageSize, setPageSize] = useState(10)
  const [modalNuevaAbierto, setModalNuevaAbierto] = useState(false)

  // Debounce simple de la búsqueda por texto — mismo patrón que ClientesListPage.
  useEffect(() => {
    const timeout = setTimeout(() => {
      setBusqueda(busquedaInput)
      setPage(1)
    }, 400)
    return () => clearTimeout(timeout)
  }, [busquedaInput])

  const { data, isLoading, isError } = useSolicitudes({
    page,
    pageSize,
    estado: estado === '' ? undefined : estado,
    busqueda: busqueda || undefined,
  })

  const columns: TableColumn<SolicitudListItem>[] = [
    {
      header: 'No. Solicitud',
      accessor: (row) => (
        <Link
          to={`/solicitudes/${row.id}`}
          className="font-medium text-navy-800 hover:underline dark:text-navy-400"
        >
          {row.numeroSolicitud}
        </Link>
      ),
    },
    { header: 'Cliente', accessor: (row) => row.clienteNombreCompleto },
    {
      header: 'Monto solicitado',
      accessor: (row) => (row.montoSolicitado != null ? formatoMoneda.format(row.montoSolicitado) : '—'),
    },
    { header: 'Fecha', accessor: (row) => new Date(row.fechaSolicitud).toLocaleDateString('es-DO') },
    {
      header: 'Estado',
      accessor: (row) => (
        <Badge variant={estadoSolicitudBadgeVariant[row.estado]}>{estadoSolicitudLabels[row.estado]}</Badge>
      ),
    },
    {
      header: 'Acciones',
      accessor: (row) => <AccionesRapidas solicitud={row} />,
    },
  ]

  return (
    <div className="flex flex-col gap-4">
      <div className="flex items-center justify-between">
        <div>
          <h1 className="text-xl font-semibold text-navy-950 dark:text-gray-50">Solicitudes</h1>
        </div>
        <Button variant="primary" onClick={() => setModalNuevaAbierto(true)}>
          <Plus size={16} />
          Nueva solicitud
        </Button>
      </div>

      <Card>
        <div className="mb-4 flex flex-col gap-3 sm:flex-row sm:items-end">
          <div className="flex-1">
            <Input
              label="Buscar"
              placeholder="No. de solicitud, nombre, apellido o cédula del cliente"
              value={busquedaInput}
              onChange={(e) => setBusquedaInput(e.target.value)}
            />
          </div>
          <div className="sm:w-56">
            <Select
              label="Estado"
              value={estado}
              onChange={(e) => {
                const value = e.target.value
                setEstado(value === '' ? '' : (Number(value) as EstadoSolicitud))
                setPage(1)
              }}
            >
              {estadoFiltroOptions.map((option) => (
                <option key={option.label} value={option.value}>
                  {option.label}
                </option>
              ))}
            </Select>
          </div>
        </div>

        {isError ? (
          <p className="py-6 text-center text-sm text-red-700 dark:text-red-400">
            No se pudo cargar el listado de solicitudes.
          </p>
        ) : (
          <>
            <Table
              columns={columns}
              data={data?.items ?? []}
              keyField={(row) => row.id}
              emptyMessage={
                isLoading
                  ? 'Cargando solicitudes…'
                  : (data?.totalCount ?? 0) > 0
                    ? 'Ninguna solicitud coincide con los filtros seleccionados.'
                    : 'No hay solicitudes registradas.'
              }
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
              etiqueta="solicitudes"
            />
          </>
        )}
      </Card>

      {modalNuevaAbierto && <SolicitudFormModal onClose={() => setModalNuevaAbierto(false)} />}
    </div>
  )
}
