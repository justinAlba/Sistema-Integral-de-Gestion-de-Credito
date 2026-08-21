import type { ButtonHTMLAttributes, ReactNode } from 'react'

type ButtonVariant = 'primary' | 'secondary' | 'danger' | 'ghost'

interface ButtonProps extends ButtonHTMLAttributes<HTMLButtonElement> {
  variant?: ButtonVariant
  children: ReactNode
}

const variantClasses: Record<ButtonVariant, string> = {
  primary:
    'bg-navy-800 text-white hover:bg-navy-700 focus-visible:outline-navy-800 dark:bg-navy-600 dark:hover:bg-navy-500',
  secondary:
    'bg-white text-navy-900 border border-navy-100 hover:bg-navy-50 focus-visible:outline-navy-600 dark:bg-gray-800 dark:text-gray-100 dark:border-gray-700 dark:hover:bg-gray-700',
  danger:
    'bg-red-700 text-white hover:bg-red-800 focus-visible:outline-red-700 dark:bg-red-800 dark:hover:bg-red-700',
  ghost:
    'bg-transparent text-navy-800 hover:bg-navy-50 focus-visible:outline-navy-600 dark:text-gray-200 dark:hover:bg-gray-800',
}

/**
 * Botón base del sistema. Variantes: primary (acción principal), secondary
 * (acción alterna), danger (acciones destructivas) y ghost (baja jerarquía).
 */
export function Button({
  variant = 'primary',
  className = '',
  children,
  ...rest
}: ButtonProps) {
  return (
    <button
      className={`inline-flex items-center justify-center gap-2 rounded-md px-4 py-2 text-sm font-medium transition-colors focus-visible:outline focus-visible:outline-2 focus-visible:outline-offset-2 disabled:cursor-not-allowed disabled:opacity-50 ${variantClasses[variant]} ${className}`}
      {...rest}
    >
      {children}
    </button>
  )
}
