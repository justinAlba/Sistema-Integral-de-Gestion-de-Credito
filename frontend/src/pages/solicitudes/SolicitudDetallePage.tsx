import { useState } from 'react'
import { Link, useNavigate, useParams } from 'react-router'
import { useMutation, useQuery, useQueryClient } from '@tanstack/react-query'
import { ArrowLeft, PlayCircle, Pencil, FileText, Users, ShieldCheck, Banknote } from 'lucide-react'
import { Badge, Button, Card, Input, Select, Table, Tabs } from '../../components/ui'
import type { TabItem } from '../../components/ui'
import { useSolicitud } from '../../hooks/useSolicitud'
import { useSolicitudMutations } from '../../hooks/useSolicitudMutations'
import { catalogosService } from '../../services/catalogosService'
import { getApiErrorMessage } from '../../services/apiError'
import {
  desembolsoProcesoService,
  garantiaProcesoService,
} from '../../services/procesoEstrategicoService'
import {
  GarantiaDetalleCampos,
  garantiaDetalleARequest,
  garantiaDetalleVacia,
} from '../../components/GarantiaDetalleCampos'
import {
  EstadoSolicitud,
  estadoSolicitudBadgeVariant,
  estadoSolicitudLabels,
  MetodoDesembolso,
  metodoDesembolsoLabels,
  type Garantia,
} from '../../types/solicitud'
import { SolicitudFormModal } from './SolicitudFormModal'

const formatoMoneda = new Intl.NumberFormat('es-DO', { style: 'currency', currency: 'DOP' })

/** El formulario de desembolso sólo ofrece Transferencia/Efectivo — Cheque queda en el enum
 * (espejo del backend) pero no se usa en la práctica de la cooperativa. */
const metodoDesembolsoOpciones = [MetodoDesembolso.Transferencia, MetodoDesembolso.Efectivo]

/** Línea secundaria bajo la descripción de una garantía en las tablas de sólo lectura —
 * los datos estructurados de vehículo/inmueble, cuando existen (ver `GarantiaDetalleCampos`). */
function resumenGarantia(g: Garantia): string | null {
  if (g.datosVehiculo) {
    const v = g.datosVehiculo
    const partes = [
      [v.marca, v.modelo].filter(Boolean).join(' '),
      v.placa && `Placa ${v.placa}`,
      v.anio && String(v.anio),
    ].filter(Boolean)
    return partes.length ? partes.join(' · ') : null
  }
  if (g.datosInmueble) {
    const i = g.datosInmueble
    const partes = [
      i.numeroSolar && `Solar ${i.numeroSolar}`,
      i.numeroManzana && `Manzana ${i.numeroManzana}`,
      i.provinciaNombre,
    ].filter(Boolean)
    return partes.length ? partes.join(' · ') : null
  }
  return null
}

/**
 * Detalle de solicitud (Fase 12) — datos generales, condiciones, relacionados y garantías,
 * más las etapas 8-9 del flujo real (garantía y desembolso, sólo una vez Aceptada). El
 * proceso estratégico (buró, capacidad, evaluación, recomendación, decisión) vive en
 * Evaluaciones, no aquí: una solicitud "En proceso" se atiende desde esa bandeja.
 */
