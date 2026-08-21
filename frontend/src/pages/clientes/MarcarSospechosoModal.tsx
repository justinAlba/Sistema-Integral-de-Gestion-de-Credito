import { useState } from 'react'
import { ShieldAlert, ShieldCheck } from 'lucide-react'
import { Button, Modal, Textarea } from '../../components/ui'
import { useMarcarSospechoso } from '../../hooks/useGuardarCliente'
import { getApiErrorMessage } from '../../services/apiError'

interface MarcarSospechosoModalProps {
  clienteId: string
  /** Estado actual — el modal ofrece la acción contraria (marcar si no lo está, desmarcar si sí). */
  enListaSospechosos: boolean
  onClose: () => void
}

/**
 * Marca/desmarca AML de un cliente — `PUT /Clientes/{id}/sospechoso`, endpoint que ya existía
 * en el backend con auditoría completa (usuario + fecha + nota) pero sin ningún punto de
 * entrada en la UI. Ver docs/AUDITORIA-Capacidades-API-sin-UI.md §3.
 */
export function MarcarSospechosoModal({ clienteId, enListaSospechosos, onClose }: MarcarSospechosoModalProps) {
  const marcar = useMarcarSospechoso(clienteId)
  const [nota, setNota] = useState('')
  const accionMarca = !enListaSospechosos

  return (
    <Modal title={accionMarca ? 'Marcar como sospechoso' : 'Desmarcar de la lista de sospechosos'} onClose={onClose} size="lg">
      <div className="flex flex-col gap-4">
        <p className="text-sm text-navy-700 dark:text-gray-300">
          {accionMarca
            ? 'Esta acción marca al cliente en la lista de sospechosos AML y queda auditada con tu usuario y la fecha.'
            : 'Esta acción retira al cliente de la lista de sospechosos AML y queda auditada igual que la marca original.'}
        </p>
        <Textarea
          label="Nota (obligatoria)"
          rows={3}
          value={nota}
          onChange={(e) => setNota(e.target.value)}
          placeholder="Motivo de la marca/desmarca…"
        />
        {marcar.isError && (
          <p className="text-sm text-red-700 dark:text-red-400">
            {getApiErrorMessage(marcar.error, 'No se pudo actualizar el estado AML.')}
          </p>
        )}
        <div className="flex justify-end gap-2 border-t border-navy-100 pt-4 dark:border-gray-700">
          <Button variant="secondary" onClick={onClose}>
            Cancelar
          </Button>
          <Button
            variant={accionMarca ? 'danger' : 'primary'}
            onClick={() =>
              marcar.mutate(
                { enListaSospechosos: accionMarca, nota: nota.trim() },
                { onSuccess: onClose },
              )
            }
            disabled={!nota.trim() || marcar.isPending}
          >
            {accionMarca ? <ShieldAlert size={16} /> : <ShieldCheck size={16} />}
            {marcar.isPending ? 'Guardando…' : accionMarca ? 'Marcar' : 'Desmarcar'}
          </Button>
        </div>
      </div>
    </Modal>
  )
}
