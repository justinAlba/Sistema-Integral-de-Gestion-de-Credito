import type { ReactNode } from 'react'

/**
 * `success | warning | danger` mapean a las bandas de riesgo (bajo/medio/alto)
 * y también sirven para estados generales (p. ej. Cliente Activo/Vetado).
 * `neutral` e `info` son para estados sin connotación de riesgo.
 * Estos son los ÚNICOS lugares del sistema donde deben aparecer verde/ámbar/rojo.
 */
export type BadgeVariant = 'success' | 'warning' | 'danger' | 'neutral' | 'info'

interface BadgeProps {
  variant?: BadgeVariant
  children: ReactNode
  className?: string
}

const variantClasses: Record<BadgeVariant, string> = {
  success:
    'bg-green-100 text-green-800 dark:bg-green-900/40 dark:text-green-400',
  warning:
    'bg-amber-100 text-amber-800 dark:bg-amber-900/40 dark:text-amber-400',
  danger: 'bg-red-100 text-red-800 dark:bg-red-900/40 dark:text-red-400',
  neutral:
    'bg-navy-100 text-navy-800 dark:bg-gray-700 dark:text-gray-300',
  info: 'bg-blue-100 text-blue-800 dark:bg-blue-900/40 dark:text-blue-400',
}

export function Badge({ variant = 'neutral', children, className = '' }: BadgeProps) {
  return (
    <span
      className={`inline-flex items-center rounded-full px-2.5 py-0.5 text-xs font-medium ${variantClasses[variant]} ${className}`}
    >
      {children}
    </span>
  )
}
