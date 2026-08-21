import { Link } from 'react-router'
import { ArrowRight } from 'lucide-react'
import { Button, Card, Table } from '../../components/ui'
import type { TableColumn } from '../../components/ui'
import { useSolicitudes } from '../../hooks/useSolicitudes'
import { EstadoSolicitud } from '../../types/solicitud'
import type { SolicitudListItem } from '../../types/solicitud'

const formatoMoneda = new Intl.NumberFormat('es-DO', {
  style: 'currency',
  currency: 'DOP',
  minimumFractionDigits: 0,
})

/**
 * Cola de desembolso — solicitudes ya `Aceptada`, pendientes de garantía y desembolso
 * (Fase 12: conectado a la API real). El desembolso en sí ya no es un formulario aparte con
 * 19 campos: se ejecuta desde el detalle de la solicitud, etapa 8-9 del flujo real.
 */
export function DesembolsosListPage() {
  // pageSize alto a propósito: esta cola todavía no tiene su propia paginación (fuera de
  // alcance por ahora, ver docs/PLAN-Paginacion-Listados.md) — mantiene el comportamiento
  // previo (traía hasta 100 por el default del backend) ahora que SolicitudesListPage sí pagina de a 10.
  const { data, isLoading } = useSolicitudes({ estado: EstadoSolicitud.Aceptada, pageSize: 100 })

  const columnas: TableColumn<SolicitudListItem>[] = [
    { header: 'No. Solicitud', accessor: (row) => row.numeroSolicitud },
    { header: 'Cliente', accessor: (row) => row.clienteNombreCompleto },
    {
      header: 'Monto',
      accessor: (row) => (row.montoSolicitado != null ? formatoMoneda.format(row.montoSolicitado) : '—'),
    },
    {
      header: '',
      accessor: (row) => (
        <Link to={`/solicitudes/${row.id}`}>
          <Button variant="primary" className="px-3 py-1.5 text-xs">
            Ir a garantía / desembolso
            <ArrowRight size={14} />
          </Button>
        </Link>
      ),
    },
  ]

  return (
    <div className="flex flex-col gap-4">
      <h1 className="text-xl font-semibold text-navy-950 dark:text-gray-50">Desembolsos pendientes</h1>
      <Card>
        <Table
          columns={columnas}
          data={data?.items ?? []}
          keyField={(row) => row.id}
          emptyMessage={isLoading ? 'Cargando…' : 'No hay solicitudes aceptadas pendientes de desembolso.'}
        />
      </Card>
    </div>
  )
}
