import { Link } from 'react-router'
import { Banknote, ChevronRight, ClipboardCheck, FileText, Landmark, Receipt, Users } from 'lucide-react'
import type { LucideIcon } from 'lucide-react'
import { Card } from '../components/ui'
import type { BadgeVariant } from '../components/ui'
import { useClientes } from '../hooks/useClientes'
import { useSolicitudes } from '../hooks/useSolicitudes'
import { usePrestamos } from '../hooks/usePrestamos'
import { EstadoCliente, estadoClienteBadgeVariant, estadoClienteLabels } from '../types/cliente'
import { EstadoSolicitud, estadoSolicitudBadgeVariant, estadoSolicitudLabels } from '../types/solicitud'
import { estadoPrestamoBadgeVariant, estadoPrestamoLabels } from '../services/prestamosService'

// Mismo mapeo semántico que BadgeVariant, pero como punto + texto en vez de píldora — la píldora
// pedía demasiado ancho para una fila de tarjetas apretadas una junto a otra.
const puntoVariante: Record<BadgeVariant, string> = {
  success: 'bg-green-500',
  warning: 'bg-amber-500',
  danger: 'bg-red-500',
  neutral: 'bg-navy-400 dark:bg-gray-500',
  info: 'bg-blue-500',
}
const textoVariante: Record<BadgeVariant, string> = {
  success: 'text-green-700 dark:text-green-400',
  warning: 'text-amber-700 dark:text-amber-400',
  danger: 'text-red-700 dark:text-red-400',
  neutral: 'text-navy-600 dark:text-gray-400',
  info: 'text-blue-700 dark:text-blue-400',
}

function StatCard({ label, value, variant }: { label: string; value: number | string; variant: BadgeVariant }) {
  return (
    // w-40 shrink-0 en un contenedor flex-wrap (no grid): la tarjeta mantiene un tamaño fijo de
    // "número + etiqueta" y varias se acomodan lado a lado, en vez de que cada una se estire a
    // lo que sobre de una columna de grid — que es lo que se veía enorme y vacío antes.
    <Card className="w-40 shrink-0">
      {/* -m-5 p-3.5 cancela el padding p-5 fijo de Card para el tamaño compacto de esta tarjeta
       * (mismo truco que ya usa AdministracionPage con -m-5). */}
      <div className="-m-5 flex flex-col gap-2 p-3.5">
        <span className={`h-2 w-2 rounded-full ${puntoVariante[variant]}`} />
        <p className="text-2xl font-bold text-navy-950 dark:text-gray-50">{value}</p>
        <p className={`text-[11px] font-semibold uppercase leading-tight tracking-wide ${textoVariante[variant]}`}>
          {label}
        </p>
      </div>
    </Card>
  )
}

interface AccesoRapido {
  titulo: string
  descripcion: string
  icon: LucideIcon
  path: string
}

const accesosRapidos: AccesoRapido[] = [
  { titulo: 'Clientes', descripcion: 'Expediente KYC, actividad económica y patrimonio.', icon: Users, path: '/clientes' },
  { titulo: 'Solicitudes', descripcion: 'Alta de solicitud y seguimiento del flujo completo.', icon: FileText, path: '/solicitudes' },
  { titulo: 'Evaluaciones', descripcion: 'Buró, capacidad de pago, scoring y recomendación.', icon: ClipboardCheck, path: '/evaluaciones' },
  { titulo: 'Préstamos', descripcion: 'Tabla de amortización y estado de cuenta por préstamo.', icon: Landmark, path: '/prestamos' },
  { titulo: 'Desembolsos', descripcion: 'Solicitudes aceptadas, pendientes de garantía y desembolso.', icon: Banknote, path: '/desembolsos' },
  { titulo: 'Pagos y Cobranza', descripcion: 'Cola de cobranza y registro de actividades por préstamo.', icon: Receipt, path: '/pagos-cobranza' },
]

