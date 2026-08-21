import { useMemo, useState } from 'react'
import { ChevronDown, ChevronRight } from 'lucide-react'
import { Badge, Button, Card } from '../../components/ui'
import type { BadgeVariant } from '../../components/ui'
import { useEvaluacionMotor } from '../../hooks/useMotorScoring'
import { calcularResultadoEvaluacion, totalesDelGrupo } from '../../utils/motorCapacidad'
import { formatearPorcentaje } from '../../utils/format'
import {
  EstadoResolucion,
  GRUPOS_INDICADOR,
  OrigenDato,
  TipoResolucion,
  bandaBadgeVariant,
  bandaDecisionLabels,
  bandaLabels,
  origenDatoLabels,
  type EvaluacionMotor,
  type IndicadorEvaluado,
} from '../../types/motorScoring'

/**
 * Etapa 5 del flujo — evaluación por indicadores. Pantalla central del
 * proceso estratégico.
 *
 * La banda de riesgo se presenta arriba de todo, con el mismo lenguaje que el
 * resto del sistema usa para el resultado de una evaluación (número grande +
 * insignia de banda): es lo primero que hay que poder leer sin desplazarse.
 * Cada indicador muestra el dato que lo justifica y el criterio que aplicó —
 * sin exponer la operación aritmética detrás.
 */
