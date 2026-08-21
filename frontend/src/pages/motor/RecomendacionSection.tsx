import { useState } from 'react'
import { Link } from 'react-router'
import { Badge, Button, Card, Table } from '../../components/ui'
import type { TableColumn } from '../../components/ui'
import { useRecomendacion } from '../../hooks/useMotorScoring'
import { formatearMoneda, formatearPorcentaje } from '../../utils/format'

interface FilaComparativa {
  concepto: string
  solicitado: string
  recomendado: string
}

/**
 * Etapa 6 del flujo — recomendación.
 *
 * Aquí el sistema deja de sólo juzgar y empieza a proponer. Se antepone la
 * distinción entre "¿es confiable?" (el puntaje) y "¿le alcanza?" (la
 * capacidad), que es donde un analista suele confundirse: un socio puede
 * calificar bien y aun así no poder con la cuota que pidió.
 */
type DecisionAnalista = 'pendiente' | 'aceptada' | 'mantenida' | 'ajustada'

export function RecomendacionSection({ solicitudId }: { solicitudId: string }) {
  const { data: recomendacion, isLoading, isError } = useRecomendacion(solicitudId)
  const [decision, setDecision] = useState<DecisionAnalista>('pendiente')

  if (isLoading || !recomendacion) {
    return <p className="text-sm text-navy-500 dark:text-gray-400">Calculando recomendación…</p>
  }
  if (isError) {
    return (
      <p className="text-sm text-red-700 dark:text-red-400">
        No se pudo generar una recomendación para esta solicitud.
      </p>
    )
  }

  const { solicitado, recomendado } = recomendacion

  const filas: FilaComparativa[] = [
    {
      concepto: 'Monto',
      solicitado: formatearMoneda(solicitado.monto),
      recomendado: formatearMoneda(recomendado.monto),
    },
    {
      concepto: 'Plazo',
      solicitado: `${solicitado.plazoMeses} meses`,
      recomendado: `${recomendado.plazoMeses} meses`,
    },
    {
      concepto: 'Cuota mensual',
      solicitado: formatearMoneda(solicitado.cuotaMensual),
      recomendado: formatearMoneda(recomendado.cuotaMensual),
    },
    {
      concepto: 'Endeudamiento',
      solicitado: formatearPorcentaje(solicitado.porcentajeEndeudamiento, 1),
      recomendado: formatearPorcentaje(recomendado.porcentajeEndeudamiento, 1),
    },
  ]

  const columnas: TableColumn<FilaComparativa>[] = [
    { header: 'Concepto', accessor: (row) => row.concepto },
    { header: 'Solicitado', accessor: (row) => row.solicitado, className: 'text-right' },
    { header: 'Recomendado', accessor: (row) => row.recomendado, className: 'text-right font-medium' },
  ]

  return (
    <div className="flex flex-col gap-6">
      <Card title="Motivo de la recomendación">
        <p className="text-sm text-navy-700 dark:text-gray-300">
          La cuota solicitada ({formatearMoneda(solicitado.cuotaMensual)}) supera la cuota máxima
          soportable ({formatearMoneda(recomendacion.cuotaObjetivo)}). El puntaje de la evaluación
          no es el problema — con {formatearPorcentaje(recomendacion.porcentajeScoring)} el socio
          califica bien — lo que no da es la capacidad de pago con las condiciones pedidas.
        </p>
        {solicitado.porcentajeEndeudamiento < 30 && (
          <p className="mt-2 text-sm text-navy-700 dark:text-gray-300">
            El ratio sobre el ingreso bruto ({formatearPorcentaje(solicitado.porcentajeEndeudamiento)}
            ) se ve holgado; lo que limita en este caso es la capacidad residual, ya comprometida por
            gastos y deudas vigentes.
          </p>
        )}
      </Card>

      <Card title="Comparativa">
        <Table columns={columnas} data={filas} keyField={(row) => row.concepto} />

        <div className="mt-4 flex items-center justify-between border-t border-navy-100 pt-4 dark:border-gray-700">
          <span className="text-sm font-medium text-navy-900 dark:text-gray-100">Resultado</span>
          <div className="flex items-center gap-6">
            <div className="flex items-center gap-2">
              <span className="text-xs text-navy-500 dark:text-gray-400">Solicitado</span>
              <Badge variant={solicitado.aprobado ? 'success' : 'danger'}>
                {solicitado.aprobado ? 'Aprobado' : 'No aprobado'}
              </Badge>
            </div>
            <div className="flex items-center gap-2">
              <span className="text-xs text-navy-500 dark:text-gray-400">Recomendado</span>
              <Badge variant={recomendado.aprobado ? 'success' : 'danger'}>
                {recomendado.aprobado ? 'Aprobado' : 'No aprobado'}
              </Badge>
            </div>
          </div>
        </div>
      </Card>

      <Card title="Decisión del analista">
        <p className="mb-3 text-xs text-navy-500 dark:text-gray-400">
          Toda variante queda registrada: es trazable qué se pidió, qué se recomendó y qué se
          aprobó. Esta decisión culmina el flujo de la evaluación.
        </p>
        <div className="flex flex-wrap gap-2">
          <Button variant="primary" onClick={() => setDecision('aceptada')}>
            Aceptar recomendación
          </Button>
          <Button variant="secondary" onClick={() => setDecision('mantenida')}>
            Mantener lo solicitado
          </Button>
          <Button variant="secondary" onClick={() => setDecision('ajustada')}>
            Ajustar a mano
          </Button>
        </div>

        {decision !== 'pendiente' && (
          <div className="mt-4 rounded-md border border-green-200 bg-green-50 px-4 py-3 text-sm text-green-900 dark:border-green-900 dark:bg-green-950/40 dark:text-green-300">
            {decision === 'aceptada' && 'Recomendación aceptada.'}
            {decision === 'mantenida' && 'Se mantienen las condiciones solicitadas.'}
            {decision === 'ajustada' && 'Condiciones ajustadas por el analista.'} La evaluación
            queda cerrada y la solicitud pasa lista para desembolso.{' '}
            <Link to="/desembolsos" className="font-medium underline">
              Ir a Desembolsos
            </Link>
          </div>
        )}
      </Card>
    </div>
  )
}
