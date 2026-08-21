import { useEffect, useState } from 'react'
import { Check, Search, X } from 'lucide-react'
import { Input } from './ui'
import { useClientes } from '../hooks/useClientes'

export interface ClienteSeleccionado {
  clienteId: string
  clienteNombre: string
  clienteDocumento: string
}

interface ClienteSelectorProps {
  value: ClienteSeleccionado | null
  onChange: (cliente: ClienteSeleccionado) => void
  error?: string
}

/**
 * Buscador de cliente conectado a la API REAL de Clientes (SIGEC.API) —
 * a diferencia de Solicitudes/Préstamos, Clientes ya tiene backend.
 */
export function ClienteSelector({ value, onChange, error }: ClienteSelectorProps) {
  const [termino, setTermino] = useState('')
  const [busqueda, setBusqueda] = useState('')

  useEffect(() => {
    const timeout = setTimeout(() => setBusqueda(termino), 300)
    return () => clearTimeout(timeout)
  }, [termino])

  const { data, isLoading, isError } = useClientes({
    busqueda: busqueda || undefined,
    pageSize: 5,
  })

  if (value) {
    return (
      <div className="flex flex-col gap-1">
        <span className="text-sm font-medium text-navy-900 dark:text-gray-200">Cliente</span>
        <div className="flex items-center justify-between rounded-md border border-navy-100 bg-navy-50 px-3 py-2 dark:border-gray-700 dark:bg-gray-900">
          <div className="flex items-center gap-2 text-sm">
            <Check size={16} className="text-green-700 dark:text-green-400" />
            <span className="font-medium text-navy-900 dark:text-gray-100">
              {value.clienteNombre}
            </span>
            <span className="text-navy-500 dark:text-gray-400">{value.clienteDocumento}</span>
          </div>
          <button
            type="button"
            onClick={() => {
              setTermino('')
              onChange({ clienteId: '', clienteNombre: '', clienteDocumento: '' })
            }}
            className="rounded p-1 text-navy-500 hover:bg-navy-100 dark:text-gray-400 dark:hover:bg-gray-700"
            aria-label="Cambiar cliente"
          >
            <X size={14} />
          </button>
        </div>
      </div>
    )
  }

  return (
    <div className="relative flex flex-col gap-1">
      <Input
        label="Cliente"
        placeholder="Buscar por nombre, apellido o documento…"
        value={termino}
        onChange={(e) => setTermino(e.target.value)}
        error={error}
      />
      {termino && (
        <div className="absolute top-full z-10 mt-1 w-full rounded-md border border-navy-100 bg-white shadow-md dark:border-gray-700 dark:bg-gray-800">
          {isLoading ? (
            <p className="px-3 py-2 text-sm text-navy-500 dark:text-gray-400">Buscando…</p>
          ) : isError ? (
            <p className="px-3 py-2 text-sm text-red-700 dark:text-red-400">
              No se pudo buscar clientes.
            </p>
          ) : data && data.items.length > 0 ? (
            <ul className="max-h-56 overflow-y-auto py-1">
              {data.items.map((cliente) => (
                <li key={cliente.id}>
                  <button
                    type="button"
                    onClick={() => {
                      onChange({
                        clienteId: cliente.id,
                        clienteNombre: cliente.nombreCompleto,
                        clienteDocumento: cliente.numeroDocumento,
                      })
                      setTermino('')
                    }}
                    className="flex w-full items-center justify-between px-3 py-2 text-left text-sm hover:bg-navy-50 dark:hover:bg-gray-700"
                  >
                    <span className="font-medium text-navy-900 dark:text-gray-100">
                      {cliente.nombreCompleto}
                    </span>
                    <span className="text-navy-500 dark:text-gray-400">
                      {cliente.numeroDocumento}
                    </span>
                  </button>
                </li>
              ))}
            </ul>
          ) : (
            <p className="flex items-center gap-2 px-3 py-2 text-sm text-navy-500 dark:text-gray-400">
              <Search size={14} />
              Sin resultados. Verifica que el cliente exista en el módulo Clientes.
            </p>
          )}
        </div>
      )}
    </div>
  )
}
