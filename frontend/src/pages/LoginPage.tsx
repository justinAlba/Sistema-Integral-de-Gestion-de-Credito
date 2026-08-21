import { useState, type FormEvent } from 'react'
import { useLocation, useNavigate } from 'react-router'
import { authService } from '../services/authService'
import { getApiErrorMessage } from '../services/apiError'
import { useAuthStore } from '../store/useAuthStore'
import { Button } from '../components/ui/Button'
import { Input } from '../components/ui/Input'

/** Login real contra SIGEC.API — no había pantalla de login porque el prototipo nunca la necesitó (Fase 12). */
export function LoginPage() {
  const [nombreUsuario, setNombreUsuario] = useState('')
  const [contrasena, setContrasena] = useState('')
  const [error, setError] = useState<string | null>(null)
  const [cargando, setCargando] = useState(false)

  const iniciarSesion = useAuthStore((s) => s.iniciarSesion)
  const navigate = useNavigate()
  const location = useLocation()
  const destino = (location.state as { desde?: string } | null)?.desde ?? '/'

  async function handleSubmit(e: FormEvent) {
    e.preventDefault()
    setError(null)
    setCargando(true)
    try {
      const sesion = await authService.login(nombreUsuario, contrasena)
      iniciarSesion(sesion)
      navigate(destino, { replace: true })
    } catch (err) {
      setError(getApiErrorMessage(err, 'Usuario o contraseña incorrectos.'))
    } finally {
      setCargando(false)
    }
  }

  return (
    <div className="flex min-h-screen items-center justify-center bg-navy-50 dark:bg-gray-900">
      <form
        onSubmit={handleSubmit}
        className="w-full max-w-sm space-y-5 rounded-lg border border-navy-100 bg-white p-8 shadow-sm dark:border-gray-700 dark:bg-gray-800"
      >
        <div className="text-center">
          <h1 className="text-2xl font-bold text-navy-900 dark:text-gray-100">SIGEC</h1>
          <p className="mt-1 text-sm text-navy-500 dark:text-gray-400">
            Sistema de Gestión de Crédito
          </p>
        </div>

        {error && (
          <div className="rounded-md bg-red-50 px-4 py-3 text-sm text-red-700 dark:bg-red-900/30 dark:text-red-400">
            {error}
          </div>
        )}

        <Input
          label="Usuario"
          value={nombreUsuario}
          onChange={(e) => setNombreUsuario(e.target.value)}
          autoFocus
          required
        />
        <Input
          label="Contraseña"
          type="password"
          value={contrasena}
          onChange={(e) => setContrasena(e.target.value)}
          required
        />

        <Button type="submit" variant="primary" className="w-full justify-center" disabled={cargando}>
          {cargando ? 'Ingresando…' : 'Ingresar'}
        </Button>
      </form>
    </div>
  )
}
