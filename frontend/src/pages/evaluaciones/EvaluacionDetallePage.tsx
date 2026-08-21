import { useState } from 'react'
import type { ReactNode } from 'react'
import { Link, useParams } from 'react-router'
import { useMutation, useQuery, useQueryClient } from '@tanstack/react-query'
import { AlertTriangle, ArrowLeft, ArrowRight, Ban, CircleCheck, Landmark, ListChecks, RefreshCw, ScrollText, Wallet } from 'lucide-react'
import { Badge, Button, Card, Input, Select } from '../../components/ui'
import { useSolicitud } from '../../hooks/useSolicitud'
import { useSolicitudMutations } from '../../hooks/useSolicitudMutations'
import { getApiErrorMessage } from '../../services/apiError'
import { catalogosService } from '../../services/catalogosService'
import { BuroDetalle } from './BuroDetalle'
import { CuentasExcluidasDeCarga, DeudasAConsolidar, IngresosDelGrupo, ResumenDeCapacidad } from './CapacidadDetalle'
import { EvaluacionIndicadores } from './EvaluacionIndicadores'
import { RecomendacionDetalle } from './RecomendacionDetalle'
import { RechazarSolicitudModal } from './RechazarSolicitudModal'
import {
  buroService,
  capacidadService,
  evaluacionApiService,
  propuestaService,
  type CapacidadPago,
  type ConsultaBuro,
  type Evaluacion,
  type Propuesta,
} from '../../services/procesoEstrategicoService'
import { EstadoSolicitud, estadoSolicitudBadgeVariant, estadoSolicitudLabels } from '../../types/solicitud'

const formatoMoneda = new Intl.NumberFormat('es-DO', { style: 'currency', currency: 'DOP' })
const formatoPct = (n: number) => `${n.toFixed(2)}%`

const IDS_PESTANAS = ['buro', 'capacidad', 'evaluacion', 'recomendacion'] as const
type IdPestana = (typeof IDS_PESTANAS)[number]

/**
 * Proceso estratégico de una solicitud (Fase 12) — cuatro pestañas, igual look & feel que el
 * prototipo v2 original: Buró, Capacidad de pago, Evaluación, Recomendación. Cada una avanza
 * a la siguiente al completarse, contra la API real (fases 3-8 del backend).
 */
