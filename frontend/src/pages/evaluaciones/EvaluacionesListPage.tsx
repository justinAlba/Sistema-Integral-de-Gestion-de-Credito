import { useEffect, useState } from 'react'
import { Link } from 'react-router'
import { Eye } from 'lucide-react'
import { Badge, Card, Input, Select, Table } from '../../components/ui'
import type { TableColumn } from '../../components/ui'
import { useSolicitudes } from '../../hooks/useSolicitudes'
import {
  EstadoSolicitud,
  estadoSolicitudBadgeVariant,
  estadoSolicitudLabels,
} from '../../types/solicitud'
import type { SolicitudListItem } from '../../types/solicitud'

/** Estados relevantes para la bandeja de evaluación: en proceso hacia adelante. */
const estadosBandeja: EstadoSolicitud[] = [
  EstadoSolicitud.EnProceso,
  EstadoSolicitud.Analisis,
  EstadoSolicitud.Aceptada,
  EstadoSolicitud.Rechazada,
]

const estadoFiltroOptions: { value: '' | EstadoSolicitud; label: string }[] = [
  { value: '', label: 'Todos (en proceso o decididas)' },
  ...estadosBandeja.map((value) => ({ value, label: estadoSolicitudLabels[value] })),
]

/**
 * Bandeja de evaluación (Fase 12) — solicitudes que ya iniciaron proceso, conectada a la API
 * real. Desde aquí se entra al detalle de evaluación (buró → capacidad → scoring →
 * recomendación → decisión), no desde Solicitudes.
 */
export function EvaluacionesListPage() {
  const [estado, setEstado] = useState<'' | EstadoSolicitud>('')
  const [busquedaInput, setBusquedaInput] = useState('')
  const [busqueda, setBusqueda] = useState('')

  // Debounce simple — mismo patrón que ClientesListPage/SolicitudesListPage.
  useEffect(() => {
    const timeout = setTimeout(() => setBusqueda(busquedaInput), 400)
    return () => clearTimeout(timeout)
  }, [busquedaInput])

  // Sin filtro de estado no hay un solo query "en alguno de estos 4 estados" en el backend
  // (el endpoint filtra por un único EstadoSolicitud) — se piden los 4 en paralelo y se
  // combinan. El volumen de solicitudes "en proceso" de una cooperativa es bajo, así que
  // no hace falta paginar esta bandeja todavía. La búsqueda (No. solicitud/cliente/cédula) sí
  // la resuelve el servidor en cada uno de los 4 — ver ObtenerSolicitudesQuery.
  const filtroBusqueda = busqueda || undefined
  const enProceso = useSolicitudes({ estado: EstadoSolicitud.EnProceso, pageSize: 100, busqueda: filtroBusqueda })
  const analisis = useSolicitudes({ estado: EstadoSolicitud.Analisis, pageSize: 100, busqueda: filtroBusqueda })
  const aceptadas = useSolicitudes({ estado: EstadoSolicitud.Aceptada, pageSize: 100, busqueda: filtroBusqueda })
  const rechazadas = useSolicitudes({ estado: EstadoSolicitud.Rechazada, pageSize: 100, busqueda: filtroBusqueda })

  const isLoading = enProceso.isLoading || analisis.isLoading || aceptadas.isLoading || rechazadas.isLoading
  const isError = enProceso.isError || analisis.isError || aceptadas.isError || rechazadas.isError

  const todas: SolicitudListItem[] = [
    ...(enProceso.data?.items ?? []),
    ...(analisis.data?.items ?? []),
    ...(aceptadas.data?.items ?? []),
    ...(rechazadas.data?.items ?? []),
  ].sort((a, b) => b.fechaSolicitud.localeCompare(a.fechaSolicitud))

  const filas = estado === '' ? todas : todas.filter((s) => s.estado === estado)

  const columns: TableColumn<SolicitudListItem>[] = [
    { header: 'No. Solicitud', accessor: (row) => row.numeroSolicitud },
    { header: 'Cliente', accessor: (row) => row.clienteNombreCompleto },
    { header: 'Fecha', accessor: (row) => new Date(row.fechaSolicitud).toLocaleDateString('es-DO') },
    {
      header: 'Estado',
      accessor: (row) => (
        <Badge variant={estadoSolicitudBadgeVariant[row.estado]}>{estadoSolicitudLabels[row.estado]}</Badge>
      ),
    },
    {
      header: 'Acciones',
      accessor: (row) => (
        <Link
          to={`/evaluaciones/${row.id}`}
          title="Continuar proceso de evaluación"
          className="inline-flex items-center justify-center rounded-md p-1.5 text-navy-500 hover:bg-navy-50 hover:text-navy-800 dark:text-gray-400 dark:hover:bg-gray-800 dark:hover:text-gray-100"
        >
          <Eye size={16} />
        </Link>
      ),
    },
  ]

  return (
    <div className="flex flex-col gap-4">
      <div>
        <h1 className="text-xl font-semibold text-navy-950 dark:text-gray-50">Evaluaciones</h1>
        <p className="text-sm text-navy-500 dark:text-gray-400">
          Solicitudes en proceso o ya decididas. Buró, capacidad de pago, scoring, recomendación
          y decisión se trabajan desde el detalle de cada una.
        </p>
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
          <div className="sm:w-64">
            <Select
              label="Estado"
              value={estado}
              onChange={(e) => {
                const value = e.target.value
                setEstado(value === '' ? '' : (Number(value) as EstadoSolicitud))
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
            No se pudo cargar la bandeja de evaluaciones.
          </p>
        ) : (
          <Table
            columns={columns}
            data={filas}
            keyField={(row) => row.id}
            emptyMessage={
              isLoading
                ? 'Cargando…'
                : 'No hay solicitudes en proceso o decididas todavía. Inicia el proceso desde Solicitudes.'
            }
          />
        )}
      </Card>
    </div>
  )
}
