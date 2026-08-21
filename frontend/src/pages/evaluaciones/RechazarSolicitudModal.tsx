import { useState } from 'react'
import { Ban, Plus, X } from 'lucide-react'
import { Button, Modal, Select, Textarea } from '../../components/ui'
import { useRazonesRechazo, useRazonesRechazoMutations } from '../../hooks/useRazonesRechazo'

interface RechazarSolicitudModalProps {
  onClose: () => void
  onConfirmar: (razonRechazoId: number, descripcion: string) => void
  enviando: boolean
}

/**
 * Modal de rechazo de la Fase 12: la razón se elige de un catálogo configurable
 * (ver `RazonesRechazoPage`, en Administración) y la descripción es el detalle libre que
 * amplía esa razón — ambos viajan en `RechazarSolicitudRequest` (razonRechazoId + motivoRechazo).
 *
 * La gestión de razones (alta) está embebida acá para que registrar una razón nueva no obligue
 * a abandonar la solicitud que se está rechazando: se crea inline y queda preseleccionada.
 */
export function RechazarSolicitudModal({ onClose, onConfirmar, enviando }: RechazarSolicitudModalProps) {
  const { data: razones, isLoading } = useRazonesRechazo()
  const { crear } = useRazonesRechazoMutations()
  const [razonRechazoId, setRazonRechazoId] = useState('')
  const [descripcion, setDescripcion] = useState('')
  const [creandoRazon, setCreandoRazon] = useState(false)
  const [nombreNuevaRazon, setNombreNuevaRazon] = useState('')

  const razonesActivas = razones?.filter((r) => r.activo) ?? []
  const puedeConfirmar = Boolean(razonRechazoId) && descripcion.trim().length > 0

  const confirmarNuevaRazon = () => {
    const nombre = nombreNuevaRazon.trim()
    if (!nombre) return
    crear.mutate(nombre, {
      onSuccess: (nueva) => {
        setRazonRechazoId(String(nueva.id))
        setNombreNuevaRazon('')
        setCreandoRazon(false)
      },
    })
  }

  return (
    <Modal title="Rechazar solicitud" onClose={onClose} size="lg">
      <div className="flex flex-col gap-4">
        {!creandoRazon ? (
          <div className="flex items-end gap-2">
            <div className="flex-1">
              <Select
                label="Razón de rechazo"
                value={razonRechazoId}
                onChange={(e) => setRazonRechazoId(e.target.value)}
                disabled={isLoading}
              >
                <option value="">Seleccioná una razón…</option>
                {razonesActivas.map((r) => (
                  <option key={r.id} value={r.id}>
                    {r.nombre}
                  </option>
                ))}
              </Select>
            </div>
            <Button type="button" variant="secondary" onClick={() => setCreandoRazon(true)}>
              <Plus size={16} />
              Nueva razón
            </Button>
          </div>
        ) : (
          <div className="flex flex-col gap-2 rounded-md border border-navy-100 bg-navy-50/50 p-3 dark:border-gray-700 dark:bg-gray-900/40">
            <div className="flex items-end gap-2">
              <div className="flex-1">
                <Textarea
                  label="Nombre de la nueva razón"
                  rows={1}
                  value={nombreNuevaRazon}
                  onChange={(e) => setNombreNuevaRazon(e.target.value)}
                  placeholder="Ej.: Ingresos insuficientes"
                  autoFocus
                />
              </div>
              <Button
                type="button"
                onClick={confirmarNuevaRazon}
                disabled={!nombreNuevaRazon.trim() || crear.isPending}
              >
                {crear.isPending ? 'Guardando…' : 'Agregar'}
              </Button>
              <Button
                type="button"
                variant="secondary"
                onClick={() => {
                  setCreandoRazon(false)
                  setNombreNuevaRazon('')
                }}
              >
                <X size={16} />
              </Button>
            </div>
            {crear.isError && <p className="text-xs text-red-600 dark:text-red-400">No se pudo crear la razón.</p>}
          </div>
        )}

        <Textarea
          label="Descripción"
          rows={3}
          value={descripcion}
          onChange={(e) => setDescripcion(e.target.value)}
          placeholder="Detalle específico del rechazo…"
        />

        <div className="flex justify-end gap-2 border-t border-navy-100 pt-4 dark:border-gray-700">
          <Button variant="secondary" onClick={onClose}>
            Cancelar
          </Button>
          <Button
            variant="danger"
            onClick={() => onConfirmar(Number(razonRechazoId), descripcion.trim())}
            disabled={!puedeConfirmar || enviando}
          >
            <Ban size={16} />
            {enviando ? 'Rechazando…' : 'Rechazar'}
          </Button>
        </div>
      </div>
    </Modal>
  )
}
