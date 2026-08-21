import { Link } from 'react-router'
import {
  Ban, ChevronRight, Compass, Construction, Gauge, Landmark, ShieldCheck, ShieldPlus, SlidersHorizontal, Users,
} from 'lucide-react'
import { Card } from '../components/ui'
import type { LucideIcon } from 'lucide-react'

interface SeccionAdmin {
  titulo: string
  descripcion: string
  icon: LucideIcon
  path?: string
}

interface GrupoAdmin {
  titulo: string
  secciones: SeccionAdmin[]
}

/**
 * Administración segmentada por módulo de negocio (no una parrilla plana): cada `Card` de grupo
 * es su propio bloque visual — crédito/scoring, productos, seguridad — con filas compactas en vez
 * de tarjetas grandes, para que la pantalla no se sienta abultada al ir agregando mantenimientos.
 */
const grupos: GrupoAdmin[] = [
  {
    titulo: 'Crédito y scoring',
    secciones: [
      {
        titulo: 'Política de crédito',
        descripcion: 'Topes de endeudamiento, capacidad residual y umbral de aprobación.',
        icon: SlidersHorizontal,
        path: '/administracion/politica-credito',
      },
      {
        titulo: 'Modelo de scoring',
        descripcion: 'Variables, pesos, tramos y bandas de riesgo del motor de capacidad de pago.',
        icon: Gauge,
        path: '/administracion/scoring',
      },
      {
        titulo: 'Razones de rechazo',
        descripcion: 'Catálogo configurable de motivos para rechazar una solicitud.',
        icon: Ban,
        path: '/administracion/razones-rechazo',
      },
      {
        titulo: 'Destinos de crédito',
        descripcion: 'Finalidades del préstamo: puntaje del indicador Finalidad y factor de capacidad.',
        icon: Compass,
        path: '/administracion/destinos-credito',
      },
    ],
  },
  {
    titulo: 'Productos',
    secciones: [
      {
        titulo: 'Productos de crédito',
        descripcion: 'Clasificaciones de préstamo: monto, plazo, tasa e interés por defecto.',
        icon: Landmark,
        path: '/productos',
      },
      {
        titulo: 'Cargos y seguros',
        descripcion: 'Mantenimiento de porcentaje por empresa proveedora, calculado sobre el capital.',
        icon: ShieldPlus,
        path: '/administracion/cargos-seguros',
      },
    ],
  },
  {
    titulo: 'Seguridad',
    secciones: [
      {
        titulo: 'Usuarios',
        descripcion: 'Alta, activación, reseteo de contraseña y roles asignados por usuario.',
        icon: Users,
        path: '/administracion/usuarios',
      },
      {
        titulo: 'Roles y permisos',
        descripcion: 'Alta de roles operativos y la matriz de qué permiso tiene cada uno.',
        icon: ShieldCheck,
        path: '/administracion/roles',
      },
      {
        titulo: 'Auditoría',
        descripcion: 'Bitácora de acciones — módulo transversal del sistema.',
        icon: ShieldCheck,
      },
    ],
  },
]

export function AdministracionPage() {
  return (
    <div className="flex flex-col gap-5">
      <div>
        <h1 className="text-xl font-semibold text-navy-950 dark:text-gray-50">Administración</h1>
        <p className="text-sm text-navy-500 dark:text-gray-400">Configuración del sistema, agrupada por módulo.</p>
      </div>

      <div className="grid grid-cols-1 gap-5 lg:grid-cols-3">
        {grupos.map((grupo) => (
          <Card key={grupo.titulo} title={grupo.titulo} className="h-fit overflow-hidden">
            <div className="-m-5 flex flex-col divide-y divide-navy-100 dark:divide-gray-700">
              {grupo.secciones.map((seccion) => {
                const Icon = seccion.icon
                const fila = (
                  <div className="flex items-center gap-3 px-4 py-3 transition-colors hover:bg-navy-50/60 dark:hover:bg-gray-800/60">
                    <span className="flex h-8 w-8 shrink-0 items-center justify-center rounded-md bg-navy-50 text-navy-700 dark:bg-gray-800 dark:text-gray-300">
                      <Icon size={15} strokeWidth={1.75} />
                    </span>
                    <div className="min-w-0 flex-1">
                      <p className="text-sm font-medium text-navy-900 dark:text-gray-100">{seccion.titulo}</p>
                      <p className="truncate text-xs text-navy-500 dark:text-gray-400">{seccion.descripcion}</p>
                    </div>
                    {seccion.path ? (
                      <ChevronRight size={15} className="shrink-0 text-navy-300 dark:text-gray-600" />
                    ) : (
                      <span className="flex shrink-0 items-center gap-1 rounded-full bg-navy-50 px-2 py-0.5 text-[10px] font-medium text-navy-500 dark:bg-gray-800 dark:text-gray-400">
                        <Construction size={10} />
                        Pronto
                      </span>
                    )}
                  </div>
                )
                return seccion.path ? (
                  <Link key={seccion.titulo} to={seccion.path} className="outline-none focus-visible:bg-navy-50 dark:focus-visible:bg-gray-800">
                    {fila}
                  </Link>
                ) : (
                  <div key={seccion.titulo} className="cursor-not-allowed opacity-70">
                    {fila}
                  </div>
                )
              })}
            </div>
          </Card>
        ))}
      </div>
    </div>
  )
}
