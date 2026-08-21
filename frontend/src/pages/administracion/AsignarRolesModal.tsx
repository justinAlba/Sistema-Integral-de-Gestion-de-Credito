import { useState } from 'react'
import { Modal, Button } from '../../components/ui'
import { getApiErrorMessage } from '../../services/apiError'
import { useUsuarioMutations } from '../../hooks/useUsuarios'
import { useRoles } from '../../hooks/useRoles'
import type { UsuarioApi } from '../../services/usuariosService'

interface AsignarRolesModalProps {
  usuario: UsuarioApi
  onClose: () => void
}

/** Reasigna el set completo de roles de un usuario, separado del alta/edición de datos personales. */
export function AsignarRolesModal({ usuario, onClose }: AsignarRolesModalProps) {
  const { data: roles } = useRoles()
  const { asignarRoles } = useUsuarioMutations()
  const [rolesIds, setRolesIds] = useState<number[]>(usuario.roles.map((r) => r.id))
  const [error, setError] = useState<string | null>(null)

  const toggleRol = (id: number) =>
    setRolesIds((prev) => (prev.includes(id) ? prev.filter((r) => r !== id) : [...prev, id]))

  const confirmar = () => {
    setError(null)
    asignarRoles.mutate(
      { id: usuario.id, rolesIds },
      { onSuccess: onClose, onError: (e) => setError(getApiErrorMessage(e, 'No se pudieron actualizar los roles.')) },
    )
  }

  return (
    <Modal title={`Roles de ${usuario.nombreUsuario}`} onClose={onClose}>
      <div className="flex flex-col gap-4">
        {error && (
          <div className="rounded-md bg-red-50 px-3 py-2 text-sm text-red-700 dark:bg-red-900/30 dark:text-red-400">
            {error}
          </div>
        )}

        <div className="flex flex-col gap-2 rounded-md border border-navy-100 p-3 dark:border-gray-700">
          {(roles ?? []).map((r) => (
            <label key={r.id} className="flex items-center gap-2 text-sm text-navy-800 dark:text-gray-200">
              <input type="checkbox" checked={rolesIds.includes(r.id)} onChange={() => toggleRol(r.id)} />
              {r.nombre}
            </label>
          ))}
        </div>

        <div className="flex justify-end gap-2 border-t border-navy-100 pt-4 dark:border-gray-700">
          <Button variant="secondary" onClick={onClose}>
            Cancelar
          </Button>
          <Button onClick={confirmar} disabled={asignarRoles.isPending}>
            {asignarRoles.isPending ? 'Guardando…' : 'Guardar'}
          </Button>
        </div>
      </div>
    </Modal>
  )
}