export function EvaluacionDetallePage() {
  const { id = '' } = useParams<{ id: string }>()
  const queryClient = useQueryClient()
  const { data: solicitud, isLoading, isError } = useSolicitud(id)
  const { aceptar, rechazar, actualizarComputaIngreso } = useSolicitudMutations()

  const [pestana, setPestana] = useState<IdPestana>('buro')
  const [criterioAnalista, setCriterioAnalista] = useState('FAVORABLE')
  const [justificacionCriterio, setJustificacionCriterio] = useState('')
  const [ajusteMonto, setAjusteMonto] = useState('')
  const [ajustePlazo, setAjustePlazo] = useState('')
  const [ajusteTasa, setAjusteTasa] = useState('')
  const [error, setError] = useState<string | null>(null)
  const [propuesta, setPropuesta] = useState<Propuesta | null>(null)
  const [cuentasAConsolidar, setCuentasAConsolidar] = useState<string[]>([])
  const [cuentasExcluidas, setCuentasExcluidas] = useState<Record<string, string>>({})
  const [mostrarAjusteManual, setMostrarAjusteManual] = useState(false)
  const [mostrarModalRechazo, setMostrarModalRechazo] = useState(false)

  const { data: destinosCredito } = useQuery({ queryKey: ['catalogos', 'destinos-credito'], queryFn: () => catalogosService.destinosCredito() })
  const { data: tiposRelacionado } = useQuery({ queryKey: ['catalogos', 'tipos-relacionado'], queryFn: () => catalogosService.tiposRelacionado() })

  const { data: consultaBuro, refetch: refrescarBuro, isFetching: refrescandoBuro } = useQuery<ConsultaBuro | null>({
    queryKey: ['buro', id],
    queryFn: () => buroService.obtenerUltima(id),
    enabled: Boolean(id),
  })
  const { data: capacidad, refetch: refrescarCapacidad, isFetching: refrescandoCapacidad } = useQuery<CapacidadPago | null>({
    queryKey: ['capacidad', id],
    queryFn: () => capacidadService.obtenerUltima(id),
    enabled: Boolean(id),
  })
  const { data: evaluacion, refetch: refrescarEvaluacion, isFetching: refrescandoEvaluacion } = useQuery<Evaluacion | null>({
    queryKey: ['evaluacion', id],
    queryFn: () => evaluacionApiService.obtenerUltima(id),
    enabled: Boolean(id),
  })

  const invalidarTodo = () => {
    queryClient.invalidateQueries({ queryKey: ['solicitudes', id] })
    queryClient.invalidateQueries({ queryKey: ['buro', id] })
    queryClient.invalidateQueries({ queryKey: ['capacidad', id] })
    queryClient.invalidateQueries({ queryKey: ['evaluacion', id] })
  }

  const mConsultarBuro = useMutation({
    mutationFn: async () => {
      if (!solicitud) throw new Error('Solicitud no cargada')
      await buroService.otorgarConsentimiento(solicitud.clienteId, id)
      return buroService.consultar(id)
    },
    onSuccess: (data) => {
      queryClient.setQueryData(['buro', id], data)
      invalidarTodo()
      setPestana('capacidad')
    },
    onError: (e) => setError(getApiErrorMessage(e, 'No se pudo consultar el buró.')),
  })

  const mCalcularCapacidad = useMutation({
    mutationFn: () =>
      capacidadService.calcular(
        id,
        cuentasAConsolidar,
        Object.entries(cuentasExcluidas).map(([cuentaBuroId, motivo]) => ({ cuentaBuroId, motivo })),
      ),
    onSuccess: (data) => {
      queryClient.setQueryData(['capacidad', id], data)
      invalidarTodo()
    },
    onError: (e) => setError(getApiErrorMessage(e, 'No se pudo calcular la capacidad de pago.')),
  })

  const mEvaluar = useMutation({
    mutationFn: () => evaluacionApiService.evaluar(id, criterioAnalista, justificacionCriterio || undefined),
    onSuccess: () => {
      invalidarTodo()
      setPestana('recomendacion')
    },
    onError: (e) => setError(getApiErrorMessage(e, 'No se pudo evaluar la solicitud.')),
  })

  const mGenerarPropuesta = useMutation({
    mutationFn: () => propuestaService.generar(id),
    onSuccess: setPropuesta,
    onError: (e) => setError(getApiErrorMessage(e, 'No se pudo generar la propuesta.')),
  })

  const mResponderPropuesta = useMutation({
    mutationFn: (respuesta: 'Acepto' | 'MantuvoLoSolicitado' | 'AjustoAMano') =>
      propuestaService.responder(
        id,
        propuesta!.id,
        respuesta,
        respuesta === 'AjustoAMano'
          ? { monto: Number(ajusteMonto), plazoMeses: Number(ajustePlazo), tasaAnual: Number(ajusteTasa) }
          : undefined,
      ),
    onSuccess: setPropuesta,
    onError: (e) => setError(getApiErrorMessage(e, 'No se pudo registrar la respuesta.')),
  })

  if (isLoading) return <p className="text-sm text-navy-500 dark:text-gray-400">Cargando…</p>
  if (isError || !solicitud) {
    return <p className="text-sm text-red-700 dark:text-red-400">No se encontró la solicitud.</p>
  }

  const condicionSolicitada = solicitud.condicionesCredito.find((c) => c.tipo === 1)
  const yaDecidida = solicitud.estado !== EstadoSolicitud.EnProceso && solicitud.estado !== EstadoSolicitud.Analisis
  const requiereRecomendacion = Boolean(evaluacion && capacidad && (!capacidad.cabeEnCapacidad || !evaluacion.aprobado))
  // Backend lo exige igual (AceptarSolicitudHandler): si hace falta recomendación, no se puede
  // aceptar sin antes resolverla (aceptarla, mantener lo solicitado o ajustarla a mano).
  const recomendacionPendiente = requiereRecomendacion && (!propuesta || propuesta.respuestaAnalista === 'Pendiente')
  const destinoPermiteReintegro = destinosCredito?.find((d) => d.id === solicitud.destinoCreditoId)?.permiteReintegro ?? false

  // Solicitud modificada (p. ej. se ajustó quién computa ingreso) DESPUÉS del último cálculo
  // archivado — capacidad y evaluación no se recalculan solas (docs/MODELO-DATOS.md §3.4: lo
  // calculado se conserva), así que se avisa para que el analista recalcule a mano.
  // Sólo aplica mientras la solicitud sigue activa: aceptar, rechazar y desembolsar también
  // tocan FechaModificacion (auditoría), así que una solicitud ya decidida siempre parecería
  // "modificada" después de su último cálculo aunque nada quede pendiente de recalcular.
  const modificadaDespuesDe = (fechaCalculoIso: string | null | undefined) =>
    Boolean(solicitud.fechaModificacion && fechaCalculoIso && new Date(solicitud.fechaModificacion) > new Date(fechaCalculoIso))
  const capacidadDesactualizada = !yaDecidida && Boolean(capacidad) && modificadaDespuesDe(capacidad?.fechaCalculo)
  const evaluacionDesactualizada = !yaDecidida && Boolean(evaluacion) && (capacidadDesactualizada || modificadaDespuesDe(evaluacion?.fechaApertura))

  const computaIngresoActual = Object.fromEntries(solicitud.relacionados.map((r) => [r.id, r.computaIngreso]))

  const handleToggleComputa = (relacionadoId: string, computaIngreso: boolean) => {
    if (!id) return
    actualizarComputaIngreso.mutate(
      { id, relacionados: [{ relacionadoId, computaIngreso }] },
      { onError: (e) => setError(getApiErrorMessage(e, 'No se pudo actualizar quién computa ingreso.')) },
    )
  }

  const tabs: { id: IdPestana; label: string; icon: ReactNode; habilitada: boolean }[] = [
    { id: 'buro', label: 'Buró (DataCrédito)', icon: <Landmark size={15} />, habilitada: true },
    { id: 'capacidad', label: 'Capacidad de pago', icon: <Wallet size={15} />, habilitada: Boolean(consultaBuro) || Boolean(capacidad) || Boolean(evaluacion) },
    { id: 'evaluacion', label: 'Evaluación', icon: <ListChecks size={15} />, habilitada: Boolean(capacidad) },
    { id: 'recomendacion', label: 'Recomendación', icon: <ScrollText size={15} />, habilitada: Boolean(evaluacion) },
  ]

  return (
    <div className="flex flex-col gap-4 pb-10">
      <div>
        <div className="flex items-center gap-3">
          <Link to="/evaluaciones" className="text-navy-500 hover:text-navy-800 dark:text-gray-400">
            <ArrowLeft size={20} />
          </Link>
          <h1 className="text-xl font-semibold text-navy-950 dark:text-gray-50">{solicitud.numeroSolicitud}</h1>
          <Badge variant={estadoSolicitudBadgeVariant[solicitud.estado]}>{estadoSolicitudLabels[solicitud.estado]}</Badge>
          <Link to={`/solicitudes/${id}`} className="ml-auto text-sm text-navy-500 hover:underline dark:text-gray-400">
            Ver solicitud completa
          </Link>
        </div>
        <p className="mt-1 text-sm text-navy-500 dark:text-gray-400">
          {solicitud.clienteNombreCompleto}
          {condicionSolicitada && ` · ${formatoMoneda.format(condicionSolicitada.monto)} a ${condicionSolicitada.plazoMeses} meses`}
        </p>
      </div>

      {error && (
        <div className="flex items-center justify-between rounded-md bg-red-50 px-4 py-3 text-sm text-red-700 dark:bg-red-900/30 dark:text-red-400">
          <span>{error}</span>
          <button onClick={() => setError(null)} className="font-medium underline">
            cerrar
          </button>
        </div>
      )}

      <div>
        <div role="tablist" className="flex gap-1 border-b border-navy-100 dark:border-gray-700">
          {tabs.map((tab) => (
            <button
              key={tab.id}
              type="button"
              role="tab"
              aria-selected={tab.id === pestana}
              disabled={!tab.habilitada}
              onClick={() => setPestana(tab.id)}
              className={`flex items-center gap-1.5 border-b-2 px-3 py-2 text-sm font-medium transition-colors -mb-px disabled:cursor-not-allowed disabled:opacity-40 ${
                tab.id === pestana
                  ? 'border-navy-800 text-navy-900 dark:border-navy-400 dark:text-gray-100'
                  : 'border-transparent text-navy-500 hover:text-navy-800 dark:text-gray-400 dark:hover:text-gray-200'
              }`}
            >
              {tab.icon}
              {tab.label}
            </button>
          ))}
        </div>

        <div className="mx-auto max-w-6xl pt-4">
          {pestana === 'buro' && (
            <Card
              actions={
                consultaBuro ? (
                  <button
                    type="button"
                    onClick={() => refrescarBuro()}
                    disabled={refrescandoBuro}
                    className="inline-flex items-center gap-1.5 text-xs text-navy-500 hover:text-navy-800 disabled:opacity-50 dark:text-gray-400 dark:hover:text-gray-200"
                  >
                    <RefreshCw size={13} className={refrescandoBuro ? 'animate-spin' : ''} />
                    Refrescar
                  </button>
                ) : undefined
              }
            >
              {consultaBuro ? (
                <div className="flex flex-col gap-4">
                  <BuroDetalle consulta={consultaBuro} />
                  <Button className="w-fit" onClick={() => setPestana('capacidad')}>
                    Avanzar a Capacidad de pago <ArrowRight size={16} />
                  </Button>
                </div>
              ) : (
                <Button onClick={() => mConsultarBuro.mutate()} disabled={mConsultarBuro.isPending || yaDecidida}>
                  {mConsultarBuro.isPending ? 'Consultando…' : 'Otorgar consentimiento y consultar buró'}
                </Button>
              )}
            </Card>
          )}

          {pestana === 'capacidad' && (
            <Card
              actions={
                capacidad ? (
                  <button
                    type="button"
                    onClick={() => refrescarCapacidad()}
                    disabled={refrescandoCapacidad}
                    className="inline-flex items-center gap-1.5 text-xs text-navy-500 hover:text-navy-800 disabled:opacity-50 dark:text-gray-400 dark:hover:text-gray-200"
                  >
                    <RefreshCw size={13} className={refrescandoCapacidad ? 'animate-spin' : ''} />
                    Refrescar
                  </button>
                ) : undefined
              }
            >
              <div className="flex flex-col gap-6">
                {capacidadDesactualizada && <BannerSolicitudModificada mensaje="Los montos de abajo son del último cálculo — recalcule para reflejarla." />}

                {capacidad && (
                  <IngresosDelGrupo
                    capacidad={capacidad}
                    tipoRelacionadoLabel={(tid) => tiposRelacionado?.find((t) => t.id === tid)?.nombre ?? '—'}
                    editable={!yaDecidida}
                    guardandoId={actualizarComputaIngreso.isPending ? actualizarComputaIngreso.variables?.relacionados[0]?.relacionadoId : null}
                    onToggleComputa={handleToggleComputa}
                    computaIngresoActual={computaIngresoActual}
                  />
                )}

                {destinoPermiteReintegro && consultaBuro && consultaBuro.cuentas.length > 0 && (
                  <DeudasAConsolidar
                    cuentas={consultaBuro.cuentas}
                    seleccionadas={cuentasAConsolidar}
                    disabled={yaDecidida}
                    reintegro={capacidad?.reintegro ?? null}
                    onToggle={(cuentaId, marcada) => {
                      setCuentasAConsolidar((prev) => (marcada ? [...prev, cuentaId] : prev.filter((c) => c !== cuentaId)))
                      // Una cuenta se consolida (se cancela) o se excluye (ya está en gastos) — no ambas a la vez.
                      if (marcada) {
                        setCuentasExcluidas((prev) => {
                          const { [cuentaId]: _quitada, ...resto } = prev
                          return resto
                        })
                      }
                    }}
                  />
                )}

                {consultaBuro && consultaBuro.cuentas.length > 0 && (
                  <CuentasExcluidasDeCarga
                    cuentas={consultaBuro.cuentas}
                    seleccionadas={cuentasExcluidas}
                    disabled={yaDecidida}
                    onToggle={(cuentaId, marcada) => {
                      setCuentasExcluidas((prev) => {
                        if (!marcada) {
                          const { [cuentaId]: _quitada, ...resto } = prev
                          return resto
                        }
                        return { ...prev, [cuentaId]: prev[cuentaId] ?? '' }
                      })
                      // No puede estar a la vez marcada para consolidar.
                      if (marcada) {
                        setCuentasAConsolidar((prev) => prev.filter((c) => c !== cuentaId))
                      }
                    }}
                    onMotivoChange={(cuentaId, motivo) => setCuentasExcluidas((prev) => ({ ...prev, [cuentaId]: motivo }))}
                  />
                )}

                <Button className="w-fit" onClick={() => mCalcularCapacidad.mutate()} disabled={mCalcularCapacidad.isPending || yaDecidida || !consultaBuro}>
                  {mCalcularCapacidad.isPending
                    ? 'Calculando…'
                    : capacidad
                      ? 'Recalcular con esta selección'
                      : 'Calcular capacidad de pago'}
                </Button>

                {capacidad && (
                  <>
                    <ResumenDeCapacidad
                      capacidad={capacidad}
                      porcentajeMaxEndeudamiento={Math.round((capacidad.topeRatio / capacidad.ingresoGrupo) * 100) || 0}
                      porcentajeMaxComprometible={
                        Math.round((capacidad.topeResidual / ((capacidad.capacidadBase + capacidad.reintegro) * capacidad.factorDestinoAplicado || 1)) * 100) || 0
                      }
                      permiteReintegro={destinoPermiteReintegro}
                    />
                    <Button className="w-fit" onClick={() => setPestana('evaluacion')}>
                      Avanzar a Evaluación <ArrowRight size={16} />
                    </Button>
                  </>
                )}
              </div>
            </Card>
          )}

          {pestana === 'evaluacion' && (
            <Card
              actions={
                evaluacion ? (
                  <button
                    type="button"
                    onClick={() => refrescarEvaluacion()}
                    disabled={refrescandoEvaluacion}
                    className="inline-flex items-center gap-1.5 text-xs text-navy-500 hover:text-navy-800 disabled:opacity-50 dark:text-gray-400 dark:hover:text-gray-200"
                  >
                    <RefreshCw size={13} className={refrescandoEvaluacion ? 'animate-spin' : ''} />
                    Refrescar
                  </button>
                ) : undefined
              }
            >
              {evaluacion ? (
                <div className="flex flex-col gap-6">
                  {evaluacionDesactualizada && (
                    <BannerSolicitudModificada
                      mensaje={
                        capacidadDesactualizada
                          ? 'Recalcule primero la capacidad de pago (pestaña anterior) y vuelva a evaluar.'
                          : 'Los resultados de abajo son de la última evaluación — vuelva a evaluar para reflejarla.'
                      }
                    />
                  )}
                  <EvaluacionIndicadores solicitudId={id} evaluacion={evaluacion} />
                  {evaluacionDesactualizada && !capacidadDesactualizada ? (
                    <div className="flex flex-col gap-3 border-t border-navy-100 pt-4 dark:border-gray-700 sm:flex-row sm:items-end">
                      <Select label="Criterio del analista" value={criterioAnalista} onChange={(e) => setCriterioAnalista(e.target.value)}>
                        <option value="FAVORABLE">Favorable</option>
                        <option value="NEUTRO">Neutro</option>
                        <option value="CON_RESERVAS">Con reservas</option>
                      </Select>
                      {criterioAnalista === 'CON_RESERVAS' && (
                        <Input label="Justificación" value={justificacionCriterio} onChange={(e) => setJustificacionCriterio(e.target.value)} />
                      )}
                      <Button onClick={() => mEvaluar.mutate()} disabled={mEvaluar.isPending || yaDecidida}>
                        {mEvaluar.isPending ? 'Evaluando…' : 'Volver a evaluar'}
                      </Button>
                    </div>
                  ) : (
                    <Button className="w-fit" onClick={() => setPestana('recomendacion')} disabled={evaluacionDesactualizada}>
                      Avanzar a Recomendación <ArrowRight size={16} />
                    </Button>
                  )}
                </div>
              ) : (
                <div className="flex flex-col gap-3 sm:flex-row sm:items-end">
                  <Select label="Criterio del analista" value={criterioAnalista} onChange={(e) => setCriterioAnalista(e.target.value)}>
                    <option value="FAVORABLE">Favorable</option>
                    <option value="NEUTRO">Neutro</option>
                    <option value="CON_RESERVAS">Con reservas</option>
                  </Select>
                  {criterioAnalista === 'CON_RESERVAS' && (
                    <Input label="Justificación" value={justificacionCriterio} onChange={(e) => setJustificacionCriterio(e.target.value)} />
                  )}
                  <Button onClick={() => mEvaluar.mutate()} disabled={mEvaluar.isPending || yaDecidida}>
                    {mEvaluar.isPending ? 'Evaluando…' : 'Evaluar'}
                  </Button>
                </div>
              )}
            </Card>
          )}

          {pestana === 'recomendacion' && (
            <div className="flex flex-col gap-4">
              {evaluacion && capacidad && !requiereRecomendacion && (
                <Card title="Recomendación">
                  <p className="text-sm text-navy-700 dark:text-gray-300">
                    El socio calificó con {formatoPct(evaluacion.porcentaje)} y la cuota solicitada (
                    {formatoMoneda.format(capacidad.cuotaSolicitada)}) cabe dentro de la cuota máxima soportable (
                    {formatoMoneda.format(capacidad.cuotaMaxima)}). No hace falta una contrapropuesta: se recomienda
                    proceder con las condiciones tal como fueron solicitadas.
                  </p>
                  <div className="mt-4 flex items-center gap-6 border-t border-navy-100 pt-4 dark:border-gray-700">
                    <div className="flex items-center gap-2">
                      <span className="text-sm text-navy-500 dark:text-gray-400">Evaluación</span>
                      <Badge variant="success">Aprobado</Badge>
                    </div>
                    <div className="flex items-center gap-2">
                      <span className="text-sm text-navy-500 dark:text-gray-400">Capacidad de pago</span>
                      <Badge variant="success">Cabe en capacidad</Badge>
                    </div>
                  </div>
                </Card>
              )}

              {requiereRecomendacion && (
                <>
                  {propuesta ? (
                    <RecomendacionDetalle propuesta={propuesta} capacidad={capacidad ?? null} />
                  ) : (
                    <Card title="Contrapropuesta">
                      <Button onClick={() => mGenerarPropuesta.mutate()} disabled={mGenerarPropuesta.isPending}>
                        {mGenerarPropuesta.isPending ? 'Generando…' : 'Generar contrapropuesta'}
                      </Button>
                    </Card>
                  )}

                  {propuesta && (
                    <Card title="Decisión del analista">
                      <p className="mb-3 text-sm text-navy-500 dark:text-gray-400">
                        Toda variante queda registrada: es trazable qué se pidió, qué se recomendó y qué se aprobó.
                      </p>
                      {propuesta.respuestaAnalista === 'Pendiente' ? (
                        <div className="flex flex-col gap-3">
                          <div className="flex flex-wrap gap-2">
                            <Button onClick={() => mResponderPropuesta.mutate('Acepto')} disabled={mResponderPropuesta.isPending}>
                              Aceptar recomendación
                            </Button>
                            <Button variant="secondary" onClick={() => mResponderPropuesta.mutate('MantuvoLoSolicitado')} disabled={mResponderPropuesta.isPending}>
                              Mantener lo solicitado
                            </Button>
                            <Button variant="secondary" onClick={() => setMostrarAjusteManual((v) => !v)}>
                              Ajustar a mano
                            </Button>
                          </div>
                          {mostrarAjusteManual && (
                            <div className="flex flex-wrap items-end gap-2 border-t border-navy-100 pt-3 dark:border-gray-700">
                              <Input label="Monto ajustado" type="number" value={ajusteMonto} onChange={(e) => setAjusteMonto(e.target.value)} />
                              <Input label="Plazo (meses)" type="number" value={ajustePlazo} onChange={(e) => setAjustePlazo(e.target.value)} />
                              <Input label="Tasa anual (%)" type="number" value={ajusteTasa} onChange={(e) => setAjusteTasa(e.target.value)} />
                              <Button
                                onClick={() => mResponderPropuesta.mutate('AjustoAMano')}
                                disabled={mResponderPropuesta.isPending || !ajusteMonto || !ajustePlazo || !ajusteTasa}
                              >
                                Confirmar ajuste
                              </Button>
                            </div>
                          )}
                        </div>
                      ) : (
                        <div className="rounded-md border border-green-200 bg-green-50 px-4 py-3 text-sm text-green-900 dark:border-green-900 dark:bg-green-950/40 dark:text-green-300">
                          Respuesta registrada: {propuesta.respuestaAnalista}. La evaluación queda cerrada — continuá abajo con la decisión final sobre la solicitud.
                        </div>
                      )}
                    </Card>
                  )}
                </>
              )}

              {!yaDecidida && (
                <Card title="Decisión final sobre la solicitud">
                  {recomendacionPendiente && (
                    <p className="mb-3 text-sm text-amber-700 dark:text-amber-400">
                      Esta solicitud no cabe en capacidad o no supera el umbral de aprobación — no puede aceptarse
                      sin antes resolver la recomendación (pestaña "Recomendación"), o rechazarse si no hay
                      condición viable.
                    </p>
                  )}
                  <div className="flex flex-col gap-3 sm:flex-row sm:items-end">
                    <Button
                      variant="secondary"
                      onClick={() => aceptar.mutate(id, { onError: (e) => setError(getApiErrorMessage(e, 'No se pudo aceptar la solicitud.')) })}
                      disabled={aceptar.isPending || recomendacionPendiente}
                    >
                      <CircleCheck size={16} />
                      Aceptar
                    </Button>
                    <Button variant="danger" onClick={() => setMostrarModalRechazo(true)} disabled={rechazar.isPending}>
                      <Ban size={16} />
                      Rechazar
                    </Button>
                  </div>
                </Card>
              )}

              {mostrarModalRechazo && (
                <RechazarSolicitudModal
                  onClose={() => setMostrarModalRechazo(false)}
                  enviando={rechazar.isPending}
                  onConfirmar={(razonRechazoId, descripcion) =>
                    rechazar.mutate(
                      { id, razonRechazoId, motivo: descripcion },
                      {
                        onSuccess: () => setMostrarModalRechazo(false),
                        onError: (e) => setError(getApiErrorMessage(e, 'No se pudo rechazar la solicitud.')),
                      },
                    )
                  }
                />
              )}

              {yaDecidida && (
                <Card>
                  <p className="text-sm text-navy-700 dark:text-gray-300">
                    Esta solicitud ya tiene una decisión ({estadoSolicitudLabels[solicitud.estado]}).{' '}
                    <Link to={`/solicitudes/${id}`} className="text-navy-800 hover:underline dark:text-navy-400">
                      Ir a garantía y desembolso →
                    </Link>
                  </p>
                </Card>
              )}
            </div>
          )}
        </div>
      </div>
    </div>
  )
}

/** Aviso de que la solicitud se modificó después del último cálculo archivado de esta pestaña. */
function BannerSolicitudModificada({ mensaje }: { mensaje: string }) {
  return (
    <div className="flex items-start gap-2 rounded-md border border-amber-200 bg-amber-50 px-4 py-3 text-sm text-amber-900 dark:border-amber-900 dark:bg-amber-950/40 dark:text-amber-300">
      <AlertTriangle size={16} className="mt-0.5 shrink-0" />
      <span>
        <strong>Esta solicitud fue modificada.</strong> {mensaje}
      </span>
    </div>
  )
}
