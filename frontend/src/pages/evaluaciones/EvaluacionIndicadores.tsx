import { useMemo, useState } from 'react'
import { ChevronDown, ChevronRight } from 'lucide-react'
import { useMutation, useQuery, useQueryClient } from '@tanstack/react-query'
import { Badge, Button } from '../../components/ui'
import type { BadgeVariant } from '../../components/ui'
import { getApiErrorMessage } from '../../services/apiError'
import {
  evaluacionApiService,
  type DetalleEvaluacion,
  type Evaluacion,
} from '../../services/procesoEstrategicoService'
import { modeloScoringApiService } from '../../services/modeloScoringApiService'

const NOMBRE_GRUPO: Record<'A' | 'B' | 'C' | 'D', string> = {
  A: 'Capacidad de Pago',
  B: 'Facilidad de Pago',
  C: 'Rentabilidad de Ingresos',
  D: 'Otros Criterios',
}

const origenBadgeVariant: Record<string, BadgeVariant> = {
  BURO: 'info',
  CALCULO: 'info',
  EXPEDIENTE: 'neutral',
  CORE: 'neutral',
  SOLICITUD: 'neutral',
  GARANTIA: 'neutral',
}

const formatoPct = (n: number) => `${n.toFixed(2)}%`

/**
 * Etapa 5 del flujo, con datos reales de `GET /solicitudes/{id}/evaluacion`. Mismo diseño que el
 * prototipo (`EvaluacionIndicadoresSection`): resultado arriba de todo, grupos A-D colapsables,
 * cada indicador con el dato que lo justifica, su origen y — si el modelo y el permiso lo dejan —
 * la opción real de sobrescribir contra `POST .../detalles/{id}/sobrescribir`.
 */
export function EvaluacionIndicadores({ solicitudId, evaluacion }: { solicitudId: string; evaluacion: Evaluacion }) {
  // Todos los grupos arrancan replegados — con los 4 desplegados de entrada la pantalla queda
  // cargada hacia abajo antes de que el analista alcance a ver el resultado completo.
  const [gruposAbiertos, setGruposAbiertos] = useState<Record<string, boolean>>({})

  const completitud =
    evaluacion.variablesAplicables > 0 ? (evaluacion.variablesResueltas / evaluacion.variablesAplicables) * 100 : 0
  const cantidadNoAplica = evaluacion.detalles.filter((d) => d.estado === 'NoAplica').length

  return (
    <div className="flex flex-col gap-6">
      <div>
        <div className="flex flex-wrap items-start justify-between gap-6">
          <div>
            <p className="text-sm font-medium uppercase tracking-wide text-navy-400 dark:text-gray-500">
              Porcentaje sobre el máximo aplicable
            </p>
            <p className="text-4xl font-semibold text-navy-950 dark:text-gray-50">
              {formatoPct(evaluacion.porcentaje)}
              <span className="ml-2 text-lg font-normal text-navy-400 dark:text-gray-500">
                {evaluacion.puntajeObtenido} / {evaluacion.maximoAplicable} pts
              </span>
            </p>
          </div>

          <div className="flex flex-col items-end gap-1.5">
            {evaluacion.bandaRiesgo && (
              <Badge variant={evaluacion.aprobado ? 'success' : 'danger'} className="px-3 py-1 text-base">
                {evaluacion.bandaRiesgo}
              </Badge>
            )}
            <Badge variant={evaluacion.aprobado ? 'success' : 'danger'}>
              {evaluacion.aprobado ? 'Sobre el umbral' : 'Bajo el umbral'}
            </Badge>
          </div>
        </div>

        <p className="mt-3 text-base text-navy-600 dark:text-gray-300">
          {!evaluacion.permiteAprobacionAutomatica &&
            'La base aplicable no alcanza el mínimo de política, por lo que requiere revisión manual aunque el porcentaje esté sobre el umbral.'}
        </p>

        <div className="mt-4 flex items-center gap-4 border-t border-navy-100 pt-4 dark:border-gray-700">
          <span className="text-base font-medium text-navy-900 dark:text-gray-100">Completitud</span>
          <div className="h-2 min-w-40 flex-1 overflow-hidden rounded-full bg-navy-100 dark:bg-gray-700">
            <div className="h-full rounded-full bg-navy-700 dark:bg-navy-500" style={{ width: `${completitud}%` }} />
          </div>
          <span className="text-base text-navy-900 dark:text-gray-100">
            {evaluacion.variablesResueltas} / {evaluacion.variablesAplicables}
          </span>
        </div>

        {cantidadNoAplica > 0 && (
          <p className="mt-3 text-sm text-navy-500 dark:text-gray-400">
            {cantidadNoAplica} variable{cantidadNoAplica > 1 ? 's' : ''} no aplica{cantidadNoAplica > 1 ? 'n' : ''} a
            este producto y {cantidadNoAplica > 1 ? 'quedan' : 'queda'} fuera del cálculo.
          </p>
        )}
      </div>

      {(['A', 'B', 'C', 'D'] as const).map((letra) => {
        const indicadores = evaluacion.detalles.filter((d) => d.grupo === letra)
        if (indicadores.length === 0) return null

        const obtenido = indicadores.reduce((s, d) => s + d.puntaje, 0)
        const maximo = indicadores.reduce((s, d) => s + (d.estado === 'NoAplica' ? 0 : d.puntajeMaximo), 0)
        const abierto = gruposAbiertos[letra] ?? false

        return (
          <div key={letra} className="overflow-hidden rounded-lg border border-navy-100 bg-white dark:border-gray-700 dark:bg-gray-800">
            <button
              type="button"
              onClick={() => setGruposAbiertos((prev) => ({ ...prev, [letra]: !abierto }))}
              className="flex w-full items-center gap-3 border-b border-navy-100 px-5 py-3 text-left hover:bg-navy-50 dark:border-gray-700 dark:hover:bg-gray-700/40"
            >
              {abierto ? <ChevronDown size={16} /> : <ChevronRight size={16} />}
              <span className="flex-1 text-base font-semibold text-navy-900 dark:text-gray-100">
                {letra}. {NOMBRE_GRUPO[letra]}
              </span>
              <span className="text-base font-medium text-navy-900 dark:text-gray-100">
                {obtenido} / {maximo}
              </span>
            </button>

            {abierto && (
              <div className="divide-y divide-navy-100 dark:divide-gray-700">
                {indicadores.map((indicador) => (
                  <FilaIndicador key={indicador.id} solicitudId={solicitudId} evaluacion={evaluacion} indicador={indicador} />
                ))}
              </div>
            )}
          </div>
        )
      })}
    </div>
  )
}

