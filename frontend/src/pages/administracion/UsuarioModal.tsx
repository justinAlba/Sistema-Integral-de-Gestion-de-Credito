import { useState } from 'react'
import { Modal, Button, Input } from '../../components/ui'
import { getApiErrorMessage } from '../../services/apiError'
import { useUsuarioMutations } from '../../hooks/useUsuarios'
import { useRoles } from '../../hooks/useRoles'
import type { UsuarioApi } from '../../services/usuariosService'

interface UsuarioModalProps {
  usuario: UsuarioApi | null
  onClose: () => void
}

/**
 * Alta y edición de usuario en un mismo modal (Fase 14). El alta pide contraseña inicial y
 * roles de una vez; la edición sólo toca datos personales — la contraseña se cambia aparte
 * (reseteo administrativo) y los roles se reasignan aparte, ambos desde la fila de la tabla.
 */
export function UsuarioModal({ usuario, onClose }: UsuarioModalProps) {
  const esEdicion = usuario !== null
  const { data: roles } = useRoles()
  const { crear, actualizar } = useUsuarioMutations()

  const [nombreUsuario, setNombreUsuario] = useState(usuario?.nombreUsuario ?? '')
  const [contrasena, setContrasena] = useState('')
  const [nombres, setNombres] = useState(usuario?.nombres ?? '')
  const [apellidos, setApellidos] = useState(usuario?.apellidos ?? '')
  const [email, setEmail] = useState(usuario?.email ?? '')
  const [codigoEmpleado, setCodigoEmpleado] = useState(usuario?.codigoEmpleado ?? '')
  const [rolesIds, setRolesIds] = useState<number[]>(usuario?.roles.map((r) => r.id) ?? [])
  const [error, setError] = useState<string | null>(null)

  const toggleRol = (id: number) =>
    setRolesIds((prev) => (prev.includes(id) ? prev.filter((r) => r !== id) : [...prev, id]))

  const puedeConfirmar =
    nombres.trim() && apellidos.trim() && email.trim() && codigoEmpleado.trim() &&
    (esEdicion || (nombreUsuario.trim() && contrasena.trim().length >= 8))

  const guardando = crear.isPending || actualizar.isPending

  const confirmar = () => {
    setError(null)
    if (esEdicion) {
      actualizar.mutate(
        { id: usuario.id, payload: { nombres: nombres.trim(), apellidos: apellidos.trim(), email: email.trim(), codigoEmpleado: codigoEmpleado.trim() } },
        { onSuccess: onClose, onError: (e) => setError(getApiErrorMessage(e, 'No se pudo actualizar el usuario.')) },
      )
    } else {
      crear.mutate(
        {
          nombreUsuario: nombreUsuario.trim(),
          contrasena,
          nombres: nombres.trim(),
          apellidos: apellidos.trim(),
          email: email.trim(),
          codigoEmpleado: codigoEmpleado.trim(),
          rolesIds,
        },
        { onSuccess: onClose, onError: (e) => setError(getApiErrorMessage(e, 'No se pudo crear el usuario.')) },
      )
    }
  }

  return (
    <Modal title={esEdicion ? 'Editar usuario' : 'Nuevo usuario'} onClose={onClose} size="lg">
      <div className="flex flex-col gap-4">
        {error && (
          <div className="rounded-md bg-red-50 px-3 py-2 text-sm text-red-700 dark:bg-red-900/30 dark:text-red-400">
            {error}
          </div>
        )}

        {!esEdicion && (
          <div className="grid grid-cols-2 gap-3">
            <Input
              label="Nombre de usuario"
              value={nombreUsuario}
              onChange={(e) => setNombreUsuario(e.target.value)}
              placeholder="jvargas"
            />
            <Input
              label="Contraseña inicial"
              type="password"
              value={contrasena}
              onChange={(e) => setContrasena(e.target.value)}
              helperText="Mínimo 8 caracteres."
            />
          </div>
        )}

        <div className="grid grid-cols-2 gap-3">
          <Input label="Nombres" value={nombres} onChange={(e) => setNombres(e.target.value)} />
          <Input label="Apellidos" value={apellidos} onChange={(e) => setApellidos(e.target.value)} />
        </div>

        <div className="grid grid-cols-2 gap-3">
          <Input label="Email" type="email" value={email} onChange={(e) => setEmail(e.target.value)} />
          <Input label="Código de empleado" value={codigoEmpleado} onChange={(e) => setCodigoEmpleado(e.target.value)} placeholder="EMP-0002" />
        </div>

        {!esEdicion && (
          <div className="flex flex-col gap-2">
            <span className="text-sm font-medium text-navy-900 dark:text-gray-200">Roles</span>
            <div className="flex flex-wrap gap-3 rounded-md border border-navy-100 p-3 dark:border-gray-700">
              {(roles ?? []).map((r) => (
                <label key={r.id} className="flex items-center gap-2 text-sm text-navy-800 dark:text-gray-200">
                  <input type="checkbox" checked={rolesIds.includes(r.id)} onChange={() => toggleRol(r.id)} />
                  {r.nombre}
                </label>
              ))}
            </div>
          </div>
        )}

        <div className="flex justify-end gap-2 border-t border-navy-100 pt-4 dark:border-gray-700">
          <Button variant="secondary" onClick={onClose}>
            Cancelar
          </Button>
          <Button onClick={confirmar} disabled={!puedeConfirmar || guardando}>
            {guardando ? 'Guardando…' : esEdicion ? 'Guardar cambios' : 'Crear usuario'}
          </Button>
        </div>
      </div>
    </Modal>
  )
}
