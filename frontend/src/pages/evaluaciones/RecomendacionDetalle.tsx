import { Badge, Card, Table } from '../../components/ui'
import type { TableColumn } from '../../components/ui'
import type { CapacidadPago, Propuesta } from '../../services/procesoEstrategicoService'

const formatoMoneda = new Intl.NumberFormat('es-DO', { style: 'currency', currency: 'DOP' })
const formatoPct = (n: number) => `${n.toFixed(1)}%`

interface FilaComparativa {
  concepto: string
  solicitado: string
  recomendado: string
}

/**
 * Mismo diseño que el prototipo (`RecomendacionSection`), con datos reales de `PropuestaCredito`:
 * motivo generado por `CalculadoraRecomendacion` en texto plano, comparativa solicitado vs
 * recomendado, y el resultado de cada uno. La recomendada siempre cabe y siempre aprueba — el
 * backend no la archiva si no es así (`GenerarPropuestaHandler`) — por eso el badge es fijo.
 */
export function RecomendacionDetalle({ propuesta, capacidad }: { propuesta: Propuesta; capacidad: CapacidadPago | null }) {
  const { solicitada, recomendada } = propuesta
  if (!recomendada) return null

  const ingresoGrupo = capacidad?.ingresoGrupo ?? 0
  const endeudamientoSolicitado = capacidad?.porcentajeEndeudamiento ?? (ingresoGrupo > 0 && solicitada.cuotaCalculada != null ? (solicitada.cuotaCalculada / ingresoGrupo) * 100 : 0)
  const endeudamientoRecomendado = ingresoGrupo > 0 && recomendada.cuotaCalculada != null ? (recomendada.cuotaCalculada / ingresoGrupo) * 100 : 0

  const filas: FilaComparativa[] = [
    { concepto: 'Monto', solicitado: formatoMoneda.format(solicitada.monto), recomendado: formatoMoneda.format(recomendada.monto) },
    { concepto: 'Plazo', solicitado: `${solicitada.plazoMeses} meses`, recomendado: `${recomendada.plazoMeses} meses` },
    {
      concepto: 'Cuota mensual',
      solicitado: solicitada.cuotaCalculada != null ? formatoMoneda.format(solicitada.cuotaCalculada) : '—',
      recomendado: recomendada.cuotaCalculada != null ? formatoMoneda.format(recomendada.cuotaCalculada) : '—',
    },
    { concepto: 'Endeudamiento', solicitado: formatoPct(endeudamientoSolicitado), recomendado: formatoPct(endeudamientoRecomendado) },
  ]

  const columnas: TableColumn<FilaComparativa>[] = [
    { header: 'Concepto', accessor: (row) => row.concepto },
    { header: 'Solicitado', accessor: (row) => row.solicitado, className: 'text-right' },
    { header: 'Recomendado', accessor: (row) => row.recomendado, className: 'text-right font-medium' },
  ]

  return (
    <div className="flex flex-col gap-6">
      {propuesta.motivoRecomendacion && (
        <Card title="Motivo de la recomendación">
          <p className="whitespace-pre-line text-base text-navy-700 dark:text-gray-300">{propuesta.motivoRecomendacion}</p>
        </Card>
      )}

      <Card title="Comparativa">
        <Table columns={columnas} data={filas} keyField={(row) => row.concepto} />

        <div className="mt-4 flex items-center justify-between border-t border-navy-100 pt-4 dark:border-gray-700">
          <span className="text-base font-medium text-navy-900 dark:text-gray-100">Resultado</span>
          <div className="flex items-center gap-6">
            <div className="flex items-center gap-2">
              <span className="text-sm text-navy-500 dark:text-gray-400">Solicitado</span>
              <Badge variant="danger">No aprobado</Badge>
            </div>
            <div className="flex items-center gap-2">
              <span className="text-sm text-navy-500 dark:text-gray-400">Recomendado</span>
              <Badge variant="success">Aprobado</Badge>
            </div>
          </div>
        </div>
      </Card>
    </div>
  )
}
