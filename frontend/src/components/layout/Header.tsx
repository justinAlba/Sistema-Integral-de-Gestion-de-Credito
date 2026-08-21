import { Bell, LogOut } from 'lucide-react'
import { useLocation, useNavigate } from 'react-router'
import { navItems } from './nav-items'
import { useAuthStore } from '../../store/useAuthStore'

/**
 * Header superior: breadcrumb de la sección actual a la izquierda;
 * notificaciones y usuario/rol a la derecha (Fase 12: conectado a la sesión real).
 */
export function Header() {
  const location = useLocation()
  const navigate = useNavigate()
  const usuario = useAuthStore((s) => s.usuario)
  const cerrarSesion = useAuthStore((s) => s.cerrarSesion)

  function handleLogout() {
    cerrarSesion()
    navigate('/login', { replace: true })
  }

  const iniciales = usuario
    ? `${usuario.nombres.charAt(0)}${usuario.apellidos.charAt(0)}`.toUpperCase()
    : '—'
  const nombreCompleto = usuario ? `${usuario.nombres} ${usuario.apellidos}` : 'Sesión'
  const rolPrincipal = usuario?.roles[0] ?? ''
  const current = navItems.find((item) =>
    item.path === '/'
      ? location.pathname === '/'
      : location.pathname.startsWith(item.path),
  )
  const currentLabel = current?.label ?? 'Dashboard'

  return (
    <header className="flex h-16 shrink-0 items-center justify-between border-b border-navy-100 bg-white px-6 dark:border-gray-700 dark:bg-gray-800">
      <div className="flex items-center gap-2 text-sm">
        <span className="text-navy-400 dark:text-gray-500">SIGEC</span>
        <span className="text-navy-300 dark:text-gray-600">/</span>
        <span className="font-semibold text-navy-900 dark:text-gray-100">
          {currentLabel}
        </span>
      </div>

      <div className="flex items-center gap-4">
        <button
          type="button"
          className="relative rounded-full p-2 text-navy-600 hover:bg-navy-50 dark:text-gray-300 dark:hover:bg-gray-700"
          aria-label="Notificaciones"
        >
          <Bell size={20} strokeWidth={1.75} />
          <span className="absolute right-1.5 top-1.5 h-2 w-2 rounded-full bg-red-600" />
        </button>

        <div className="flex items-center gap-3 rounded-md px-2 py-1.5">
          <span className="flex h-8 w-8 items-center justify-center rounded-full bg-navy-800 text-xs font-semibold text-white">
            {iniciales}
          </span>
          <span className="text-left leading-tight">
            <span className="block text-sm font-medium text-navy-900 dark:text-gray-100">
              {nombreCompleto}
            </span>
            <span className="block text-xs text-navy-500 dark:text-gray-400">{rolPrincipal}</span>
          </span>
          <button
            type="button"
            onClick={handleLogout}
            className="rounded-md p-1.5 text-navy-400 hover:bg-navy-50 hover:text-navy-700 dark:text-gray-500 dark:hover:bg-gray-700"
            aria-label="Cerrar sesión"
            title="Cerrar sesión"
          >
            <LogOut size={16} />
          </button>
        </div>
      </div>
    </header>
  )
}
