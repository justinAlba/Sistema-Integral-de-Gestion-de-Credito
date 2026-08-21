import { Link, useSearchParams } from 'react-router'
import { ArrowLeft, Landmark, ListChecks, ScrollText, Wallet } from 'lucide-react'
import { Badge, Tabs } from '../../components/ui'
import type { TabItem } from '../../components/ui'
import { useEvaluacionMotor } from '../../hooks/useMotorScoring'
import { calcularResultadoEvaluacion } from '../../utils/motorCapacidad'
import { formatearFechaHora, formatearPorcentaje } from '../../utils/format'
import { bandaBadgeVariant, bandaLabels } from '../../types/motorScoring'
import { BuroConsultaSection } from './BuroConsultaSection'
import { CapacidadPagoSection } from './CapacidadPagoSection'
import { EvaluacionIndicadoresSection } from './EvaluacionIndicadoresSection'
import { RecomendacionSection } from './RecomendacionSection'

/**
 * Detalle de una evaluación — punto de entrada único al proceso estratégico.
 *
 * Se accede desde la bandeja de Evaluaciones, no desde una solicitud
 * concreta: el analista entra a evaluar sin necesidad de saber de antemano
 * a qué solicitud pertenece. Las cuatro etapas del motor (buró, capacidad,
 * evaluación, recomendación) viven como pestañas de una misma pantalla —
 * cada una hace su propia consulta de datos, igual que las tarjetas del
 * detalle de una solicitud — en vez de rutas separadas.
 */
const IDS_PESTANAS = ['buro', 'capacidad', 'evaluacion', 'recomendacion'] as const

export function EvaluacionMotorDetallePage({ solicitudId }: { solicitudId: string }) {
  const { data: evaluacion } = useEvaluacionMotor(solicitudId)
  const resultado = evaluacion ? calcularResultadoEvaluacion(evaluacion) : undefined

  // Pestaña inicial enlazable por URL (?tab=capacidad): útil para compartir
  // un enlace directo a una sección concreta de la evaluación.
  const [searchParams] = useSearchParams()
  const tabParam = searchParams.get('tab')
  const tabInicial = IDS_PESTANAS.includes(tabParam as (typeof IDS_PESTANAS)[number])
    ? (tabParam as (typeof IDS_PESTANAS)[number])
    : undefined

  const tabs: TabItem[] = [
    {
      id: 'buro',
      label: 'Buró (DataCrédito)',
      icon: <Landmark size={15} />,
      content: <BuroConsultaSection solicitudId={solicitudId} />,
    },
    {
      id: 'capacidad',
      label: 'Capacidad de pago',
      icon: <Wallet size={15} />,
      content: <CapacidadPagoSection solicitudId={solicitudId} />,
    },
    {
      id: 'evaluacion',
      label: 'Evaluación',
      icon: <ListChecks size={15} />,
      content: <EvaluacionIndicadoresSection solicitudId={solicitudId} />,
    },
    {
      id: 'recomendacion',
      label: 'Recomendación',
      icon: <ScrollText size={15} />,
      content: <RecomendacionSection solicitudId={solicitudId} />,
    },
  ]

  return (
    <div className="flex flex-col gap-6 pb-10">
      <div>
        <Link
          to="/evaluaciones"
          className="mb-1 inline-flex items-center gap-1 text-sm text-navy-500 hover:underline dark:text-gray-400"
        >
          <ArrowLeft size={14} />
          Volver a Evaluaciones
        </Link>

        <div className="flex flex-wrap items-center gap-3">
          <h1 className="text-xl font-semibold text-navy-950 dark:text-gray-50">
            {evaluacion?.numeroEvaluacion ?? '—'}
          </h1>
          {resultado && (
            <Badge variant={bandaBadgeVariant[resultado.banda]}>
              {bandaLabels[resultado.banda]} · {formatearPorcentaje(resultado.porcentaje)}
            </Badge>
          )}
        </div>

        {evaluacion && (
          <>
            <p className="text-sm text-navy-500 dark:text-gray-400">
              {evaluacion.numeroSolicitud} · {evaluacion.clienteNombre} · {evaluacion.destinoNombre}
            </p>
            <p className="mt-1 text-xs text-navy-400 dark:text-gray-500">
              Modelo v{evaluacion.modeloVersion} · Política v{evaluacion.politica.numeroVersion} ·
              Abierta {formatearFechaHora(evaluacion.fechaApertura)} · {evaluacion.analista}
            </p>
          </>
        )}
      </div>

      <Tabs tabs={tabs} defaultTab={tabInicial} />
    </div>
  )
}