export function SolicitudDetallePage() {
  const { id = '' } = useParams<{ id: string }>()
  const navigate = useNavigate()
  const queryClient = useQueryClient()
  const { data: solicitud, isLoading, isError } = useSolicitud(id)
  const { iniciarProceso } = useSolicitudMutations()

  const [nuevaGarantia, setNuevaGarantia] = useState({ tipoGarantiaId: '', grupoGarantiaId: '', descripcion: '', valorTasado: '' })
  const [detalleGarantia, setDetalleGarantia] = useState(garantiaDetalleVacia())
  const [mostrarDetalleGarantia, setMostrarDetalleGarantia] = useState(false)
  const [documentacionCompleta, setDocumentacionCompleta] = useState(false)
  const [metodoDesembolso, setMetodoDesembolso] = useState<MetodoDesembolso>(MetodoDesembolso.Transferencia)
  const [cuentaDestino, setCuentaDestino] = useState('')
  const [referencia, setReferencia] = useState('')
  const [error, setError] = useState<string | null>(null)
  const [editando, setEditando] = useState(false)
  const [tabActiva, setTabActiva] = useState('general')

  const { data: tiposProducto } = useQuery({ queryKey: ['catalogos', 'tipos-producto'], queryFn: () => catalogosService.tiposProducto() })
  const { data: destinosCredito } = useQuery({ queryKey: ['catalogos', 'destinos-credito'], queryFn: () => catalogosService.destinosCredito() })
  const { data: tiposGarantia } = useQuery({ queryKey: ['catalogos', 'tipos-garantia'], queryFn: () => catalogosService.tiposGarantia() })
  const { data: gruposGarantia } = useQuery({ queryKey: ['catalogos', 'grupos-garantia'], queryFn: () => catalogosService.gruposGarantia() })
  const { data: clasificacionesPrestamo } = useQuery({
    queryKey: ['catalogos', 'clasificaciones-prestamo'],
    queryFn: () => catalogosService.clasificacionesPrestamo(),
  })
  const { data: tiposRelacionado } = useQuery({
    queryKey: ['catalogos', 'tipos-relacionado'],
    queryFn: () => catalogosService.tiposRelacionado(),
  })

  const invalidarTodo = () => queryClient.invalidateQueries({ queryKey: ['solicitudes', id] })

  const mCrearGarantia = useMutation({
    mutationFn: () =>
      garantiaProcesoService.crear(id, {
        tipoGarantiaId: Number(nuevaGarantia.tipoGarantiaId),
        grupoGarantiaId: Number(nuevaGarantia.grupoGarantiaId),
        descripcion: nuevaGarantia.descripcion,
        valorTasado: Number(nuevaGarantia.valorTasado),
        ...garantiaDetalleARequest(detalleGarantia, nuevaGarantia.grupoGarantiaId ? Number(nuevaGarantia.grupoGarantiaId) : ''),
      }),
    onSuccess: () => {
      invalidarTodo()
      setNuevaGarantia({ tipoGarantiaId: '', grupoGarantiaId: '', descripcion: '', valorTasado: '' })
      setDetalleGarantia(garantiaDetalleVacia())
      setMostrarDetalleGarantia(false)
    },
    onError: (e) => setError(getApiErrorMessage(e, 'No se pudo crear la garantía.')),
  })

  const mValidarGarantia = useMutation({
    mutationFn: (garantiaId: string) => garantiaProcesoService.validar(id, garantiaId, documentacionCompleta),
    onSuccess: invalidarTodo,
    onError: (e) => setError(getApiErrorMessage(e, 'No se pudo validar la garantía.')),
  })

  const esTransferencia = metodoDesembolso === MetodoDesembolso.Transferencia
  const mDesembolsar = useMutation({
    mutationFn: () =>
      desembolsoProcesoService.desembolsar(
        id,
        metodoDesembolso,
        esTransferencia ? cuentaDestino || undefined : undefined,
        esTransferencia ? referencia || undefined : undefined,
      ),
    onError: (e) => setError(getApiErrorMessage(e, 'No se pudo desembolsar.')),
  })

  if (isLoading) return <p className="text-sm text-navy-500 dark:text-gray-400">Cargando…</p>
  if (isError || !solicitud) {
    return <p className="text-sm text-red-700 dark:text-red-400">No se encontró la solicitud.</p>
  }

  const producto = tiposProducto?.find((p) => p.id === solicitud.tipoProductoId)
  const destino = destinosCredito?.find((d) => d.id === solicitud.destinoCreditoId)
  const clasificacion = clasificacionesPrestamo?.find((c) => c.id === solicitud.clasificacionPrestamoId)
  const condicionSolicitada = solicitud.condicionesCredito.find((c) => c.tipo === 1)
  const puedeGarantizarDesembolsar = solicitud.estado === EstadoSolicitud.Aceptada
  const exigeGarantia = producto?.exigeGarantia ?? false
  const puedeEditar =
    solicitud.estado === EstadoSolicitud.Temporal ||
    solicitud.estado === EstadoSolicitud.Creada ||
    solicitud.estado === EstadoSolicitud.EnProceso ||
    solicitud.estado === EstadoSolicitud.Analisis
  const editarInvalidaEvaluacion =
    solicitud.estado === EstadoSolicitud.EnProceso || solicitud.estado === EstadoSolicitud.Analisis
  const coSolicitantes = solicitud.relacionados.filter((r) => !r.esTitular)

  const tabs: TabItem[] = [
    {
      id: 'general',
      label: 'Datos generales',
      icon: <FileText size={14} />,
      content: (
        <div>
          <dl className="grid grid-cols-1 gap-4 text-sm sm:grid-cols-3">
            <div>
              <dt className="text-navy-500 dark:text-gray-400">Cliente</dt>
              <dd className="font-medium text-navy-950 dark:text-gray-100">{solicitud.clienteNombreCompleto}</dd>
            </div>
            <div>
              <dt className="text-navy-500 dark:text-gray-400">Producto</dt>
              <dd className="font-medium text-navy-950 dark:text-gray-100">{producto?.nombre ?? '—'}</dd>
            </div>
            <div>
              <dt className="text-navy-500 dark:text-gray-400">Destino</dt>
              <dd className="font-medium text-navy-950 dark:text-gray-100">{destino?.nombre ?? '—'}</dd>
            </div>
            {condicionSolicitada && (
              <>
                <div>
                  <dt className="text-navy-500 dark:text-gray-400">Monto solicitado</dt>
                  <dd className="font-medium text-navy-950 dark:text-gray-100">{formatoMoneda.format(condicionSolicitada.monto)}</dd>
                </div>
                <div>
                  <dt className="text-navy-500 dark:text-gray-400">Plazo</dt>
                  <dd className="font-medium text-navy-950 dark:text-gray-100">{condicionSolicitada.plazoMeses} meses</dd>
                </div>
                <div>
                  <dt className="text-navy-500 dark:text-gray-400">Tasa anual</dt>
                  <dd className="font-medium text-navy-950 dark:text-gray-100">{condicionSolicitada.tasaAnual}%</dd>
                </div>
              </>
            )}
            <div>
              <dt className="text-navy-500 dark:text-gray-400">Clasificación de préstamo</dt>
              <dd className="font-medium text-navy-950 dark:text-gray-100">{clasificacion?.nombre ?? '—'}</dd>
            </div>
            {solicitud.notasAdicionales && (
              <div className="sm:col-span-3">
                <dt className="text-navy-500 dark:text-gray-400">Notas adicionales</dt>
                <dd className="font-medium text-navy-950 dark:text-gray-100">{solicitud.notasAdicionales}</dd>
              </div>
            )}
          </dl>

          {solicitud.estado === EstadoSolicitud.Creada && (
            <div className="mt-4">
              <Button variant="secondary" onClick={() => iniciarProceso.mutate(id)} disabled={iniciarProceso.isPending}>
                <PlayCircle size={16} />
                Iniciar proceso
              </Button>
            </div>
          )}

          {editarInvalidaEvaluacion && (
            <p className="mt-4 text-sm text-navy-700 dark:text-gray-300">
              El proceso de evaluación (buró, capacidad, scoring, decisión) se atiende desde la bandeja de{' '}
              <Link to={`/evaluaciones/${id}`} className="font-medium text-navy-800 hover:underline dark:text-navy-400">
                Evaluaciones
              </Link>
              . Si editas la solicitud desde aquí, la capacidad de pago y la evaluación ya calculadas quedan
              desactualizadas — esa misma bandeja avisa y deja recalcular.
            </p>
          )}

          {solicitud.motivoRechazo && (
            <p className="mt-3 text-sm text-red-700 dark:text-red-400">Motivo de rechazo: {solicitud.motivoRechazo}</p>
          )}
        </div>
      ),
    },
    {
      id: 'cosolicitantes',
      label: 'Co-solicitantes',
      icon: <Users size={14} />,
      content:
        coSolicitantes.length === 0 ? (
          <p className="text-sm text-navy-500 dark:text-gray-400">Sólo el titular — sin codeudores ni fiadores.</p>
        ) : (
          <Table
            columns={[
              { header: 'Nombre', accessor: (r) => r.clienteNombreCompleto },
              {
                header: 'Tipo de relación',
                accessor: (r) => tiposRelacionado?.find((t) => t.id === r.tipoRelacionadoId)?.nombre ?? '—',
              },
              { header: 'Computa ingreso', accessor: (r) => (r.computaIngreso ? 'Sí' : 'No') },
            ]}
            data={coSolicitantes}
            keyField={(r) => r.id}
          />
        ),
    },
    {
      id: 'garantias',
      label: 'Garantías',
      icon: <ShieldCheck size={14} />,
      content: puedeGarantizarDesembolsar ? (
        exigeGarantia ? (
          solicitud.garantias.length > 0 ? (
            <div className="flex flex-col gap-3">
              <Table
                columns={[
                  {
                    header: 'Descripción',
                    accessor: (g) => (
                      <div>
                        <p>{g.descripcion}</p>
                        {resumenGarantia(g) && (
                          <p className="text-xs text-navy-500 dark:text-gray-400">{resumenGarantia(g)}</p>
                        )}
                      </div>
                    ),
                  },
                  { header: 'Valor tasado', accessor: (g) => formatoMoneda.format(g.valorTasado) },
                  { header: 'Estado', accessor: (g) => g.estado },
                  {
                    header: 'Acciones',
                    accessor: (g) => (
                      <Button
                        className="px-2 py-1 text-xs"
                        variant="secondary"
                        onClick={() => mValidarGarantia.mutate(g.id)}
                        disabled={mValidarGarantia.isPending}
                      >
                        Validar
                      </Button>
                    ),
                  },
                ]}
                data={solicitud.garantias}
                keyField={(g) => g.id}
              />
              <label className="flex items-center gap-2 text-sm text-navy-900 dark:text-gray-200">
                <input
                  type="checkbox"
                  checked={documentacionCompleta}
                  onChange={(e) => setDocumentacionCompleta(e.target.checked)}
                  className="h-4 w-4"
                />
                Documentación completa
              </label>
            </div>
          ) : (
            <div className="flex flex-col gap-3">
              <div className="flex flex-wrap items-end gap-3">
                <Select
                  label="Tipo de garantía"
                  value={nuevaGarantia.tipoGarantiaId}
                  onChange={(e) => setNuevaGarantia((s) => ({ ...s, tipoGarantiaId: e.target.value }))}
                >
                  <option value="">Selecciona…</option>
                  {tiposGarantia?.map((t) => (
                    <option key={t.id} value={t.id}>{t.nombre}</option>
                  ))}
                </Select>
                <Select
                  label="Grupo de garantía"
                  value={nuevaGarantia.grupoGarantiaId}
                  onChange={(e) => setNuevaGarantia((s) => ({ ...s, grupoGarantiaId: e.target.value }))}
                >
                  <option value="">Selecciona…</option>
                  {gruposGarantia?.map((g) => (
                    <option key={g.id} value={g.id}>{g.nombre}</option>
                  ))}
                </Select>
                <Input
                  label="Descripción"
                  value={nuevaGarantia.descripcion}
                  onChange={(e) => setNuevaGarantia((s) => ({ ...s, descripcion: e.target.value }))}
                />
                <Input
                  label="Valor tasado"
                  type="number"
                  value={nuevaGarantia.valorTasado}
                  onChange={(e) => setNuevaGarantia((s) => ({ ...s, valorTasado: e.target.value }))}
                />
                <Button onClick={() => mCrearGarantia.mutate()} disabled={mCrearGarantia.isPending}>
                  Registrar garantía
                </Button>
              </div>
              <button
                type="button"
                onClick={() => setMostrarDetalleGarantia((v) => !v)}
                className="self-start text-xs font-medium text-navy-600 hover:underline dark:text-gray-300"
              >
                {mostrarDetalleGarantia ? 'Ocultar detalles' : 'Más detalles (identificación, seguro, vehículo/inmueble)'}
              </button>
              {mostrarDetalleGarantia && (
                <div className="rounded-md border border-navy-100 p-3 dark:border-gray-700">
                  <GarantiaDetalleCampos
                    value={detalleGarantia}
                    onChange={setDetalleGarantia}
                    grupoGarantiaId={nuevaGarantia.grupoGarantiaId ? Number(nuevaGarantia.grupoGarantiaId) : ''}
                  />
                </div>
              )}
            </div>
          )
        ) : (
          <p className="text-sm text-navy-500 dark:text-gray-400">Este producto no exige garantía.</p>
        )
      ) : solicitud.garantias.length > 0 ? (
        <Table
          columns={[
            {
              header: 'Descripción',
              accessor: (g) => (
                <div>
                  <p>{g.descripcion}</p>
                  {resumenGarantia(g) && (
                    <p className="text-xs text-navy-500 dark:text-gray-400">{resumenGarantia(g)}</p>
                  )}
                </div>
              ),
            },
            { header: 'Valor tasado', accessor: (g) => formatoMoneda.format(g.valorTasado) },
            { header: 'Estado', accessor: (g) => g.estado },
          ]}
          data={solicitud.garantias}
          keyField={(g) => g.id}
        />
      ) : (
        <p className="text-sm text-navy-500 dark:text-gray-400">
          Disponible para registrar una vez la solicitud sea aceptada.
        </p>
      ),
    },
    {
      id: 'desembolso',
      label: 'Desembolso',
      icon: <Banknote size={14} />,
      content:
        solicitud.estado === EstadoSolicitud.Desembolsada ? (
          <p className="text-sm text-navy-700 dark:text-gray-300">
            El préstamo ya se generó. Consulta el módulo de Préstamos para ver la tabla de amortización y registrar
            pagos.
          </p>
        ) : puedeGarantizarDesembolsar ? (
          <div className="flex flex-wrap items-end gap-3">
            <Select
              label="Método de desembolso"
              value={metodoDesembolso}
              onChange={(e) => {
                const valor = Number(e.target.value) as MetodoDesembolso
                setMetodoDesembolso(valor)
                if (valor !== MetodoDesembolso.Transferencia) {
                  setCuentaDestino('')
                  setReferencia('')
                }
              }}
            >
              {metodoDesembolsoOpciones.map((valor) => (
                <option key={valor} value={valor}>{metodoDesembolsoLabels[valor]}</option>
              ))}
            </Select>
            {esTransferencia && (
              <>
                <Input
                  label="Cuenta destino"
                  value={cuentaDestino}
                  onChange={(e) => setCuentaDestino(e.target.value)}
                  required
                />
                <Input
                  label="Referencia"
                  placeholder="Número de la transacción realizada"
                  value={referencia}
                  onChange={(e) => setReferencia(e.target.value)}
                  required
                />
              </>
            )}
            <Button
              onClick={async () => {
                const prestamo = await mDesembolsar.mutateAsync()
                navigate(`/prestamos/${prestamo.id}`)
              }}
              disabled={mDesembolsar.isPending || (esTransferencia && (!cuentaDestino.trim() || !referencia.trim()))}
            >
              {mDesembolsar.isPending ? 'Desembolsando…' : 'Desembolsar'}
            </Button>
          </div>
        ) : (
          <p className="text-sm text-navy-500 dark:text-gray-400">
            Disponible cuando la solicitud sea aceptada.
          </p>
        ),
    },
  ]

  return (
    <div className="flex flex-col gap-4">
      <div className="flex items-center justify-between">
        <div className="flex items-center gap-3">
          <Link to="/solicitudes" className="text-navy-500 hover:text-navy-800 dark:text-gray-400">
            <ArrowLeft size={20} />
          </Link>
          <h1 className="text-xl font-semibold text-navy-950 dark:text-gray-50">{solicitud.numeroSolicitud}</h1>
          <Badge variant={estadoSolicitudBadgeVariant[solicitud.estado]}>{estadoSolicitudLabels[solicitud.estado]}</Badge>
        </div>
        {puedeEditar && (
          <Button variant="secondary" onClick={() => setEditando(true)}>
            <Pencil size={16} />
            Editar
          </Button>
        )}
      </div>

      {error && (
        <div className="flex items-center justify-between rounded-md bg-red-50 px-4 py-3 text-sm text-red-700 dark:bg-red-900/30 dark:text-red-400">
          <span>{error}</span>
          <button onClick={() => setError(null)} className="font-medium underline">
            cerrar
          </button>
        </div>
      )}

      <Card>
        <Tabs tabs={tabs} value={tabActiva} onChange={setTabActiva} contentClassName="min-h-[280px]" />
      </Card>

      {editando && (
        <SolicitudFormModal
          solicitud={solicitud}
          avisoEvaluacionDesactualizada={editarInvalidaEvaluacion}
          onClose={() => setEditando(false)}
        />
      )}
    </div>
  )
}
