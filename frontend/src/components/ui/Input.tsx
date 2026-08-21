import { useId } from 'react'
import type { InputHTMLAttributes } from 'react'

interface InputProps extends InputHTMLAttributes<HTMLInputElement> {
  label?: string
  error?: string
  helperText?: string
}

/**
 * Input de formulario con label, texto de ayuda y estado de error.
 */
export function Input({
  label,
  error,
  helperText,
  id,
  className = '',
  ...rest
}: InputProps) {
  const generatedId = useId()
  const inputId = id ?? generatedId

  return (
    <div className="flex flex-col gap-1">
      {label && (
        <label
          htmlFor={inputId}
          className="text-sm font-medium text-navy-900 dark:text-gray-200"
        >
          {label}
        </label>
      )}
      <input
        id={inputId}
        aria-invalid={Boolean(error)}
        className={`rounded-md border px-3 py-2 text-sm text-navy-950 outline-none transition-colors focus:border-navy-600 focus:ring-1 focus:ring-navy-600 disabled:cursor-not-allowed disabled:bg-navy-50 dark:text-gray-100 dark:bg-gray-900 dark:disabled:bg-gray-800 ${
          error
            ? 'border-red-600 focus:border-red-600 focus:ring-red-600'
            : 'border-navy-100 dark:border-gray-700'
        } ${className}`}
        {...rest}
      />
      {error ? (
        <span className="text-xs text-red-700 dark:text-red-400">{error}</span>
      ) : helperText ? (
        <span className="text-xs text-navy-500 dark:text-gray-400">
          {helperText}
        </span>
      ) : null}
    </div>
  )
}
