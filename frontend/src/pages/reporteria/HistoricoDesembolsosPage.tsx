import { Link } from 'react-router'
import { ArrowLeft } from 'lucide-react'
import { Badge, Card, Table } from '../../components/ui'
import type { TableColumn } from '../../components/ui'
import { useDesembolsosHistorico } from '../../hooks/useDesembolsos'
import { estadoPrestamoBadgeVariant, estadoPrestamoLabels, type PrestamoResumen } from '../../services/prestamosService'

const formatoMoneda = new Intl.NumberFormat('es-DO', {
  style: 'currency',
  currency: 'DOP',
  minimumFractionDigits: 0,
})

/** Movida desde Desembolsos — Desembolsos solo maneja la cola de pendientes,
 * el histórico de lo ya ejecutado es un reporte. */
export function HistoricoDesembolsosPage() {
  const { data: historico, isLoading, isError } = useDesembolsosHistorico()

  const columns: TableColumn<PrestamoResumen>[] = [
    {
      header: 'No. Préstamo',
      accessor: (row) => (
        <Link to={`/prestamos/${row.id}`} className="font-medium text-navy-800 hover:underline dark:text-navy-400">
          {row.numeroPrestamo}
        </Link>
      ),
    },
    { header: 'Cliente', accessor: (row) => row.clienteNombre },
    { header: 'Monto desembolsado', accessor: (row) => formatoMoneda.format(row.montoDesembolsado) },
    { header: 'Fecha de desembolso', accessor: (row) => new Date(row.fechaDesembolso).toLocaleDateString('es-DO') },
    {
      header: 'Estado',
      accessor: (row) => <Badge variant={estadoPrestamoBadgeVariant[row.estado]}>{estadoPrestamoLabels[row.estado]}</Badge>,
    },
  ]

  return (
    <div className="flex flex-col gap-4">
      <div>
        <Link
          to="/reporteria"
          className="mb-1 inline-flex items-center gap-1 text-sm text-navy-500 hover:underline dark:text-gray-400"
        >
          <ArrowLeft size={14} />
          Volver a Reportería
        </Link>
        <h1 className="text-xl font-semibold text-navy-950 dark:text-gray-50">Histórico de desembolsos</h1>
      </div>

      <Card>
        {isError ? (
          <p className="py-6 text-center text-sm text-red-700 dark:text-red-400">
            No se pudo cargar el histórico de desembolsos.
          </p>
        ) : (
          <Table
            columns={columns}
            data={historico ?? []}
            keyField={(row) => row.id}
            emptyMessage={isLoading ? 'Cargando…' : 'Aún no se ha ejecutado ningún desembolso.'}
          />
        )}
      </Card>
    </div>
  )
}
