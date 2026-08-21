import type { ReactNode } from 'react'

export interface TableColumn<T> {
  header: string
  accessor: (row: T) => ReactNode
  className?: string
}

interface TableProps<T> {
  columns: TableColumn<T>[]
  data: T[]
  keyField: (row: T) => string | number
  emptyMessage?: string
}

/**
 * Tabla genérica reutilizable. Cada módulo define sus columnas (`accessor`
 * decide qué renderizar por celda) sin duplicar el markup/estilos de tabla.
 */
export function Table<T>({
  columns,
  data,
  keyField,
  emptyMessage = 'Sin registros para mostrar.',
}: TableProps<T>) {
  return (
    <div className="overflow-x-auto rounded-md border border-navy-100 dark:border-gray-700">
      <table className="min-w-full divide-y divide-navy-100 text-base dark:divide-gray-700">
        <thead className="bg-navy-50 dark:bg-gray-900">
          <tr>
            {columns.map((column) => (
              <th
                key={column.header}
                scope="col"
                className={`px-4 py-3 text-left font-semibold text-navy-900 dark:text-gray-200 ${column.className ?? ''}`}
              >
                {column.header}
              </th>
            ))}
          </tr>
        </thead>
        <tbody className="divide-y divide-navy-100 bg-white dark:divide-gray-700 dark:bg-gray-800">
          {data.length === 0 ? (
            <tr>
              <td
                colSpan={columns.length}
                className="px-4 py-6 text-center text-navy-500 dark:text-gray-400"
              >
                {emptyMessage}
              </td>
            </tr>
          ) : (
            data.map((row) => (
              <tr
                key={keyField(row)}
                className="hover:bg-navy-50/60 dark:hover:bg-gray-700/40"
              >
                {columns.map((column) => (
                  <td
                    key={column.header}
                    className={`px-4 py-3 text-navy-900 dark:text-gray-200 ${column.className ?? ''}`}
                  >
                    {column.accessor(row)}
                  </td>
                ))}
              </tr>
            ))
          )}
        </tbody>
      </table>
    </div>
  )
}
