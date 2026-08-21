import type { ReactNode } from 'react'

interface CardProps {
  title?: string
  actions?: ReactNode
  children: ReactNode
  className?: string
}

/**
 * Contenedor base para agrupar contenido (formularios, tablas, resúmenes).
 * `title`/`actions` renderizan un encabezado opcional dentro de la tarjeta.
 */
export function Card({ title, actions, children, className = '' }: CardProps) {
  return (
    <div
      className={`rounded-lg border border-navy-100 bg-white shadow-sm dark:border-gray-700 dark:bg-gray-800 ${className}`}
    >
      {(title || actions) && (
        <div className="flex items-center justify-between border-b border-navy-100 px-5 py-3 dark:border-gray-700">
          {title && (
            <h2 className="text-sm font-semibold text-navy-900 dark:text-gray-100">
              {title}
            </h2>
          )}
          {actions && <div className="flex items-center gap-2">{actions}</div>}
        </div>
      )}
      <div className="p-5">{children}</div>
    </div>
  )
}