export function EvaluacionIndicadoresSection({ solicitudId }: { solicitudId: string }) {
  const { data: evaluacion, isLoading, isError } = useEvaluacionMotor(solicitudId)
  const [gruposAbiertos, setGruposAbiertos] = useState<Record<string, boolean>>({
    A: true,
    B: true,
    C: false,
    D: true,
  })
  const [opcionesManuales, setOpcionesManuales] = useState<Record<string, string>>({})

  const evaluacionActual: EvaluacionMotor | undefined = useMemo(() => {
    if (!evaluacion) return undefined
    return {
      ...evaluacion,
      indicadores: evaluacion.indicadores.map((indicador) => {
        const seleccion = opcionesManuales[indicador.id]
        if (!seleccion || !indicador.opcionesManuales) return indicador
        const opcion = indicador.opcionesManuales.find((o) => o.codigo === seleccion)
        if (!opcion) return indicador
        return {
          ...indicador,
          opcionManualSeleccionada: opcion.codigo,
          etiquetaTramo: opcion.etiqueta,
          puntajeObtenido: opcion.puntaje,
          estadoResolucion: EstadoResolucion.Resuelta,
        }
      }),
    }
  }, [evaluacion, opcionesManuales])

  const resultado = useMemo(
    () => (evaluacionActual ? calcularResultadoEvaluacion(evaluacionActual) : undefined),
    [evaluacionActual],
  )

  if (isLoading || !evaluacionActual || !resultado) {
    return <p className="text-sm text-navy-500 dark:text-gray-400">Cargando evaluación…</p>
  }
  if (isError) {
    return (
      <p className="text-sm text-red-700 dark:text-red-400">
        No se encontró la evaluación de esta solicitud.
      </p>
    )
  }

  const completitud =
    resultado.variablesAplicables > 0
      ? (resultado.variablesResueltas / resultado.variablesAplicables) * 100
      : 0

  return (
    <div className="flex flex-col gap-6">
      {/* Resultado — arriba de todo, sin necesidad de desplazarse. */}
      <Card>
        <div className="flex flex-wrap items-start justify-between gap-6">
          <div>
            <p className="text-xs font-medium uppercase tracking-wide text-navy-400 dark:text-gray-500">
              Porcentaje sobre el máximo aplicable
            </p>
            <p className="text-3xl font-semibold text-navy-950 dark:text-gray-50">
              {formatearPorcentaje(resultado.porcentaje)}
              <span className="ml-2 text-base font-normal text-navy-400 dark:text-gray-500">
                {resultado.puntajeObtenido} / {resultado.maximoAplicable} pts
              </span>
            </p>
          </div>

          <div className="flex flex-col items-end gap-1.5">
            <Badge variant={bandaBadgeVariant[resultado.banda]} className="px-3 py-1 text-sm">
              {bandaLabels[resultado.banda]}
            </Badge>
            <Badge variant={resultado.aprobado ? 'success' : 'danger'}>
              {resultado.aprobado ? 'Sobre el umbral' : 'Bajo el umbral'}
            </Badge>
          </div>
        </div>

        <p className="mt-3 text-sm text-navy-600 dark:text-gray-300">
          {bandaDecisionLabels[resultado.banda]}
          {!resultado.permiteAprobacionAutomatica &&
            ' — la base aplicable no alcanza el mínimo de política, por lo que requiere revisión manual aunque el porcentaje esté sobre el umbral.'}
        </p>

        <div className="mt-4 flex items-center gap-4 border-t border-navy-100 pt-4 dark:border-gray-700">
          <span className="text-sm font-medium text-navy-900 dark:text-gray-100">Completitud</span>
          <div className="h-2 min-w-40 flex-1 overflow-hidden rounded-full bg-navy-100 dark:bg-gray-700">
            <div
              className="h-full rounded-full bg-navy-700 dark:bg-navy-500"
              style={{ width: `${completitud}%` }}
            />
          </div>
          <span className="text-sm text-navy-900 dark:text-gray-100">
            {resultado.variablesResueltas} / {resultado.variablesAplicables}
          </span>
        </div>

        {resultado.cantidadNoAplica > 0 && (
          <p className="mt-3 text-xs text-navy-500 dark:text-gray-400">
            {resultado.cantidadNoAplica} variable{resultado.cantidadNoAplica > 1 ? 's' : ''} no
            aplica{resultado.cantidadNoAplica > 1 ? 'n' : ''} a este producto y{' '}
            {resultado.cantidadNoAplica > 1 ? 'quedan' : 'queda'} fuera del cálculo. Sin esa
            exclusión, el resultado sería {formatearPorcentaje(resultado.porcentajeSobreCien)}.
          </p>
        )}
      </Card>

      {/* Grupos de indicadores */}
      {GRUPOS_INDICADOR.map((grupo) => {
        const indicadores = evaluacionActual.indicadores.filter((i) => i.grupo === grupo.letra)
        if (indicadores.length === 0) return null

        const totales = totalesDelGrupo(evaluacionActual, grupo.letra)
        const abierto = gruposAbiertos[grupo.letra] ?? true

        return (
          <div
            key={grupo.letra}
            className="overflow-hidden rounded-lg border border-navy-100 bg-white dark:border-gray-700 dark:bg-gray-800"
          >
            <button
              type="button"
              onClick={() => setGruposAbiertos((prev) => ({ ...prev, [grupo.letra]: !abierto }))}
              className="flex w-full items-center gap-3 border-b border-navy-100 px-5 py-3 text-left hover:bg-navy-50 dark:border-gray-700 dark:hover:bg-gray-700/40"
            >
              {abierto ? <ChevronDown size={16} /> : <ChevronRight size={16} />}
              <span className="flex-1 text-sm font-semibold text-navy-900 dark:text-gray-100">
                {grupo.letra}. {grupo.nombre}
              </span>
              <span className="text-sm font-medium text-navy-900 dark:text-gray-100">
                {totales.obtenido} / {totales.maximo}
              </span>
            </button>

            {abierto && (
              <div className="divide-y divide-navy-100 dark:divide-gray-700">
                {indicadores.map((indicador) => (
                  <FilaIndicador
                    key={indicador.id}
                    indicador={indicador}
                    onSeleccionManual={(codigo) =>
                      setOpcionesManuales((prev) => ({ ...prev, [indicador.id]: codigo }))
                    }
                  />
                ))}
              </div>
            )}
          </div>
        )
      })}
    </div>
  )
}

