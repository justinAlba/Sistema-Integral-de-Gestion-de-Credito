import { NavLink } from 'react-router'
import { navItems } from './nav-items'

/**
 * Sidebar izquierdo fijo con los módulos del sistema. Resalta el módulo
 * activo según la ruta actual (React Router `NavLink`).
 */
export function Sidebar() {
  return (
    <aside className="flex w-64 shrink-0 flex-col bg-navy-950 text-navy-100">
      <div className="flex h-16 items-center gap-2 border-b border-white/10 px-5">
        <span className="flex h-8 w-8 items-center justify-center rounded-md bg-navy-600 text-sm font-bold text-white">
          S
        </span>
        <div className="leading-tight">
          <p className="text-sm font-semibold text-white">SIGEC</p>
          <p className="text-[11px] text-navy-400">Gestión de Créditos</p>
        </div>
      </div>

      <nav className="flex-1 overflow-y-auto px-3 py-4">
        <ul className="flex flex-col gap-1">
          {navItems.map(({ label, path, icon: Icon }) => (
            <li key={path}>
              <NavLink
                to={path}
                end={path === '/'}
                className={({ isActive }) =>
                  `flex items-center gap-3 rounded-md px-3 py-2 text-sm font-medium transition-colors ${
                    isActive
                      ? 'bg-navy-700 text-white'
                      : 'text-navy-100/80 hover:bg-navy-800 hover:text-white'
                  }`
                }
              >
                <Icon size={18} strokeWidth={1.75} />
                {label}
              </NavLink>
            </li>
          ))}
        </ul>
      </nav>

      <div className="border-t border-white/10 px-5 py-4 text-[11px] text-navy-400">
        SIGEC v0.1 — andamiaje
      </div>
    </aside>
  )
}
