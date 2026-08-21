import { useState } from 'react'
import { Modal, Button, Input } from '../../components/ui'
import { getApiErrorMessage } from '../../services/apiError'
import { useUsuarioMutations } from '../../hooks/useUsuarios'
import type { UsuarioApi } from '../../services/usuariosService'

interface ResetearContrasenaModalProps {
  usuario: UsuarioApi
  onClose: () => void
}

/** Reseteo administrativo de contraseña — no exige la contraseña anterior (ver ResetearContrasenaHandler). */
export function ResetearContrasenaModal({ usuario, onClose }: ResetearContrasenaModalProps) {
  const { resetearContrasena } = useUsuarioMutations()
  const [contrasenaNueva, setContrasenaNueva] = useState('')
  const [error, setError] = useState<string | null>(null)
  const [exito, setExito] = useState(false)

  const confirmar = () => {
    setError(null)
    resetearContrasena.mutate(
      { id: usuario.id, contrasenaNueva },
      { onSuccess: () => setExito(true), onError: (e) => setError(getApiErrorMessage(e, 'No se pudo resetear la contraseña.')) },
    )
  }

  return (
    <Modal title={`Resetear contraseña de ${usuario.nombreUsuario}`} onClose={onClose}>
      <div className="flex flex-col gap-4">
        {error && (
          <div className="rounded-md bg-red-50 px-3 py-2 text-sm text-red-700 dark:bg-red-900/30 dark:text-red-400">
            {error}
          </div>
        )}
        {exito ? (
          <p className="text-sm text-green-700 dark:text-green-400">Contraseña actualizada correctamente.</p>
        ) : (
          <Input
            label="Contraseña nueva"
            type="password"
            value={contrasenaNueva}
            onChange={(e) => setContrasenaNueva(e.target.value)}
            helperText="Mínimo 8 caracteres. El usuario deberá usarla en su próximo inicio de sesión."
          />
        )}

        <div className="flex justify-end gap-2 border-t border-navy-100 pt-4 dark:border-gray-700">
          <Button variant="secondary" onClick={onClose}>
            {exito ? 'Cerrar' : 'Cancelar'}
          </Button>
          {!exito && (
            <Button onClick={confirmar} disabled={contrasenaNueva.trim().length < 8 || resetearContrasena.isPending}>
              {resetearContrasena.isPending ? 'Guardando…' : 'Resetear'}
            </Button>
          )}
        </div>
      </div>
    </Modal>
  )
}
