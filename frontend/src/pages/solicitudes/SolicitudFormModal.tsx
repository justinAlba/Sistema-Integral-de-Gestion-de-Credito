import { useEffect, useRef, useState } from 'react'
import { useNavigate } from 'react-router'
import { useQuery } from '@tanstack/react-query'
import {
  Trash2,
  UserPlus,
  ShieldPlus,
  User,
  Package,
  Users,
  ShieldCheck,
  StickyNote,
  ChevronDown,
  ChevronUp,
  AlertTriangle,
} from 'lucide-react'
import { Badge, Button, Card, Input, Modal, Select, Tabs, Textarea } from '../../components/ui'
import type { TabItem } from '../../components/ui'
import { ClienteSelector, type ClienteSeleccionado } from '../../components/ClienteSelector'
import {
  GarantiaDetalleCampos,
  garantiaDetalleARequest,
  garantiaDetalleDesdeExistente,
  garantiaDetalleVacia,
  type GarantiaDetalleValue,
} from '../../components/GarantiaDetalleCampos'
import { useSolicitudMutations } from '../../hooks/useSolicitudMutations'
import { catalogosService } from '../../services/catalogosService'
import { getApiErrorMessage } from '../../services/apiError'
import { TipoCondicionCredito, type Solicitud } from '../../types/solicitud'

interface SolicitudFormModalProps {
  onClose: () => void
  /** Presente = edición de una solicitud existente; ausente = alta nueva. */
  solicitud?: Solicitud
  /**
   * La solicitud ya está en evaluación (EnProceso/Analisis): guardar deja la capacidad de pago
   * y la evaluación ya calculadas desactualizadas frente a `Solicitud.FechaModificacion` — se
   * recalculan desde la bandeja de Evaluaciones, no aquí.
   */
  avisoEvaluacionDesactualizada?: boolean
}

interface CoSolicitanteRow {
  key: number
  cliente: ClienteSeleccionado | null
  tipoRelacionadoId: number | ''
  computaIngreso: boolean
}

interface GarantiaRow {
  key: number
  tipoGarantiaId: number | ''
  grupoGarantiaId: number | ''
  descripcion: string
  valorTasado: string
  detalle: GarantiaDetalleValue
  mostrarDetalle: boolean
}

/**
 * Alta/edición de solicitud en un modal (antes vivía en la pantalla completa `/solicitudes/
 * nueva`) — mismo patrón que `ClienteFormModal`/`UsuarioModal`. Al crear con éxito navega al
 * detalle de la solicitud recién creada; al editar sólo cierra el modal (ya estamos en su
 * detalle, la invalidación de la mutación refresca in-place) — mismo patrón que `ClienteFormModal`.
 *
 * La edición reutiliza el backend `PUT /v1/solicitudes/{id}` (reemplaza condiciones/relacionados/
 * garantías por completo; válido en Temporal, Creada, EnProceso o Analisis — hasta antes de
 * Aceptar/Rechazar — ver `ActualizarSolicitudHandler`). El titular no se puede cambiar en edición
 * (el backend exige que el relacionado `EsTitular=true` coincida con `Solicitud.ClienteId`), por
 * eso se muestra fijo en vez de con `ClienteSelector`.
 *
 * Secciones en pestañas (antes una columna larga) — mismo `contentClassName` de alto mínimo que
 * `ClienteFormModal` para que cambiar de pestaña no achique/agrande el modal.
 */