/* ────────────────────────────────────────────────────────────────────────── */

const origenBadgeVariant: Record<OrigenDato, BadgeVariant> = {
  [OrigenDato.Expediente]: 'neutral',
  [OrigenDato.Core]: 'neutral',
  [OrigenDato.Buro]: 'info',
  [OrigenDato.Solicitud]: 'neutral',
  [OrigenDato.Garantia]: 'neutral',
  [OrigenDato.Calculo]: 'info',
}

interface FilaIndicadorProps {
  indicador: IndicadorEvaluado
  onSeleccionManual: (codigo: string) => void
}

function FilaIndicador({ indicador, onSeleccionManual }: FilaIndicadorProps) {
  const noAplica = indicador.estadoResolucion === EstadoResolucion.NoAplica
  const ausente = indicador.estadoResolucion === EstadoResolucion.Ausente

  return (
    <div className={`px-5 py-3 ${noAplica ? 'bg-navy-50/50 dark:bg-gray-900/30' : ''}`}>
      <div className="flex flex-wrap items-start gap-x-3 gap-y-1">
        <span className="flex-1 text-sm font-medium text-navy-900 dark:text-gray-100">
          {indicador.nombre}
        </span>

        {indicador.tipoResolucion === TipoResolucion.Manual && (
          <Badge variant="warning">Manual</Badge>
        )}
        <Badge variant={origenBadgeVariant[indicador.origen]}>
          {origenDatoLabels[indicador.origen]}
        </Badge>

        <span className="w-16 text-right text-sm font-semibold">
          {noAplica ? (
            <span className="text-navy-400 dark:text-gray-500">—</span>
          ) : (
            <span className="text-navy-950 dark:text-gray-50">
              {indicador.puntajeObtenido}/{indicador.puntajeMaximo}
            </span>
          )}
        </span>
      </div>

      {noAplica ? (
        <p className="mt-1 text-xs text-navy-500 dark:text-gray-400">
          <Badge variant="neutral" className="mr-2">
            No aplica
          </Badge>
          {indicador.motivoNoAplica}
        </p>
      ) : ausente ? (
        <p className="mt-1 text-xs text-amber-700 dark:text-amber-400">
          Dato ausente — no puntúa, y sigue contando en el denominador.
        </p>
      ) : (
        indicador.valorCrudo !== null && (
          <p className="mt-1 text-xs text-navy-600 dark:text-gray-400">
            Valor: <span className="font-medium">{indicador.valorCrudo}</span>
            {indicador.unidadNatural && ` ${indicador.unidadNatural}`}
            {indicador.etiquetaTramo && (
              <>
                {'   ·   '}
                <span className="font-medium">{indicador.etiquetaTramo}</span>
              </>
            )}
          </p>
        )
      )}
      {!noAplica && indicador.valorCrudo === null && indicador.etiquetaTramo && (
        <p className="mt-1 text-xs text-navy-600 dark:text-gray-400">
          <span className="font-medium">{indicador.etiquetaTramo}</span>
        </p>
      )}

      {indicador.opcionesManuales && (
        <div className="mt-2 flex flex-col gap-1">
          {indicador.opcionesManuales.map((opcion) => (
            <label
              key={opcion.codigo}
              className="flex cursor-pointer items-center gap-2 text-xs text-navy-700 dark:text-gray-300"
            >
              <input
                type="radio"
                name={indicador.id}
                checked={indicador.opcionManualSeleccionada === opcion.codigo}
                onChange={() => onSeleccionManual(opcion.codigo)}
                className="size-3.5 border-navy-300 text-navy-700 dark:border-gray-600"
              />
              {opcion.etiqueta}
            </label>
          ))}
        </div>
      )}

      {indicador.permiteSobrescritura && !noAplica && (
        <Button variant="ghost" className="mt-2 px-2 py-1 text-xs">
          Sobrescribir
        </Button>
      )}
    </div>
  )
}
