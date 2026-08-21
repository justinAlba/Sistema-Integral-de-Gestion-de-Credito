import type { ReactNode } from 'react'
import { X } from 'lucide-react'

interface ModalProps {
  title: string
  onClose: () => void
  children: ReactNode
  /**
   * Ancho máximo del modal. `md` (default) es el angosto original; `lg`/`xl` para formularios
   * más densos; `2xl`/`4xl` para formularios extensos de varias secciones (ej. expediente de
   * Cliente) que antes vivían en una pantalla completa.
   */
  size?: 'md' | 'lg' | 'xl' | '2xl' | '4xl'
}

const ANCHOS: Record<NonNullable<ModalProps['size']>, string> = {
  md: 'max-w-md',
  lg: 'max-w-lg',
  xl: 'max-w-xl',
  '2xl': 'max-w-2xl',
  '4xl': 'max-w-4xl',
}

/**
 * Modal centrado con fondo oscurecido. Cierra con el botón, clic afuera o Escape.
 * El cuerpo hace scroll internamente si el contenido no cabe en el alto de la ventana —
 * el encabezado (título + cerrar) queda siempre visible.
 */
export function Modal({ title, onClose, children, size = 'md' }: ModalProps) {
  return (
    <div
      className="fixed inset-0 z-50 flex items-center justify-center bg-navy-950/40 p-4 dark:bg-black/60"
      onClick={onClose}
      onKeyDown={(e) => e.key === 'Escape' && onClose()}
      role="presentation"
    >
      <div
        className={`flex max-h-[90vh] w-full ${ANCHOS[size]} flex-col rounded-lg bg-white shadow-xl dark:bg-gray-800`}
        role="dialog"
        aria-modal="true"
        aria-label={title}
        onClick={(e) => e.stopPropagation()}
      >
        <div className="flex shrink-0 items-center justify-between border-b border-navy-100 px-5 py-3 dark:border-gray-700">
          <h2 className="text-base font-semibold text-navy-950 dark:text-gray-50">{title}</h2>
          <button
            type="button"
            onClick={onClose}
            className="text-navy-500 hover:text-navy-800 dark:text-gray-400 dark:hover:text-gray-200"
            aria-label="Cerrar"
          >
            <X size={18} />
          </button>
        </div>
        <div className="overflow-y-auto px-5 py-4">{children}</div>
      </div>
    </div>
  )
}