export function DashboardPage() {
  // pageSize:1 en cada una — solo interesa `totalCount`, no el listado.
  const conteosClientes = [
    { estado: EstadoCliente.Activo, query: useClientes({ estado: EstadoCliente.Activo, pageSize: 1 }) },
    { estado: EstadoCliente.Inactivo, query: useClientes({ estado: EstadoCliente.Inactivo, pageSize: 1 }) },
    { estado: EstadoCliente.Vetado, query: useClientes({ estado: EstadoCliente.Vetado, pageSize: 1 }) },
  ]

  // Hooks llamados directamente (no en un .map) para respetar rules-of-hooks.
  const conteosSolicitudes = [
    { estado: EstadoSolicitud.EnProceso, query: useSolicitudes({ estado: EstadoSolicitud.EnProceso, pageSize: 1 }) },
    { estado: EstadoSolicitud.Analisis, query: useSolicitudes({ estado: EstadoSolicitud.Analisis, pageSize: 1 }) },
    { estado: EstadoSolicitud.Aceptada, query: useSolicitudes({ estado: EstadoSolicitud.Aceptada, pageSize: 1 }) },
    { estado: EstadoSolicitud.Rechazada, query: useSolicitudes({ estado: EstadoSolicitud.Rechazada, pageSize: 1 }) },
  ]

  // usePrestamos() ahora pagina (docs/PLAN-Paginacion-Listados.md) — mismo truco pageSize:1 que
  // Clientes/Solicitudes arriba, ya no se cuenta sobre el array completo.
  const conteosPrestamos = [
    { estado: 'Vigente' as const, query: usePrestamos({ estado: 'Vigente', pageSize: 1 }) },
    { estado: 'Atrasado' as const, query: usePrestamos({ estado: 'Atrasado', pageSize: 1 }) },
    { estado: 'Cancelado' as const, query: usePrestamos({ estado: 'Cancelado', pageSize: 1 }) },
    { estado: 'Castigado' as const, query: usePrestamos({ estado: 'Castigado', pageSize: 1 }) },
  ]

  return (
    <div className="flex flex-col gap-6">
      <div>
        <h1 className="text-xl font-semibold text-navy-950 dark:text-gray-50">Dashboard</h1>
      </div>

      <div>
        <h2 className="mb-3 text-xs font-semibold uppercase tracking-wide text-navy-400 dark:text-gray-500">
          Accesos rápidos
        </h2>
        <div className="grid grid-cols-1 gap-4 sm:grid-cols-2 lg:grid-cols-3 xl:grid-cols-6">
          {accesosRapidos.map(({ titulo, descripcion, icon: Icon, path }) => (
            <Link key={path} to={path} className="group">
              <Card className="h-full transition-colors group-hover:border-navy-300 dark:group-hover:border-gray-600">
                <div className="flex flex-col gap-3">
                  <div className="flex items-center justify-between">
                    <span className="flex h-9 w-9 items-center justify-center rounded-md bg-navy-50 text-navy-700 dark:bg-gray-800 dark:text-gray-300">
                      <Icon size={17} strokeWidth={1.75} />
                    </span>
                    <ChevronRight size={16} className="text-navy-300 transition-transform group-hover:translate-x-0.5 dark:text-gray-600" />
                  </div>
                  <div>
                    <p className="text-sm font-semibold text-navy-950 dark:text-gray-50">{titulo}</p>
                    <p className="mt-0.5 text-xs text-navy-500 dark:text-gray-400">{descripcion}</p>
                  </div>
                </div>
              </Card>
            </Link>
          ))}
        </div>
      </div>

      <div>
        <h2 className="mb-3 text-xs font-semibold uppercase tracking-wide text-navy-400 dark:text-gray-500">
          Clientes por estado
        </h2>
        <div className="flex flex-wrap gap-3">
          {conteosClientes.map(({ estado, query }) => (
            <StatCard
              key={estado}
              label={estadoClienteLabels[estado]}
              value={query.isLoading ? '—' : query.isError ? '⚠' : (query.data?.totalCount ?? 0)}
              variant={estadoClienteBadgeVariant[estado]}
            />
          ))}
        </div>
      </div>

      <div>
        <h2 className="mb-3 text-xs font-semibold uppercase tracking-wide text-navy-400 dark:text-gray-500">
          Solicitudes en proceso de evaluación
        </h2>
        <div className="flex flex-wrap gap-3">
          {conteosSolicitudes.map(({ estado, query }) => (
            <StatCard
              key={estado}
              label={estadoSolicitudLabels[estado]}
              value={query.isLoading ? '—' : query.isError ? '⚠' : (query.data?.totalCount ?? 0)}
              variant={estadoSolicitudBadgeVariant[estado]}
            />
          ))}
        </div>
      </div>

      <div>
        <h2 className="mb-3 text-xs font-semibold uppercase tracking-wide text-navy-400 dark:text-gray-500">
          Préstamos por estado
        </h2>
        <div className="flex flex-wrap gap-3">
          {conteosPrestamos.map(({ estado, query }) => (
            <StatCard
              key={estado}
              label={estadoPrestamoLabels[estado]}
              value={query.isLoading ? '—' : query.isError ? '⚠' : (query.data?.totalCount ?? 0)}
              variant={estadoPrestamoBadgeVariant[estado]}
            />
          ))}
        </div>
      </div>
    </div>
  )
}
