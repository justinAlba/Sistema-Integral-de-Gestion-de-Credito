import { useId } from 'react'
import type { SelectHTMLAttributes } from 'react'

interface SelectProps extends SelectHTMLAttributes<HTMLSelectElement> {
  label?: string
  error?: string
}

/** Select con el mismo look & feel que Input (label, error). */
export function Select({ label, error, id, className = '', children, ...rest }: SelectProps) {
  const generatedId = useId()
  const selectId = id ?? generatedId

  return (
    <div className="flex flex-col gap-1">
      {label && (
        <label
          htmlFor={selectId}
          className="text-sm font-medium text-navy-900 dark:text-gray-200"
        >
          {label}
        </label>
      )}
      <select
        id={selectId}
        aria-invalid={Boolean(error)}
        className={`rounded-md border px-3 py-2 text-sm text-navy-950 outline-none transition-colors focus:border-navy-600 focus:ring-1 focus:ring-navy-600 disabled:cursor-not-allowed disabled:bg-navy-50 dark:bg-gray-900 dark:text-gray-100 dark:disabled:bg-gray-800 ${
          error
            ? 'border-red-600 focus:border-red-600 focus:ring-red-600'
            : 'border-navy-100 dark:border-gray-700'
        } ${className}`}
        {...rest}
      >
        {children}
      </select>
      {error && <span className="text-xs text-red-700 dark:text-red-400">{error}</span>}
    </div>
  )
}
