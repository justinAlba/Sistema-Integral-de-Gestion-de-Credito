import { Construction } from 'lucide-react'
import { Card } from '../components/ui'

interface ModulePlaceholderProps {
  title: string
}

/**
 * Placeholder visual para módulos aún no implementados. Se reemplaza por la
 * pantalla real de cada módulo conforme se construye (ver orden de módulos).
 */
export function ModulePlaceholder({ title }: ModulePlaceholderProps) {
  return (
    <div className="flex flex-col gap-4">
      <div>
        <h1 className="text-xl font-semibold text-navy-950 dark:text-gray-50">
          {title}
        </h1>
      </div>

      <Card>
        <div className="flex flex-col items-center py-10">
          <span className="flex h-12 w-12 items-center justify-center rounded-full bg-navy-50 text-navy-600 dark:bg-gray-700 dark:text-gray-300">
            <Construction size={22} strokeWidth={1.75} />
          </span>
        </div>
      </Card>
    </div>
  )
}
