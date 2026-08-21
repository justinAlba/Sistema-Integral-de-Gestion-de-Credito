import { useState } from 'react'
import { Modal, Button, Badge } from '../../components/ui'
import { getApiErrorMessage } from '../../services/apiError'
import { useProductoMutations } from '../../hooks/useProductos'
import { useConfiguracionesCargoSeguro } from '../../hooks/useCargosSeguros'
import type { ProductoApi } from '../../services/productosService'

interface ProductoCargosSegurosModalProps {
  producto: ProductoApi
  onClose: () => void
}

/**
 * Qué cargos/seguros del mantenimiento (ver docs/PLAN-Productos-Cargos-Roles.md §2) quedan
 * predefinidos para este producto, y cuáles son obligatorios. Al armar una condición sobre este
 * producto, éstas son las opciones que se ofrecen ya calculadas (capital × % / plazo).
 */
export function ProductoCargosSegurosModal({ producto, onClose }: ProductoCargosSegurosModalProps) {
  const { data: configuraciones, isLoading } = useConfiguracionesCargoSeguro()
  const { actualizarCargosSeguros } = useProductoMutations()

  const [seleccion, setSeleccion] = useState<Map<number, boolean>>(
    () => new Map(producto.cargosSeguros.map((cs) => [cs.configuracionCargoSeguroId, cs.obligatorio])),
  )
  const [error, setError] = useState<string | null>(null)

  const toggle = (configuracionId: number) => {
    setSeleccion((prev) => {
      const next = new Map(prev)
      if (next.has(configuracionId)) {
        next.delete(configuracionId)
      } else {
        next.set(configuracionId, false)
      }
      return next
    })
  }

  const toggleObligatorio = (configuracionId: number) => {
    setSeleccion((prev) => {
      const next = new Map(prev)
      const actual = next.get(configuracionId)
      if (actual !== undefined) next.set(configuracionId, !actual)
      return next
    })
  }

  const guardar = () => {
    setError(null)
    const items = [...seleccion.entries()].map(([configuracionCargoSeguroId, obligatorio]) => ({
      configuracionCargoSeguroId,
      obligatorio,
    }))
    actualizarCargosSeguros.mutate(
      { id: producto.id, items },
      { onSuccess: onClose, onError: (e) => setError(getApiErrorMessage(e, 'No se pudo guardar la predefinición.')) },
    )
  }

  const activas = (configuraciones ?? []).filter((c) => c.activo)

  return (
    <Modal title={`Cargos y seguros de ${producto.nombre}`} onClose={onClose} size="xl">
      <div className="flex flex-col gap-4">
        <p className="text-sm text-navy-500 dark:text-gray-400">
          Marca las configuraciones del mantenimiento que aplican a este producto. "Obligatorio" significa que no se
          puede quitar al armar una condición sobre este producto.
        </p>

        {error && (
          <div className="rounded-md bg-red-50 px-3 py-2 text-sm text-red-700 dark:bg-red-900/30 dark:text-red-400">
            {error}
          </div>
        )}

        <div className="flex flex-col divide-y divide-navy-100 rounded-md border border-navy-100 dark:divide-gray-700 dark:border-gray-700">
          {isLoading && <p className="p-3 text-sm text-navy-500 dark:text-gray-400">Cargando…</p>}
          {!isLoading && activas.length === 0 && (
            <p className="p-3 text-sm text-navy-500 dark:text-gray-400">
              No hay configuraciones activas en el mantenimiento todavía.
            </p>
          )}
          {activas.map((c) => {
            const marcado = seleccion.has(c.id)
            return (
              <div key={c.id} className="flex items-center justify-between gap-3 px-3 py-2.5">
                <label className="flex flex-1 items-center gap-2 text-sm text-navy-800 dark:text-gray-200">
                  <input type="checkbox" checked={marcado} onChange={() => toggle(c.id)} />
                  <span className="flex flex-col">
                    <span className="font-medium">{c.tipoCargoSeguroNombre}</span>
                    <span className="text-xs text-navy-500 dark:text-gray-400">
                      {c.empresaProveedoraNombre} · {c.porcentaje.toFixed(2)}% del capital
                    </span>
                  </span>
                  <Badge variant={c.esSeguro ? 'info' : 'neutral'} className="ml-1">
                    {c.esSeguro ? 'Seguro' : 'Cargo'}
                  </Badge>
                </label>
                {marcado && (
                  <label className="flex shrink-0 items-center gap-1.5 text-xs text-navy-600 dark:text-gray-300">
                    <input type="checkbox" checked={seleccion.get(c.id) ?? false} onChange={() => toggleObligatorio(c.id)} />
                    Obligatorio
                  </label>
                )}
              </div>
            )
          })}
        </div>

        <div className="flex justify-end gap-2 border-t border-navy-100 pt-4 dark:border-gray-700">
          <Button variant="secondary" onClick={onClose}>
            Cancelar
          </Button>
          <Button onClick={guardar} disabled={actualizarCargosSeguros.isPending}>
            {actualizarCargosSeguros.isPending ? 'Guardando…' : 'Guardar predefinición'}
          </Button>
        </div>
      </div>
    </Modal>
  )
}