export function SolicitudFormModal({ onClose, solicitud, avisoEvaluacionDesactualizada }: SolicitudFormModalProps) {
  const navigate = useNavigate()
  const { crear, actualizar } = useSolicitudMutations()
  const esEdicion = solicitud != null
  const condicionSolicitada = solicitud?.condicionesCredito.find(
    (c) => c.tipo === TipoCondicionCredito.Solicitada,
  )

  const [tabActiva, setTabActiva] = useState('titular')
  const [titular, setTitular] = useState<ClienteSeleccionado | null>(null)
  const [tipoProductoId, setTipoProductoId] = useState<number | ''>(solicitud?.tipoProductoId ?? '')
  const [destinoCreditoId, setDestinoCreditoId] = useState<number | ''>(solicitud?.destinoCreditoId ?? '')
  const [clasificacionPrestamoId, setClasificacionPrestamoId] = useState<number | ''>(
    solicitud?.clasificacionPrestamoId ?? '',
  )
  const [monto, setMonto] = useState(condicionSolicitada ? String(condicionSolicitada.monto) : '')
  const [plazoMeses, setPlazoMeses] = useState(condicionSolicitada ? String(condicionSolicitada.plazoMeses) : '')
  const [tasaAnual, setTasaAnual] = useState(condicionSolicitada ? String(condicionSolicitada.tasaAnual) : '')
  const [tasaMoratoria, setTasaMoratoria] = useState(
    condicionSolicitada ? String(condicionSolicitada.tasaMoratoria) : '3',
  )
  const [incluyeSeguro, setIncluyeSeguro] = useState(condicionSolicitada?.incluyeSeguro ?? false)
  const siguienteClave = useRef(1)
  const [coSolicitantes, setCoSolicitantes] = useState<CoSolicitanteRow[]>(() =>
    (solicitud?.relacionados ?? [])
      .filter((r) => !r.esTitular)
      .map((r) => ({
        key: siguienteClave.current++,
        cliente: { clienteId: r.clienteId, clienteNombre: r.clienteNombreCompleto, clienteDocumento: '' },
        tipoRelacionadoId: r.tipoRelacionadoId,
        computaIngreso: r.computaIngreso,
      })),
  )
  const [garantiasList, setGarantiasList] = useState<GarantiaRow[]>(() =>
    (solicitud?.garantias ?? []).map((g) => ({
      key: siguienteClave.current++,
      tipoGarantiaId: g.tipoGarantiaId,
      grupoGarantiaId: g.grupoGarantiaId,
      descripcion: g.descripcion,
      valorTasado: String(g.valorTasado),
      detalle: garantiaDetalleDesdeExistente(g),
      mostrarDetalle: false,
    })),
  )
  const [notasAdicionales, setNotasAdicionales] = useState(solicitud?.notasAdicionales ?? '')
  const [error, setError] = useState<string | null>(null)

  const { data: tiposProducto } = useQuery({
    queryKey: ['catalogos', 'tipos-producto'],
    queryFn: () => catalogosService.tiposProducto(),
  })
  const { data: destinosCredito } = useQuery({
    queryKey: ['catalogos', 'destinos-credito'],
    queryFn: () => catalogosService.destinosCredito(),
  })
  const { data: tiposRelacionado } = useQuery({
    queryKey: ['catalogos', 'tipos-relacionado'],
    queryFn: () => catalogosService.tiposRelacionado(),
  })
  const { data: tiposGarantia } = useQuery({
    queryKey: ['catalogos', 'tipos-garantia'],
    queryFn: () => catalogosService.tiposGarantia(),
  })
  const { data: gruposGarantia } = useQuery({
    queryKey: ['catalogos', 'grupos-garantia'],
    queryFn: () => catalogosService.gruposGarantia(),
  })
  const { data: clasificacionesPrestamo } = useQuery({
    queryKey: ['catalogos', 'clasificaciones-prestamo'],
    queryFn: () => catalogosService.clasificacionesPrestamo(),
  })

  const productoSeleccionado = tiposProducto?.find((p) => p.id === tipoProductoId)
  const destinoSeleccionado = destinosCredito?.find((d) => d.id === destinoCreditoId)
  const garantiaSugerida = Boolean(productoSeleccionado?.exigeGarantia || destinoSeleccionado?.requiereGarantia)

  // Al elegir producto, precarga la tasa por defecto — el analista la puede ajustar.
  useEffect(() => {
    if (productoSeleccionado && !tasaAnual) {
      setTasaAnual(String(productoSeleccionado.tasaAnualDefecto))
    }
    // eslint-disable-next-line react-hooks/exhaustive-deps
  }, [productoSeleccionado])

  function agregarCoSolicitante() {
    setCoSolicitantes((prev) => [
      ...prev,
      { key: siguienteClave.current++, cliente: null, tipoRelacionadoId: '', computaIngreso: true },
    ])
  }
  function actualizarCoSolicitante(key: number, cambios: Partial<CoSolicitanteRow>) {
    setCoSolicitantes((prev) => prev.map((fila) => (fila.key === key ? { ...fila, ...cambios } : fila)))
  }
  function quitarCoSolicitante(key: number) {
    setCoSolicitantes((prev) => prev.filter((fila) => fila.key !== key))
  }

  function agregarGarantia() {
    setGarantiasList((prev) => [
      ...prev,
      {
        key: siguienteClave.current++,
        tipoGarantiaId: '',
        grupoGarantiaId: '',
        descripcion: '',
        valorTasado: '',
        detalle: garantiaDetalleVacia(),
        mostrarDetalle: false,
      },
    ])
  }
  function actualizarGarantia(key: number, cambios: Partial<GarantiaRow>) {
    setGarantiasList((prev) => prev.map((fila) => (fila.key === key ? { ...fila, ...cambios } : fila)))
  }
  function quitarGarantia(key: number) {
    setGarantiasList((prev) => prev.filter((fila) => fila.key !== key))
  }

  async function handleSubmit(e: React.FormEvent) {
    e.preventDefault()
    setError(null)

    const tituarClienteId = esEdicion ? solicitud!.clienteId : titular?.clienteId
    if (!tituarClienteId) {
      setError('Selecciona el cliente titular.')
      setTabActiva('titular')
      return
    }
    if (!tipoProductoId || !destinoCreditoId) {
      setError('Selecciona el producto y el destino del crédito.')
      setTabActiva('producto')
      return
    }
    if (coSolicitantes.some((fila) => !fila.cliente || !fila.tipoRelacionadoId)) {
      setError('Completa el cliente y el tipo de relación de cada co-solicitante, o quítalo de la lista.')
      setTabActiva('cosolicitantes')
      return
    }
    const idsSeleccionados = [tituarClienteId, ...coSolicitantes.map((fila) => fila.cliente?.clienteId)].filter(
      Boolean,
    )
    if (new Set(idsSeleccionados).size !== idsSeleccionados.length) {
      setError('Un mismo cliente no puede aparecer dos veces en la solicitud.')
      setTabActiva('cosolicitantes')
      return
    }
    if (
      garantiasList.some(
        (fila) => !fila.tipoGarantiaId || !fila.grupoGarantiaId || !fila.descripcion || !fila.valorTasado,
      )
    ) {
      setError('Completa todos los campos de cada garantía, o quítala de la lista.')
      setTabActiva('garantias')
      return
    }

    const datosComunes = {
      tipoProductoId: Number(tipoProductoId),
      destinoCreditoId: Number(destinoCreditoId),
      clasificacionPrestamoId: clasificacionPrestamoId ? Number(clasificacionPrestamoId) : null,
      notasAdicionales: notasAdicionales || undefined,
      condiciones:
        monto && plazoMeses && tasaAnual
          ? {
              monto: Number(monto),
              plazoMeses: Number(plazoMeses),
              tasaAnual: Number(tasaAnual),
              tasaMoratoria: Number(tasaMoratoria) || 0,
              montoInicial: 0, // no se usa en el flujo — el producto no lo pide en esta etapa
              incluyeSeguro,
              comisionPorcentaje: 0,
              diasGracia: 0,
            }
          : undefined,
      relacionados: [
        { clienteId: tituarClienteId, tipoRelacionadoId: 1, esTitular: true, computaIngreso: true },
        ...coSolicitantes.map((fila) => ({
          clienteId: fila.cliente!.clienteId,
          tipoRelacionadoId: Number(fila.tipoRelacionadoId),
          esTitular: false,
          computaIngreso: fila.computaIngreso,
        })),
      ],
      garantias: garantiasList.length
        ? garantiasList.map((fila) => ({
            tipoGarantiaId: Number(fila.tipoGarantiaId),
            grupoGarantiaId: Number(fila.grupoGarantiaId),
            descripcion: fila.descripcion,
            valorTasado: Number(fila.valorTasado),
            ...garantiaDetalleARequest(fila.detalle, fila.grupoGarantiaId),
          }))
        : undefined,
    }

    try {
      if (esEdicion) {
        await actualizar.mutateAsync({ id: solicitud!.id, datos: datosComunes })
        onClose()
      } else {
        const nueva = await crear.mutateAsync({ clienteId: tituarClienteId, ...datosComunes })
        navigate(`/solicitudes/${nueva.id}`)
      }
    } catch (err) {
      setError(getApiErrorMessage(err, esEdicion ? 'No se pudo actualizar la solicitud.' : 'No se pudo crear la solicitud.'))
    }
  }

  const guardando = crear.isPending || actualizar.isPending

  const tabs: TabItem[] = [
    {
      id: 'titular',
      label: 'Titular',
      icon: <User size={14} />,
      content: esEdicion ? (
        <p className="text-sm text-navy-900 dark:text-gray-200">
          {solicitud!.clienteNombreCompleto}
          <span className="ml-2 text-xs text-navy-500 dark:text-gray-400">
            No se puede cambiar el titular de una solicitud existente.
          </span>
        </p>
      ) : (
        <ClienteSelector value={titular} onChange={setTitular} />
      ),
    },
    {
      id: 'producto',
      label: 'Producto y condiciones',
      icon: <Package size={14} />,
      content: (
        <div className="flex flex-col gap-6">
          <div>
            <div className="grid grid-cols-1 gap-4 sm:grid-cols-3">
              <Select
                label="Tipo de producto"
                value={tipoProductoId}
                onChange={(e) => setTipoProductoId(e.target.value ? Number(e.target.value) : '')}
                required
              >
                <option value="">Selecciona…</option>
                {tiposProducto?.map((p) => (
                  <option key={p.id} value={p.id}>
                    {p.nombre}
                  </option>
                ))}
              </Select>
              <Select
                label="Destino del crédito"
                value={destinoCreditoId}
                onChange={(e) => setDestinoCreditoId(e.target.value ? Number(e.target.value) : '')}
                required
              >
                <option value="">Selecciona…</option>
                {destinosCredito?.map((d) => (
                  <option key={d.id} value={d.id}>
                    {d.nombre}
                  </option>
                ))}
              </Select>
              <Select
                label="Clasificación de préstamo"
                value={clasificacionPrestamoId}
                onChange={(e) => setClasificacionPrestamoId(e.target.value ? Number(e.target.value) : '')}
              >
                <option value="">Sin clasificar</option>
                {clasificacionesPrestamo?.map((c) => (
                  <option key={c.id} value={c.id}>
                    {c.nombre}
                  </option>
                ))}
              </Select>
            </div>
            {productoSeleccionado && (
              <p className="mt-2 text-xs text-navy-500 dark:text-gray-400">
                Monto: {productoSeleccionado.montoMinimo.toLocaleString('es-DO')} –{' '}
                {productoSeleccionado.montoMaximo.toLocaleString('es-DO')} · Plazo:{' '}
                {productoSeleccionado.plazoMinimoMeses}–{productoSeleccionado.plazoMaximoMeses} meses
                {productoSeleccionado.exigeGarantia && ' · Exige garantía'}
              </p>
            )}
          </div>

          <div className="border-t border-navy-100 pt-4 dark:border-gray-700">
            <p className="mb-4 text-xs font-semibold uppercase tracking-wide text-navy-500 dark:text-gray-400">
              Condiciones solicitadas
            </p>
            <div className="grid grid-cols-1 gap-4 sm:grid-cols-3">
              <Input label="Monto" type="number" min="0" value={monto} onChange={(e) => setMonto(e.target.value)} />
              <Input
                label="Plazo (meses)"
                type="number"
                min="1"
                value={plazoMeses}
                onChange={(e) => setPlazoMeses(e.target.value)}
              />
              <Input
                label="Tasa anual (%)"
                type="number"
                step="0.01"
                min="0"
                value={tasaAnual}
                onChange={(e) => setTasaAnual(e.target.value)}
              />
              <Input
                label="Tasa moratoria (%)"
                type="number"
                step="0.01"
                min="0"
                value={tasaMoratoria}
                onChange={(e) => setTasaMoratoria(e.target.value)}
              />
              <label className="flex items-center gap-2 self-end pb-2 text-sm text-navy-900 dark:text-gray-200">
                <input
                  type="checkbox"
                  checked={incluyeSeguro}
                  onChange={(e) => setIncluyeSeguro(e.target.checked)}
                  className="h-4 w-4 rounded border-navy-300"
                />
                Incluye seguro
              </label>
            </div>
            <p className="mt-2 text-xs text-navy-500 dark:text-gray-400">
              Si se dejan en blanco, la solicitud queda como borrador (Temporal) hasta completarlas.
            </p>
          </div>
        </div>
      ),
    },
    {
      id: 'cosolicitantes',
      label: 'Co-solicitantes',
      icon: <Users size={14} />,
      content: (
        <div>
          <div className="mb-3 flex justify-end">
            <Button type="button" variant="ghost" onClick={agregarCoSolicitante} className="!px-2 !py-1 text-xs">
              <UserPlus size={14} /> Agregar
            </Button>
          </div>
          {coSolicitantes.length === 0 ? (
            <p className="text-xs text-navy-500 dark:text-gray-400">
              Opcional. Agrega codeudores o fiadores — cada uno decide si su ingreso computa para la capacidad de
              pago.
            </p>
          ) : (
            <div className="flex flex-col gap-3">
              {coSolicitantes.map((fila, i) => (
                <div key={fila.key} className="rounded-md border border-navy-100 p-3 dark:border-gray-700">
                  <div className="mb-2 flex items-center justify-between">
                    <span className="text-xs font-medium text-navy-500 dark:text-gray-400">
                      Co-solicitante {i + 1}
                    </span>
                    <button
                      type="button"
                      onClick={() => quitarCoSolicitante(fila.key)}
                      className="rounded p-1 text-navy-500 hover:bg-navy-100 dark:text-gray-400 dark:hover:bg-gray-700"
                      aria-label="Quitar co-solicitante"
                    >
                      <Trash2 size={14} />
                    </button>
                  </div>
                  <div className="grid grid-cols-1 gap-3 sm:grid-cols-3">
                    <div className="sm:col-span-2">
                      <ClienteSelector
                        value={fila.cliente}
                        onChange={(cliente) => actualizarCoSolicitante(fila.key, { cliente })}
                      />
                    </div>
                    <Select
                      label="Tipo de relación"
                      value={fila.tipoRelacionadoId}
                      onChange={(e) => {
                        const id = e.target.value ? Number(e.target.value) : ''
                        const tipo = tiposRelacionado?.find((t) => t.id === id)
                        actualizarCoSolicitante(fila.key, {
                          tipoRelacionadoId: id,
                          computaIngreso: tipo?.computaIngresoPorDefecto ?? fila.computaIngreso,
                        })
                      }}
                    >
                      <option value="">Selecciona…</option>
                      {tiposRelacionado
                        ?.filter((t) => !t.esUnicoPorSolicitud)
                        .map((t) => (
                          <option key={t.id} value={t.id}>
                            {t.nombre}
                          </option>
                        ))}
                    </Select>
                  </div>
                  <label className="mt-3 flex items-center gap-2 text-sm text-navy-900 dark:text-gray-200">
                    <input
                      type="checkbox"
                      checked={fila.computaIngreso}
                      onChange={(e) => actualizarCoSolicitante(fila.key, { computaIngreso: e.target.checked })}
                      className="h-4 w-4 rounded border-navy-300"
                    />
                    Su ingreso computa para la capacidad de pago
                  </label>
                </div>
              ))}
            </div>
          )}
        </div>
      ),
    },
    {
      id: 'garantias',
      label: 'Garantías',
      icon: <ShieldCheck size={14} />,
      content: (
        <div>
          <div className="mb-3 flex items-center justify-end gap-2">
            {garantiaSugerida && <Badge variant="warning">El producto/destino exige garantía</Badge>}
            <Button type="button" variant="ghost" onClick={agregarGarantia} className="!px-2 !py-1 text-xs">
              <ShieldPlus size={14} /> Agregar
            </Button>
          </div>
          {garantiasList.length === 0 ? (
            <p className="text-xs text-navy-500 dark:text-gray-400">
              {garantiaSugerida
                ? 'Este producto o destino suele exigir garantía — agrega al menos una antes de avanzar a evaluación.'
                : 'Opcional. Colateral ofrecido para respaldar la solicitud.'}
            </p>
          ) : (
            <div className="flex flex-col gap-3">
              {garantiasList.map((fila, i) => (
                <div key={fila.key} className="rounded-md border border-navy-100 p-3 dark:border-gray-700">
                  <div className="mb-2 flex items-center justify-between">
                    <span className="text-xs font-medium text-navy-500 dark:text-gray-400">Garantía {i + 1}</span>
                    <button
                      type="button"
                      onClick={() => quitarGarantia(fila.key)}
                      className="rounded p-1 text-navy-500 hover:bg-navy-100 dark:text-gray-400 dark:hover:bg-gray-700"
                      aria-label="Quitar garantía"
                    >
                      <Trash2 size={14} />
                    </button>
                  </div>
                  <div className="grid grid-cols-1 gap-3 sm:grid-cols-2">
                    <Select
                      label="Tipo de garantía"
                      value={fila.tipoGarantiaId}
                      onChange={(e) =>
                        actualizarGarantia(fila.key, {
                          tipoGarantiaId: e.target.value ? Number(e.target.value) : '',
                        })
                      }
                    >
                      <option value="">Selecciona…</option>
                      {tiposGarantia?.map((t) => (
                        <option key={t.id} value={t.id}>
                          {t.nombre}
                        </option>
                      ))}
                    </Select>
                    <Select
                      label="Grupo de garantía"
                      value={fila.grupoGarantiaId}
                      onChange={(e) =>
                        actualizarGarantia(fila.key, {
                          grupoGarantiaId: e.target.value ? Number(e.target.value) : '',
                        })
                      }
                    >
                      <option value="">Selecciona…</option>
                      {gruposGarantia?.map((g) => (
                        <option key={g.id} value={g.id}>
                          {g.nombre}
                        </option>
                      ))}
                    </Select>
                    <Input
                      label="Descripción"
                      value={fila.descripcion}
                      onChange={(e) => actualizarGarantia(fila.key, { descripcion: e.target.value })}
                      placeholder="Ej. Vehículo placa A123456, año 2020"
                    />
                    <Input
                      label="Valor tasado"
                      type="number"
                      min="0"
                      value={fila.valorTasado}
                      onChange={(e) => actualizarGarantia(fila.key, { valorTasado: e.target.value })}
                    />
                  </div>
                  <button
                    type="button"
                    onClick={() => actualizarGarantia(fila.key, { mostrarDetalle: !fila.mostrarDetalle })}
                    className="mt-3 flex items-center gap-1 text-xs font-medium text-navy-600 hover:underline dark:text-gray-300"
                  >
                    {fila.mostrarDetalle ? <ChevronUp size={14} /> : <ChevronDown size={14} />}
                    {fila.mostrarDetalle ? 'Ocultar detalles' : 'Más detalles (identificación, seguro, vehículo/inmueble)'}
                  </button>
                  {fila.mostrarDetalle && (
                    <div className="mt-3 border-t border-navy-100 pt-3 dark:border-gray-700">
                      <GarantiaDetalleCampos
                        value={fila.detalle}
                        onChange={(detalle) => actualizarGarantia(fila.key, { detalle })}
                        grupoGarantiaId={fila.grupoGarantiaId}
                      />
                    </div>
                  )}
                </div>
              ))}
            </div>
          )}
        </div>
      ),
    },
    {
      id: 'notas',
      label: 'Notas',
      icon: <StickyNote size={14} />,
      content: (
        <Textarea
          label="Notas adicionales"
          rows={3}
          value={notasAdicionales}
          onChange={(e) => setNotasAdicionales(e.target.value)}
        />
      ),
    },
  ]

  return (
    <Modal title={esEdicion ? `Editar ${solicitud!.numeroSolicitud}` : 'Nueva solicitud'} onClose={onClose} size="4xl">
      <form onSubmit={handleSubmit} className="flex flex-col gap-4">
        {error && (
          <div className="rounded-md bg-red-50 px-4 py-3 text-sm text-red-700 dark:bg-red-900/30 dark:text-red-400">
            {error}
          </div>
        )}

        {avisoEvaluacionDesactualizada && (
          <div className="flex items-start gap-2 rounded-md border border-amber-200 bg-amber-50 px-4 py-3 text-sm text-amber-900 dark:border-amber-900 dark:bg-amber-950/40 dark:text-amber-300">
            <AlertTriangle size={16} className="mt-0.5 shrink-0" />
            <span>
              <strong>Esta solicitud ya está en evaluación.</strong> Guardar cambios no borra la capacidad de pago
              ni la evaluación ya calculadas, pero las deja desactualizadas — recalcúlalas desde la bandeja de
              Evaluaciones después de guardar.
            </span>
          </div>
        )}

        <Card>
          <Tabs tabs={tabs} value={tabActiva} onChange={setTabActiva} contentClassName="min-h-[380px]" />
        </Card>

        <div className="flex justify-end gap-3 border-t border-navy-100 pt-4 dark:border-gray-700">
          <Button type="button" variant="secondary" onClick={onClose}>
            Cancelar
          </Button>
          <Button type="submit" variant="primary" disabled={guardando}>
            {guardando ? 'Guardando…' : esEdicion ? 'Guardar cambios' : 'Crear solicitud'}
          </Button>
        </div>
      </form>
    </Modal>
  )
}
