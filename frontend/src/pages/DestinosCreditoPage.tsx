import { useMemo, useState } from 'react'
import { Ban, CircleCheck, Compass, Pencil, Plus } from 'lucide-react'
import { Badge, Button, Card, FiltrosAvanzados, Table, valoresFiltrosVacios } from '../components/ui'
import type { CampoFiltro, TableColumn } from '../components/ui'
import { getApiErrorMessage } from '../services/apiError'
import { useDestinoCreditoMutations, useDestinosCredito } from '../hooks/useDestinosCredito'
import type { DestinoCreditoApi } from '../services/destinosCreditoService'
import { DestinoCreditoModal } from './destinosCredito/DestinoCreditoModal'

const CAMPOS_FILTRO: CampoFiltro[] = [
  { campo: 'busqueda', label: 'Buscar', tipo: 'texto', placeholder: 'Código o nombre…', ancho: 'lg' },
  {
    campo: 'estado',
    label: 'Estado',
    tipo: 'select',
    opciones: [
      { value: 'activo', label: 'Activos' },
      { value: 'inactivo', label: 'Inactivos' },
    ],
  },
]

/**
 * Mantenimiento de Destino de crédito / finalidad del préstamo (Fase 22) — antes sólo existía
 * como catálogo fijo sembrado a mano; esto lo vuelve administrable: alta, edición y
 * activar/inactivar, con el puntaje del indicador FINALIDAD editable y puntuando de inmediato
 * (ver la nota sobre PuntajeDirecto en MotorScoring). El factor de capacidad no se edita directo
 * — se deriva en el servidor de los 6 atributos booleanos que sí se editan aquí.
 */
export function DestinosCreditoPage() {
  const { data: destinos, isLoading, isError } = useDestinosCredito()
  const { cambiarEstado } = useDestinoCreditoMutations()

  const [modalDestino, setModalDestino] = useState<DestinoCreditoApi | null | undefined>(undefined)
  const [error, setError] = useState<string | null>(null)
  const [filtros, setFiltros] = useState<Record<string, string>>(valoresFiltrosVacios(['busqueda', 'estado']))

  const filas = useMemo(() => {
    const busqueda = filtros.busqueda.trim().toLowerCase()
    return (destinos ?? []).filter((d) => {
      if (busqueda && !`${d.codigo} ${d.nombre}`.toLowerCase().includes(busqueda)) return false
      if (filtros.estado === 'activo' && !d.activo) return false
      if (filtros.estado === 'inactivo' && d.activo) return false
      return true
    })
  }, [destinos, filtros])

  const handleCambiarEstado = (destino: DestinoCreditoApi) => {
    setError(null)
    cambiarEstado.mutate(
      { id: destino.id, activo: !destino.activo },
      { onError: (e) => setError(getApiErrorMessage(e, 'No se pudo cambiar el estado del destino de crédito.')) },
    )
  }

  const columnas: TableColumn<DestinoCreditoApi>[] = [
    {
      header: 'Destino',
      accessor: (d) => (
        <div className="flex flex-col">
          <span className="font-medium text-navy-900 dark:text-gray-100">{d.nombre}</span>
          <span className="text-xs text-navy-500 dark:text-gray-400">{d.codigo}</span>
        </div>
      ),
    },
    {
      header: 'Puntaje (Finalidad)',
      accessor: (d) => <span className="tabular-nums">{d.puntajeScoring.toFixed(2)}</span>,
    },
    {
      header: 'Factor de capacidad',
      accessor: (d) => <span className="tabular-nums">{d.factorCapacidad.toFixed(2)}</span>,
    },
    {
      header: 'Requisitos',
      accessor: (d) => (
        <div className="flex flex-wrap gap-1">
          {d.requiereGarantia && <Badge variant="warning">Garantía</Badge>}
          {d.requiereSeguro && <Badge variant="warning">Seguro</Badge>}
          {d.requiereEvidenciaUso && <Badge variant="neutral">Evidencia de uso</Badge>}
          {!d.requiereGarantia && !d.requiereSeguro && !d.requiereEvidenciaUso && (
            <span className="text-xs text-navy-400 dark:text-gray-500">Ninguno</span>
          )}
        </div>
      ),
    },
    {
      header: 'Estado',
      accessor: (d) => <Badge variant={d.activo ? 'success' : 'neutral'}>{d.activo ? 'Activo' : 'Inactivo'}</Badge>,
    },
    {
      header: '',
      className: 'text-right',
      accessor: (d) => (
        <div className="flex items-center justify-end gap-3">
          <button
            type="button"
            onClick={() => setModalDestino(d)}
            className="inline-flex items-center gap-1 text-xs text-navy-600 hover:underline dark:text-gray-300"
          >
            <Pencil size={13} />
            Editar
          </button>
          <button
            type="button"
            onClick={() => handleCambiarEstado(d)}
            disabled={cambiarEstado.isPending}
            className="inline-flex items-center gap-1 text-xs text-navy-600 hover:underline disabled:opacity-50 dark:text-gray-300"
          >
            {d.activo ? <Ban size={13} /> : <CircleCheck size={13} />}
            {d.activo ? 'Inactivar' : 'Activar'}
          </button>
        </div>
      ),
    },
  ]

  return (
    <div className="flex flex-col gap-4 pb-10">
      <div className="flex items-center justify-between">
        <div>
          <h1 className="flex items-center gap-2 text-xl font-semibold text-navy-950 dark:text-gray-50">
            <Compass size={20} className="text-navy-500 dark:text-gray-400" />
            Destinos de crédito
          </h1>
          <p className="text-sm text-navy-500 dark:text-gray-400">
            Finalidades del préstamo — su puntaje es el que usa el motor de scoring en el indicador FINALIDAD, y su
            naturaleza (se aprecia, es productivo, se consume…) deriva el factor que ajusta la capacidad de pago.
          </p>
        </div>
        <Button onClick={() => setModalDestino(null)}>
          <Plus size={16} />
          Nuevo destino
        </Button>
      </div>

      {error && (
        <div className="rounded-md bg-red-50 px-4 py-3 text-sm text-red-700 dark:bg-red-900/30 dark:text-red-400">{error}</div>
      )}

      <FiltrosAvanzados
        campos={CAMPOS_FILTRO}
        valores={filtros}
        onCambiar={(campo, valor) => setFiltros((prev) => ({ ...prev, [campo]: valor }))}
        onLimpiar={() => setFiltros(valoresFiltrosVacios(['busqueda', 'estado']))}
      />

      <Card>
        {isError ? (
          <p className="py-6 text-center text-sm text-red-700 dark:text-red-400">No se pudo cargar el catálogo de destinos de crédito.</p>
        ) : (
          <Table
            columns={columnas}
            data={filas}
            keyField={(d) => d.id}
            emptyMessage={isLoading ? 'Cargando…' : 'No hay destinos que coincidan con los filtros.'}
          />
        )}
      </Card>

      {modalDestino !== undefined && <DestinoCreditoModal destino={modalDestino} onClose={() => setModalDestino(undefined)} />}
    </div>
  )
}