function FilaIndicador({
  solicitudId,
  evaluacion,
  indicador,
}: {
  solicitudId: string
  evaluacion: Evaluacion
  indicador: DetalleEvaluacion
}) {
  const noAplica = indicador.estado === 'NoAplica'
  const ausente = indicador.estado === 'Ausente'
  const [sobrescribiendo, setSobrescribiendo] = useState(false)

  return (
    <div className={`px-5 py-3 ${noAplica ? 'bg-navy-50/50 dark:bg-gray-900/30' : ''}`}>
      <div className="flex flex-wrap items-start gap-x-3 gap-y-1">
        {/* El puntaje va pegado al nombre — es el dato que más importa leer junto a qué variable es,
            no al otro extremo de la fila. Las badges de metadata (origen/manual) quedan a la derecha. */}
        <span className="text-base font-medium text-navy-900 dark:text-gray-100">{indicador.nombre}</span>
        <span className="text-base font-semibold tabular-nums">
          {noAplica ? (
            <span className="text-navy-400 dark:text-gray-500">—</span>
          ) : (
            <span className="text-navy-950 dark:text-gray-50">
              {indicador.puntaje}/{indicador.puntajeMaximo}
            </span>
          )}
        </span>

        <span className="ml-auto flex items-center gap-1.5">
          {indicador.esManual && <Badge variant="warning">Manual</Badge>}
          {indicador.fueSobrescrito && <Badge variant="warning">Sobrescrito</Badge>}
          <Badge variant={origenBadgeVariant[indicador.origenDatoCodigo] ?? 'neutral'}>{indicador.origenDatoNombre}</Badge>
        </span>
      </div>

      {noAplica ? (
        <p className="mt-1 text-sm text-navy-500 dark:text-gray-400">
          <Badge variant="neutral" className="mr-2">No aplica</Badge>
          {indicador.motivoNoAplica}
        </p>
      ) : ausente ? (
        <p className="mt-1 text-sm text-amber-700 dark:text-amber-400">
          Dato ausente — no puntúa, y sigue contando en el denominador.
        </p>
      ) : (
        (indicador.valorFormateado || indicador.tramo) && (
          <p className="mt-1 text-sm text-navy-600 dark:text-gray-400">
            {indicador.valorFormateado && <span className="font-medium">{indicador.valorFormateado}</span>}
            {indicador.valorFormateado && indicador.tramo && '   ·   '}
            {indicador.tramo && <span className="font-medium">{indicador.tramo}</span>}
          </p>
        )
      )}
      {indicador.justificacionCalculo && (
        <p className="mt-0.5 text-sm text-navy-400 dark:text-gray-500">{indicador.justificacionCalculo}</p>
      )}

      {indicador.permiteSobrescritura && !noAplica && !indicador.esManual && (
        <>
          <Button
            variant={sobrescribiendo ? 'ghost' : 'secondary'}
            className="mt-2 px-2 py-1 text-sm"
            onClick={() => setSobrescribiendo((v) => !v)}
          >
            {sobrescribiendo ? 'Cancelar' : 'Sobrescribir'}
          </Button>
          {sobrescribiendo && (
            <FormularioSobrescritura
              solicitudId={solicitudId}
              evaluacionId={evaluacion.id}
              indicador={indicador}
              onListo={() => setSobrescribiendo(false)}
            />
          )}
        </>
      )}
    </div>
  )
}

