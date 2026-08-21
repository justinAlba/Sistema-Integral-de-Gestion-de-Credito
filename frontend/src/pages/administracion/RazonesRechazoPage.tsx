import { useState } from 'react'
import { Link } from 'react-router'
import { ArrowLeft, Ban, CircleCheck, Trash2 } from 'lucide-react'
import { Badge, Button, Card, Input, Table } from '../../components/ui'
import type { TableColumn } from '../../components/ui'
import { getApiErrorMessage } from '../../services/apiError'
import { useRazonesRechazo, useRazonesRechazoMutations } from '../../hooks/useRazonesRechazo'
import type { RazonRechazoApi } from '../../services/razonesRechazoService'

/**
 * Administración del catálogo configurable de razones de rechazo (Fase 12 — Recomendación).
 * A diferencia de los catálogos base (Fase 2, fijos por migración), este lo mantiene el usuario:
 * altas y bajas desde aquí, sin desplegar código. Eliminar falla si la razón ya está en uso
 * por alguna solicitud rechazada (`RazonRechazoEnUsoException`, 409).
 */
export function RazonesRechazoPage() {
  const { data: razones, isLoading } = useRazonesRechazo()
  const { crear, eliminar, cambiarEstado } = useRazonesRechazoMutations()
  const [nombre, setNombre] = useState('')
  const [error, setError] = useState<string | null>(null)

  const handleCrear = () => {
    setError(null)
    crear.mutate(nombre.trim(), {
      onSuccess: () => setNombre(''),
      onError: (e) => setError(getApiErrorMessage(e, 'No se pudo registrar la razón.')),
    })
  }

  const handleEliminar = (id: number) => {
    setError(null)
    eliminar.mutate(id, {
      onError: (e) => setError(getApiErrorMessage(e, 'No se pudo eliminar la razón.')),
    })
  }

  const handleCambiarEstado = (razon: RazonRechazoApi) => {
    setError(null)
    cambiarEstado.mutate(
      { id: razon.id, activo: !razon.activo },
      { onError: (e) => setError(getApiErrorMessage(e, 'No se pudo cambiar el estado de la razón.')) },
    )
  }

  const columnas: TableColumn<RazonRechazoApi>[] = [
    { header: 'Nombre', accessor: (r) => r.nombre },
    {
      header: 'Estado',
      accessor: (r) => <Badge variant={r.activo ? 'success' : 'neutral'}>{r.activo ? 'Activa' : 'Inactiva'}</Badge>,
    },
    {
      header: '',
      className: 'text-right',
      accessor: (r) => (
        <div className="flex items-center justify-end gap-3">
          <button
            type="button"
            onClick={() => handleCambiarEstado(r)}
            disabled={cambiarEstado.isPending}
            className="inline-flex items-center gap-1 text-xs text-navy-600 hover:underline disabled:opacity-50 dark:text-gray-300"
          >
            {r.activo ? <Ban size={13} /> : <CircleCheck size={13} />}
            {r.activo ? 'Inactivar' : 'Activar'}
          </button>
          <button
            type="button"
            onClick={() => handleEliminar(r.id)}
            disabled={eliminar.isPending}
            className="inline-flex items-center gap-1 text-xs text-red-700 hover:underline disabled:opacity-50 dark:text-red-400"
          >
            <Trash2 size={13} />
            Eliminar
          </button>
        </div>
      ),
    },
  ]

  return (
    <div className="flex flex-col gap-4 pb-10">
      <div className="flex items-center gap-3">
        <Link to="/administracion" className="text-navy-500 hover:text-navy-800 dark:text-gray-400">
          <ArrowLeft size={20} />
        </Link>
        <h1 className="text-xl font-semibold text-navy-950 dark:text-gray-50">Razones de rechazo</h1>
      </div>

      {error && (
        <div className="flex items-center justify-between rounded-md bg-red-50 px-4 py-3 text-sm text-red-700 dark:bg-red-900/30 dark:text-red-400">
          <span>{error}</span>
          <button onClick={() => setError(null)} className="font-medium underline">
            cerrar
          </button>
        </div>
      )}

      <Card title="Registrar nueva razón">
        <div className="flex flex-wrap items-end gap-3">
          <Input
            label="Nombre"
            value={nombre}
            onChange={(e) => setNombre(e.target.value)}
            placeholder="p. ej. Capacidad de pago insuficiente"
            className="min-w-64"
          />
          <Button onClick={handleCrear} disabled={crear.isPending || !nombre.trim()}>
            {crear.isPending ? 'Registrando…' : 'Registrar'}
          </Button>
        </div>
      </Card>

      <Card title="Razones registradas">
        <Table
          columns={columnas}
          data={razones ?? []}
          keyField={(r) => r.id}
          emptyMessage={isLoading ? 'Cargando…' : 'No hay razones de rechazo registradas.'}
        />
      </Card>
    </div>
  )
}
