import { useEffect, useState } from 'react'
import { useMutation, useQuery, useQueryClient } from '@tanstack/react-query'
import { History } from 'lucide-react'
import { Badge, Button, Card, Input } from '../../components/ui'
import { getApiErrorMessage } from '../../services/apiError'
import { politicaCreditoService, type PoliticaCredito } from '../../services/politicaCreditoService'

const formatoFecha = (iso: string) => new Date(iso).toLocaleString('es-DO')

/**
 * Política de crédito (Fase 13) — los topes y umbrales que gobiernan capacidad de pago y
 * evaluación (33%/40%/factor/umbral, ver `docs/PLAN-Motor-Capacidad-Pago.md`). Antes sólo vivía
 * en la base de datos, sin pantalla ni endpoint. "Guardar" crea una versión nueva y la activa —
 * la anterior queda archivada, porque las evaluaciones ya hechas la siguen referenciando.
 */
export function PoliticaCreditoPage() {
  const queryClient = useQueryClient()
  const [error, setError] = useState<string | null>(null)
  const [verHistorial, setVerHistorial] = useState(false)

  const { data: vigente, isLoading } = useQuery({
    queryKey: ['politica-credito', 'vigente'],
    queryFn: () => politicaCreditoService.obtenerVigente(),
  })
  const { data: historial } = useQuery({
    queryKey: ['politica-credito', 'historial'],
    queryFn: () => politicaCreditoService.obtenerHistorial(),
    enabled: verHistorial,
  })

  const [umbralAprobacion, setUmbralAprobacion] = useState('')
  const [minimoBaseEvaluable, setMinimoBaseEvaluable] = useState('')
  const [porcentajeMaxEndeudamiento, setPorcentajeMaxEndeudamiento] = useState('')
  const [porcentajeMaxComprometible, setPorcentajeMaxComprometible] = useState('')
  const [factorDestinoMaximo, setFactorDestinoMaximo] = useState('')
  const [factorDestinoMinimo, setFactorDestinoMinimo] = useState('')
  const [factorCapacidadBase, setFactorCapacidadBase] = useState('')
  const [ajusteFactorAprecioGarantia, setAjusteFactorAprecioGarantia] = useState('')
  const [ajusteFactorProductivo, setAjusteFactorProductivo] = useState('')
  const [ajusteFactorGastosRecurrentes, setAjusteFactorGastosRecurrentes] = useState('')
  const [ajusteFactorConsume, setAjusteFactorConsume] = useState('')
  const [ajusteFactorDiscrecional, setAjusteFactorDiscrecional] = useState('')
  const [vigenciaBuroDias, setVigenciaBuroDias] = useState('')
  const [motivo, setMotivo] = useState('')

  useEffect(() => {
    if (!vigente) return
    setUmbralAprobacion(String(vigente.umbralAprobacion))
    setMinimoBaseEvaluable(String(vigente.minimoBaseEvaluable))
    setPorcentajeMaxEndeudamiento(String(vigente.porcentajeMaxEndeudamiento))
    setPorcentajeMaxComprometible(String(vigente.porcentajeMaxComprometible))
    setFactorDestinoMaximo(String(vigente.factorDestinoMaximo))
    setFactorDestinoMinimo(String(vigente.factorDestinoMinimo))
    setFactorCapacidadBase(String(vigente.factorCapacidadBase))
    setAjusteFactorAprecioGarantia(String(vigente.ajusteFactorAprecioGarantia))
    setAjusteFactorProductivo(String(vigente.ajusteFactorProductivo))
    setAjusteFactorGastosRecurrentes(String(vigente.ajusteFactorGastosRecurrentes))
    setAjusteFactorConsume(String(vigente.ajusteFactorConsume))
    setAjusteFactorDiscrecional(String(vigente.ajusteFactorDiscrecional))
    setVigenciaBuroDias(String(vigente.vigenciaBuroDias))
  }, [vigente])

  const mGuardar = useMutation({
    mutationFn: () =>
      politicaCreditoService.crearVersion({
        umbralAprobacion: Number(umbralAprobacion),
        minimoBaseEvaluable: Number(minimoBaseEvaluable),
        porcentajeMaxEndeudamiento: Number(porcentajeMaxEndeudamiento),
        porcentajeMaxComprometible: Number(porcentajeMaxComprometible),
        factorDestinoMaximo: Number(factorDestinoMaximo),
        factorDestinoMinimo: Number(factorDestinoMinimo),
        factorCapacidadBase: Number(factorCapacidadBase),
        ajusteFactorAprecioGarantia: Number(ajusteFactorAprecioGarantia),
        ajusteFactorProductivo: Number(ajusteFactorProductivo),
        ajusteFactorGastosRecurrentes: Number(ajusteFactorGastosRecurrentes),
        ajusteFactorConsume: Number(ajusteFactorConsume),
        ajusteFactorDiscrecional: Number(ajusteFactorDiscrecional),
        vigenciaBuroDias: Number(vigenciaBuroDias),
        motivo,
      }),
    onSuccess: (nueva) => {
      queryClient.setQueryData(['politica-credito', 'vigente'], nueva)
      queryClient.invalidateQueries({ queryKey: ['politica-credito', 'historial'] })
      setMotivo('')
      setError(null)
    },
    onError: (e) => setError(getApiErrorMessage(e, 'No se pudo guardar la nueva versión.')),
  })

  if (isLoading || !vigente) {
    return <p className="text-sm text-navy-500 dark:text-gray-400">Cargando política de crédito…</p>
  }

  const puedeGuardar =
    umbralAprobacion !== '' &&
    minimoBaseEvaluable !== '' &&
    porcentajeMaxEndeudamiento !== '' &&
    porcentajeMaxComprometible !== '' &&
    factorDestinoMaximo !== '' &&
    factorDestinoMinimo !== '' &&
    factorCapacidadBase !== '' &&
    ajusteFactorAprecioGarantia !== '' &&
    ajusteFactorProductivo !== '' &&
    ajusteFactorGastosRecurrentes !== '' &&
    ajusteFactorConsume !== '' &&
    ajusteFactorDiscrecional !== '' &&
    vigenciaBuroDias !== '' &&
    motivo.trim().length > 0

  return (
    <div className="flex flex-col gap-6 pb-10">
      <div className="flex items-start justify-between gap-3">
        <div>
          <h1 className="text-xl font-semibold text-navy-950 dark:text-gray-50">Política de crédito</h1>
          <p className="text-sm text-navy-500 dark:text-gray-400">
            Editando a partir de la versión vigente (v{vigente.numeroVersion}). Guardar crea una{' '}
            <strong>nueva versión</strong> y la activa — la anterior queda archivada pero conservada,
            porque las evaluaciones ya hechas la siguen referenciando y no deben cambiar.
          </p>
        </div>
        <Button variant="secondary" className="shrink-0" onClick={() => setVerHistorial(true)}>
          <History size={16} />
          Ver historial de versiones
        </Button>
      </div>

      {error && (
        <div className="flex items-center justify-between rounded-md bg-red-50 px-4 py-3 text-sm text-red-700 dark:bg-red-900/30 dark:text-red-400">
          <span>{error}</span>
          <button onClick={() => setError(null)} className="font-medium underline">cerrar</button>
        </div>
      )}

      <Card title="Capacidad de pago">
        <div className="grid grid-cols-1 gap-4 sm:grid-cols-2">
          <Input
            label="% máximo de endeudamiento sobre ingreso del grupo"
            type="number"
            step="0.01"
            value={porcentajeMaxEndeudamiento}
            onChange={(e) => setPorcentajeMaxEndeudamiento(e.target.value)}
          />
          <Input
            label="% máximo comprometible de la capacidad residual"
            type="number"
            step="0.01"
            value={porcentajeMaxComprometible}
            onChange={(e) => setPorcentajeMaxComprometible(e.target.value)}
          />
          <div>
            <Input
              label="Factor de destino máximo"
              type="number"
              step="0.0001"
              value={factorDestinoMaximo}
              onChange={(e) => setFactorDestinoMaximo(e.target.value)}
            />
            <p className="mt-1 text-xs text-navy-400 dark:text-gray-500">
              Techo del bono por destino de crédito. 1.0000 desactiva el bono.
            </p>
          </div>
          <Input
            label="Vigencia del buró (días)"
            type="number"
            value={vigenciaBuroDias}
            onChange={(e) => setVigenciaBuroDias(e.target.value)}
          />
        </div>
      </Card>

      <Card title="Factor de destino por naturaleza del bien/uso">
        <p className="mb-3 text-xs text-navy-500 dark:text-gray-400">
          Montos que suma o resta cada atributo del destino de crédito al derivar su{' '}
          <code>FactorCapacidad</code> (pantalla de Destinos de crédito). El resultado siempre
          queda acotado entre el factor mínimo y el máximo de arriba.
        </p>
        <div className="grid grid-cols-1 gap-4 sm:grid-cols-2">
          <Input
            label="Factor base"
            type="number"
            step="0.0001"
            value={factorCapacidadBase}
            onChange={(e) => setFactorCapacidadBase(e.target.value)}
          />
          <Input
            label="Factor de destino mínimo"
            type="number"
            step="0.0001"
            value={factorDestinoMinimo}
            onChange={(e) => setFactorDestinoMinimo(e.target.value)}
          />
          <div>
            <Input
              label="Ajuste: se aprecia Y sirve de garantía"
              type="number"
              step="0.0001"
              value={ajusteFactorAprecioGarantia}
              onChange={(e) => setAjusteFactorAprecioGarantia(e.target.value)}
            />
            <p className="mt-1 text-xs text-navy-400 dark:text-gray-500">Exige ambos atributos a la vez, no uno solo.</p>
          </div>
          <Input
            label="Ajuste: es productivo"
            type="number"
            step="0.0001"
            value={ajusteFactorProductivo}
            onChange={(e) => setAjusteFactorProductivo(e.target.value)}
          />
          <Input
            label="Ajuste: genera gastos recurrentes"
            type="number"
            step="0.0001"
            value={ajusteFactorGastosRecurrentes}
            onChange={(e) => setAjusteFactorGastosRecurrentes(e.target.value)}
          />
          <Input
            label="Ajuste: el bien se consume"
            type="number"
            step="0.0001"
            value={ajusteFactorConsume}
            onChange={(e) => setAjusteFactorConsume(e.target.value)}
          />
          <Input
            label="Ajuste: es discrecional"
            type="number"
            step="0.0001"
            value={ajusteFactorDiscrecional}
            onChange={(e) => setAjusteFactorDiscrecional(e.target.value)}
          />
        </div>
      </Card>

      <Card title="Evaluación">
        <div className="grid grid-cols-1 gap-4 sm:grid-cols-2">
          <Input
            label="Umbral de aprobación (%)"
            type="number"
            step="0.01"
            value={umbralAprobacion}
            onChange={(e) => setUmbralAprobacion(e.target.value)}
          />
          <div>
            <Input
              label="Mínimo de base evaluable (pts)"
              type="number"
              step="0.01"
              value={minimoBaseEvaluable}
              onChange={(e) => setMinimoBaseEvaluable(e.target.value)}
            />
            <p className="mt-1 text-xs text-navy-400 dark:text-gray-500">
              Si el máximo aplicable de la evaluación queda por debajo, no permite aprobación automática.
            </p>
          </div>
        </div>
      </Card>

      <Card title="Motivo del cambio">
        <p className="mb-2 text-xs text-navy-500 dark:text-gray-400">
          Obligatorio — queda como registro de auditoría de por qué cambió el criterio.
        </p>
        <textarea
          value={motivo}
          onChange={(e) => setMotivo(e.target.value)}
          rows={2}
          placeholder="Ej. Ajuste trimestral del tope de endeudamiento por revisión de comité de riesgo."
          className="w-full rounded-md border border-navy-200 px-3 py-2 text-sm dark:border-gray-600 dark:bg-gray-800 dark:text-gray-100"
        />
      </Card>

      <div className="flex justify-end gap-3">
        <Button disabled={!puedeGuardar || mGuardar.isPending} onClick={() => mGuardar.mutate()}>
          {mGuardar.isPending ? 'Guardando…' : 'Guardar como nueva versión y activar'}
        </Button>
      </div>

      {verHistorial && (
        <Card title="Historial de versiones">
          {!historial ? (
            <p className="text-sm text-navy-500 dark:text-gray-400">Cargando historial…</p>
          ) : (
            <div className="flex flex-col divide-y divide-navy-100 dark:divide-gray-700">
              {historial.map((p) => (
                <FilaHistorial key={p.id} politica={p} />
              ))}
            </div>
          )}
        </Card>
      )}
    </div>
  )
}

function FilaHistorial({ politica }: { politica: PoliticaCredito }) {
  return (
    <div className="flex flex-wrap items-center justify-between gap-3 py-3">
      <div>
        <p className="text-sm font-medium text-navy-900 dark:text-gray-100">
          v{politica.numeroVersion}{' '}
          {politica.esVigente && <Badge variant="success" className="ml-1">vigente</Badge>}
        </p>
        <p className="text-xs text-navy-500 dark:text-gray-400">
          Endeudamiento {politica.porcentajeMaxEndeudamiento}% · Comprometible {politica.porcentajeMaxComprometible}% ·
          Umbral {politica.umbralAprobacion}%
        </p>
        <p className="text-xs text-navy-400 dark:text-gray-500">
          Desde {formatoFecha(politica.fechaVigenciaDesde)}
          {politica.fechaVigenciaHasta && ` · hasta ${formatoFecha(politica.fechaVigenciaHasta)}`}
        </p>
      </div>
    </div>
  )
}
