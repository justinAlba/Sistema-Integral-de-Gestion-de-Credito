import { Link } from 'react-router'
import { Banknote, ReceiptText } from 'lucide-react'
import { Card } from '../../components/ui'
import type { LucideIcon } from 'lucide-react'

interface ReporteDisponible {
  titulo: string
  descripcion: string
  icon: LucideIcon
  path: string
}

/** Todo lo que sea reporte (histórico, agregados, exportables) vive acá,
 * sin importar de qué módulo operativo salen los datos — mismo principio que
 * ya se usó para sacar el histórico de Desembolsos de su módulo. */
const reportes: ReporteDisponible[] = [
  {
    titulo: 'Histórico de desembolsos',
    descripcion: 'Todos los préstamos ya desembolsados, con fecha y estado.',
    icon: Banknote,
    path: '/reporteria/desembolsos',
  },
  {
    titulo: 'Histórico de actividades',
    descripcion: 'Cobros, notas de débito/crédito y abonos, de todos los préstamos.',
    icon: ReceiptText,
    path: '/reporteria/actividades',
  },
]

export function ReporteriaPage() {
  return (
    <div className="flex flex-col gap-4">
      <div>
        <h1 className="text-xl font-semibold text-navy-950 dark:text-gray-50">Reportería</h1>
      </div>

      <div className="grid grid-cols-1 gap-4 sm:grid-cols-2 lg:grid-cols-3">
        {reportes.map((reporte) => {
          const Icon = reporte.icon
          return (
            <Link
              key={reporte.titulo}
              to={reporte.path}
              className="block h-full rounded-lg outline-none transition-transform hover:-translate-y-0.5 focus-visible:ring-2 focus-visible:ring-navy-600"
            >
              <Card className="h-full">
                <div className="flex h-full flex-col gap-3">
                  <span className="flex h-10 w-10 items-center justify-center rounded-full bg-navy-50 text-navy-700 dark:bg-gray-800 dark:text-gray-300">
                    <Icon size={18} strokeWidth={1.75} />
                  </span>
                  <div>
                    <p className="text-sm font-medium text-navy-900 dark:text-gray-100">{reporte.titulo}</p>
                    <p className="mt-1 text-sm text-navy-500 dark:text-gray-400">{reporte.descripcion}</p>
                  </div>
                </div>
              </Card>
            </Link>
          )
        })}
      </div>
    </div>
  )
}
