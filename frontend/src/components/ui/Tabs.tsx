import { useState } from 'react'
import type { ReactNode } from 'react'

export interface TabItem {
  id: string
  label: string
  icon?: ReactNode
  content: ReactNode
}

interface TabsProps {
  tabs: TabItem[]
  /** Tab activo por defecto — si se omite, es el primero de la lista. Ignorado si `value` viene dado. */
  defaultTab?: string
  /** Modo controlado: si se pasan `value`+`onChange`, el padre decide el tab activo (ej. para
   * saltar a la pestaña con errores de validación al fallar el submit de un formulario). */
  value?: string
  onChange?: (id: string) => void
  /** Clase(s) para el área de contenido — típicamente un `min-h-[…]` que reserva el alto de la
   * pestaña más larga, para que el contenedor (ej. un modal) no salte de tamaño al cambiar entre
   * pestañas con distinta cantidad de campos. Sin esto, cada pestaña se ajusta a su propio alto. */
  contentClassName?: string
}

/** Tabs simples (sin URL/routing) — para agrupar contenido relacionado dentro de una misma
 * página/modal sin recargar. Sin `value`/`onChange` maneja su propio estado; con ellos, el padre
 * controla qué tab está activo. */
export function Tabs({ tabs, defaultTab, value, onChange, contentClassName = '' }: TabsProps) {
  const [activoInterno, setActivoInterno] = useState(defaultTab ?? tabs[0]?.id)
  const activo = value ?? activoInterno
  const tabActivo = tabs.find((t) => t.id === activo) ?? tabs[0]

  function seleccionar(id: string) {
    if (onChange) onChange(id)
    else setActivoInterno(id)
  }

  return (
    <div>
      <div role="tablist" className="flex gap-1 border-b border-navy-100 dark:border-gray-700">
        {tabs.map((tab) => (
          <button
            key={tab.id}
            type="button"
            role="tab"
            aria-selected={tab.id === tabActivo?.id}
            onClick={() => seleccionar(tab.id)}
            className={`flex items-center gap-1.5 border-b-2 px-3 py-2 text-sm font-medium transition-colors -mb-px ${
              tab.id === tabActivo?.id
                ? 'border-navy-800 text-navy-900 dark:border-navy-400 dark:text-gray-100'
                : 'border-transparent text-navy-500 hover:text-navy-800 dark:text-gray-400 dark:hover:text-gray-200'
            }`}
          >
            {tab.icon}
            {tab.label}
          </button>
        ))}
      </div>
      <div className={`pt-4 ${contentClassName}`}>{tabActivo?.content}</div>
    </div>
  )
}
