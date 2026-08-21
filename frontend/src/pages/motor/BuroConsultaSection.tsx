import { Badge, Button, Card, Table } from '../../components/ui'
import type { TableColumn } from '../../components/ui'
import { useCapacidadPago, useEvaluacionMotor, usePoliticaCredito } from '../../hooks/useMotorScoring'
import { buroVencido } from '../../utils/motorCapacidad'
import { formatearFechaHora, formatearMoneda } from '../../utils/format'
import type { CuentaBuro } from '../../types/motorScoring'

const columnasCuentas: TableColumn<CuentaBuro>[] = [
  { header: 'Acreedor', accessor: (row) => row.acreedor },
  { header: 'Tipo', accessor: (row) => row.tipoProducto },
  { header: 'Balance', accessor: (row) => formatearMoneda(row.balanceActual) },
  { header: 'Cuota mensual', accessor: (row) => formatearMoneda(row.cuotaMinima) },
]

/**
 * Etapa 3 del flujo — consulta a DataCrédito.
 *
 * Punto de entrada explícito al buró dentro de la evaluación: score,
 * vigencia de la consulta y el detalle de cuentas reportadas, de solo
 * lectura. Marcar qué cuentas se consolidan es responsabilidad de la
 * pestaña Capacidad de pago, no de esta.
 */
export function BuroConsultaSection({ solicitudId }: { solicitudId: string }) {
  const { data: evaluacion, isLoading: cargandoEvaluacion } = useEvaluacionMotor(solicitudId)
  const { data: capacidad, isLoading: cargandoCapacidad } = useCapacidadPago(solicitudId)
  const { data: politica } = usePoliticaCredito()

  if (cargandoEvaluacion || cargandoCapacidad || !evaluacion || !capacidad || !politica) {
    return <p className="text-sm text-navy-500 dark:text-gray-400">Cargando consulta de buró…</p>
  }

  const scoreIndicador = evaluacion.indicadores.find((i) => i.codigo === 'SCORE_CREDITO')
  const vencido = buroVencido(evaluacion.fechaConsultaBuro, politica.vigenciaBuroDias)

  return (
    <div className="flex flex-col gap-6">
      <Card
        title="Consulta a DataCrédito"
        actions={
          <Button variant={vencido ? 'primary' : 'secondary'} disabled={!vencido}>
            {vencido ? 'Volver a consultar' : 'Consulta vigente'}
          </Button>
        }
      >
        <dl className="grid grid-cols-1 gap-4 sm:grid-cols-2 lg:grid-cols-4">
          <div>
            <dt className="text-xs font-medium uppercase tracking-wide text-navy-400 dark:text-gray-500">
              Proveedor
            </dt>
            <dd className="text-sm text-navy-900 dark:text-gray-100">DataCrédito (simulado)</dd>
          </div>
          <div>
            <dt className="text-xs font-medium uppercase tracking-wide text-navy-400 dark:text-gray-500">
              Fecha de consulta
            </dt>
            <dd className="text-sm text-navy-900 dark:text-gray-100">
              {formatearFechaHora(evaluacion.fechaConsultaBuro)}
            </dd>
          </div>
          <div>
            <dt className="text-xs font-medium uppercase tracking-wide text-navy-400 dark:text-gray-500">
              Vigencia
            </dt>
            <dd>
              <Badge variant={vencido ? 'danger' : 'success'}>
                {vencido ? 'Vencida' : `Vigente (${politica.vigenciaBuroDias} días)`}
              </Badge>
            </dd>
          </div>
          <div>
            <dt className="text-xs font-medium uppercase tracking-wide text-navy-400 dark:text-gray-500">
              Score de crédito
            </dt>
            <dd className="text-sm text-navy-900 dark:text-gray-100">
              {scoreIndicador?.valorCrudo ?? '—'}{' '}
              <span className="text-navy-400 dark:text-gray-500">(escala 150–950)</span>
            </dd>
          </div>
        </dl>
      </Card>

      <Card title="Cuentas reportadas">
        <Table
          columns={columnasCuentas}
          data={capacidad.cuentasBuro}
          keyField={(row) => row.id}
          emptyMessage="El buró no reporta cuentas para este socio."
        />
      </Card>
    </div>
  )
}
