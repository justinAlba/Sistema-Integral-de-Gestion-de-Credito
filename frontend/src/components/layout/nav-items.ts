import {
  LayoutDashboard,
  Users,
  FileText,
  ClipboardCheck,
  Landmark,
  Banknote,
  Receipt,
  RefreshCw,
  Package,
  BarChart3,
  ShieldCheck,
  Search,
  type LucideIcon,
} from 'lucide-react'

export interface NavItem {
  label: string
  path: string
  icon: LucideIcon
}

/**
 * Módulos del sistema, en el orden en que aparecen en el sidebar.
 * El orden de construcción real (backend + frontend) está definido aparte;
 * este orden es de navegación, no de prioridad de desarrollo.
 */
export const navItems: NavItem[] = [
  { label: 'Dashboard', path: '/', icon: LayoutDashboard },
  { label: 'Clientes', path: '/clientes', icon: Users },
  { label: 'Solicitudes', path: '/solicitudes', icon: FileText },
  { label: 'Evaluaciones', path: '/evaluaciones', icon: ClipboardCheck },
  { label: 'Préstamos', path: '/prestamos', icon: Landmark },
  { label: 'Desembolsos', path: '/desembolsos', icon: Banknote },
  { label: 'Pagos y Cobranza', path: '/pagos-cobranza', icon: Receipt },
  { label: 'Renegociación', path: '/renegociacion', icon: RefreshCw },
  { label: 'Consultas Externas', path: '/consultas-externas', icon: Search },
  { label: 'Productos', path: '/productos', icon: Package },
  { label: 'Reportería', path: '/reporteria', icon: BarChart3 },
  { label: 'Administración', path: '/administracion', icon: ShieldCheck },
]
