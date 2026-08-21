import { Outlet, useLocation } from 'react-router'
import { Sidebar } from './Sidebar'
import { Header } from './Header'

/**
 * Cascarón de 3 zonas que envuelve todos los módulos: sidebar fijo,
 * header superior y área de contenido central (Outlet de React Router).
 */
export function AppLayout() {
  // El Dashboard queda ancho por ahora (accesos rápidos + varias filas de tarjetas
  // ya usan el espacio bien); el resto de los módulos se ve "vacío" en monitores
  // anchos si el contenido se estira borde a borde (tablas de pocas columnas
  // separadas por huecos enormes — ver Préstamos) así que se contienen y centran.
  const esDashboard = useLocation().pathname === '/'

  return (
    <div className="flex h-screen bg-navy-50 dark:bg-gray-900">
      <Sidebar />
      <div className="flex min-w-0 flex-1 flex-col">
        <Header />
        <main className="flex-1 overflow-y-auto p-6">
          {esDashboard ? (
            <Outlet />
          ) : (
            <div className="mx-auto max-w-[1280px]">
              <Outlet />
            </div>
          )}
        </main>
      </div>
    </div>
  )
}
