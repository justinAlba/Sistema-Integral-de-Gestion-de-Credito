import { Navigate, Outlet, useLocation } from 'react-router'
import { useAuthStore } from '../store/useAuthStore'

/** Exige sesión vigente (Fase 12: el prototipo nunca tuvo login). Sin token → a /login, recordando a dónde iba. */
export function RutaProtegida() {
  const sesionVigente = useAuthStore((s) => s.sesionVigente())
  const location = useLocation()

  if (!sesionVigente) {
    return <Navigate to="/login" state={{ desde: location.pathname }} replace />
  }

  return <Outlet />
}