function FormularioSobrescritura({
  solicitudId,
  evaluacionId,
  indicador,
  onListo,
}: {
  solicitudId: string
  evaluacionId: string
  indicador: DetalleEvaluacion
  onListo: () => void
}) {
  const queryClient = useQueryClient()
  const { data: modelo } = useQuery({ queryKey: ['modelo-scoring', 'vigente'], queryFn: () => modeloScoringApiService.obtenerVigente() })
  const [tramoId, setTramoId] = useState('')
  const [justificacion, setJustificacion] = useState('')

  const variable = useMemo(
    () => modelo?.grupos.flatMap((g) => g.variables).find((v) => v.id === indicador.variableScoringId),
    [modelo, indicador.variableScoringId],
  )

  const mSobrescribir = useMutation({
    mutationFn: () => evaluacionApiService.sobrescribir(solicitudId, evaluacionId, indicador.id, tramoId, justificacion),
    onSuccess: (data) => {
      queryClient.setQueryData(['evaluacion', solicitudId], data)
      onListo()
    },
  })

  if (!variable) {
    return <p className="mt-2 text-sm text-navy-500 dark:text-gray-400">Cargando tramos del modelo…</p>
  }

  return (
    <div className="mt-2 flex flex-col gap-2 rounded-md border border-navy-100 bg-navy-50/50 p-3 dark:border-gray-700 dark:bg-gray-900/30">
      <div className="flex flex-col gap-1">
        {variable.tramos.map((tramo) => (
          <label key={tramo.id} className="flex cursor-pointer items-center gap-2 text-sm text-navy-700 dark:text-gray-300">
            <input
              type="radio"
              name={`tramo-${indicador.id}`}
              checked={tramoId === tramo.id}
              onChange={() => setTramoId(tramo.id)}
              className="size-3.5 border-navy-300 text-navy-700 dark:border-gray-600"
            />
            {tramo.etiqueta} — {tramo.puntaje} pts
          </label>
        ))}
      </div>
      <textarea
        value={justificacion}
        onChange={(e) => setJustificacion(e.target.value)}
        placeholder="Justificación de la sobrescritura (obligatoria)"
        rows={2}
        className="rounded-md border border-navy-200 px-2 py-1 text-sm dark:border-gray-600 dark:bg-gray-800 dark:text-gray-100"
      />
      {mSobrescribir.isError && (
        <p className="text-sm text-red-700 dark:text-red-400">{getApiErrorMessage(mSobrescribir.error, 'No se pudo sobrescribir.')}</p>
      )}
      <Button
        className="w-fit px-3 py-1 text-sm"
        onClick={() => mSobrescribir.mutate()}
        disabled={!tramoId || !justificacion.trim() || mSobrescribir.isPending}
      >
        {mSobrescribir.isPending ? 'Guardando…' : 'Confirmar sobrescritura'}
      </Button>
    </div>
  )
}
