import { useState, type ReactNode } from 'react'
import { Link, useParams } from 'react-router'
import { useQuery } from '@tanstack/react-query'
import {
  ArrowLeft,
  Pencil,
  ShieldAlert,
  ShieldCheck,
  User,
  MapPin,
  Briefcase,
  Building2,
  FileText,
  History,
} from 'lucide-react'
import { Badge, Button, Card, Tabs } from '../../components/ui'
import type { TabItem } from '../../components/ui'
import { DocumentosChecklist } from '../../components/DocumentosChecklist'
import { useCliente, useHistorialCliente } from '../../hooks/useCliente'
import { useActualizarDocumento, useDocumentosCliente } from '../../hooks/useDocumentos'
import { catalogosService } from '../../services/catalogosService'
import { ClienteFormModal } from './ClienteFormModal'
import { MarcarSospechosoModal } from './MarcarSospechosoModal'
import {
  estadoCivilLabels,
  estadoClienteBadgeVariant,
  estadoClienteLabels,
  sexoLabels,
  situacionLaboralLabels,
  tipoDocumentoLabels,
  tipoPepLabels,
  tipoPersonaLabels,
  tipoRelacionEmpresaLabels,
  SituacionLaboral,
  TipoPersona,
} from '../../types/cliente'

function Campo({ label, value }: { label: string; value: ReactNode }) {
  return (
    <div>
      <dt className="text-xs font-medium uppercase tracking-wide text-navy-400 dark:text-gray-500">
        {label}
      </dt>
      <dd className="text-sm text-navy-900 dark:text-gray-100">{value ?? '—'}</dd>
    </div>
  )
}

const formatoMoneda = new Intl.NumberFormat('es-DO', {
  style: 'currency',
  currency: 'DOP',
  minimumFractionDigits: 2,
})

/**
 * Expediente del cliente — dossier de sólo lectura con 7 secciones independientes. Antes era una
 * columna de 8 Cards apiladas (scroll largo, la queja que motivó este cambio); ahora son pestañas,
 * mismo patrón y mismo `contentClassName` de alto mínimo que `ClienteFormModal` para que cambiar
 * de pestaña no achique/agrande la página.
 */
export function ClienteDetallePage() {
  const { id } = useParams<{ id: string }>()
  const { data: cliente, isLoading, isError } = useCliente(id)
  const { data: documentos, isLoading: cargandoDocumentos } = useDocumentosCliente(id)
  const { data: historial } = useHistorialCliente(id)
  const actualizarDocumento = useActualizarDocumento('cliente', id)
  const [editando, setEditando] = useState(false)
  const [marcandoSospechoso, setMarcandoSospechoso] = useState(false)
  const [tabActiva, setTabActiva] = useState('personal')

  const { data: categoriasRiesgo } = useQuery({
    queryKey: ['categorias-riesgo-cliente'],
    queryFn: () => catalogosService.categoriasRiesgoCliente(),
  })
  const { data: tiposVivienda } = useQuery({
    queryKey: ['tipos-vivienda'],
    queryFn: () => catalogosService.tiposVivienda(),
  })

  if (isLoading) {
    return <p className="text-sm text-navy-500 dark:text-gray-400">Cargando expediente…</p>
  }

  if (isError || !cliente) {
    return (
      <p className="text-sm text-red-700 dark:text-red-400">
        No se pudo cargar el expediente del cliente.
      </p>
    )
  }

  const actividad = cliente.actividadEconomica

  const tabs: TabItem[] = [
    {
      id: 'personal',
      label: 'Datos personales',
      icon: <User size={14} />,
      content: (
        <div className="flex flex-col gap-6">
          <dl className="grid grid-cols-1 gap-4 sm:grid-cols-2 lg:grid-cols-3">
            {cliente.tipoPersona === TipoPersona.Fisica && (
              <>
                <Campo label="Fecha de nacimiento" value={cliente.fechaNacimiento} />
                <Campo label="Sexo" value={cliente.sexo != null ? sexoLabels[cliente.sexo] : null} />
                <Campo label="Estado civil" value={cliente.estadoCivil != null ? estadoCivilLabels[cliente.estadoCivil] : null} />
              </>
            )}
            <Campo label="Nacionalidad" value={cliente.nacionalidad} />
            <Campo label="Teléfono" value={cliente.telefono} />
            <Campo label="Teléfono alterno" value={cliente.telefonoAlterno} />
            <Campo label="Email" value={cliente.email} />
            <Campo label="Fecha de registro" value={new Date(cliente.fechaRegistro).toLocaleString('es-DO')} />
          </dl>

          {(cliente.conyugeNombres || cliente.conyugeApellidos) && (
            <div className="border-t border-navy-100 pt-4 dark:border-gray-700">
              <p className="mb-4 text-xs font-semibold uppercase tracking-wide text-navy-500 dark:text-gray-400">
                Cónyuge
              </p>
              <dl className="grid grid-cols-1 gap-4 sm:grid-cols-2 lg:grid-cols-3">
                <Campo
                  label="Nombre completo"
                  value={`${cliente.conyugeNombres ?? ''} ${cliente.conyugeApellidos ?? ''}`.trim()}
                />
                <Campo label="Documento" value={cliente.conyugeDocumento} />
                <Campo label="Teléfono" value={cliente.conyugeTelefono} />
                <Campo label="Ocupación" value={cliente.conyugeOcupacion} />
              </dl>
            </div>
          )}
        </div>
      ),
    },
    {
      id: 'cumplimiento',
      label: 'Cumplimiento (KYC/AML)',
      icon: <ShieldCheck size={14} />,
      content: (
        <div>
          <div className="mb-4 flex items-center justify-between">
            <div>
              {cliente.enListaSospechosos && <Badge variant="danger">En lista de sospechosos AML</Badge>}
            </div>
            <Button
              variant={cliente.enListaSospechosos ? 'secondary' : 'danger'}
              className="px-2 py-1 text-xs"
              onClick={() => setMarcandoSospechoso(true)}
            >
              {cliente.enListaSospechosos ? <ShieldCheck size={14} /> : <ShieldAlert size={14} />}
              {cliente.enListaSospechosos ? 'Desmarcar sospechoso' : 'Marcar como sospechoso'}
            </Button>
          </div>
          <dl className="grid grid-cols-1 gap-4 sm:grid-cols-2 lg:grid-cols-3">
            <Campo label="RNC" value={cliente.rnc} />
            <Campo
              label="Categoría de riesgo"
              value={categoriasRiesgo?.find((c) => c.id === cliente.categoriaRiesgoId)?.nombre}
            />
            <Campo label="Límite de crédito" value={cliente.limiteCredito != null ? formatoMoneda.format(cliente.limiteCredito) : null} />
            <Campo label="Gubernamental" value={cliente.esGubernamental ? 'Sí' : 'No'} />
            <Campo
              label="PEP"
              value={
                cliente.esPep ? (
                  <span className="inline-flex items-center gap-1.5">
                    <Badge variant="warning">PEP — {cliente.tipoPep != null ? tipoPepLabels[cliente.tipoPep] : '—'}</Badge>
                    {cliente.administraFondosPublicos && <Badge variant="warning">Administra fondos públicos</Badge>}
                  </span>
                ) : (
                  'No'
                )
              }
            />
            {cliente.esPep && (
              <Campo
                label="Período de exposición"
                value={
                  cliente.fechaInicioExposicionPep || cliente.fechaFinExposicionPep
                    ? `${cliente.fechaInicioExposicionPep ?? '—'} a ${cliente.fechaFinExposicionPep ?? 'presente'}`
                    : null
                }
              />
            )}
          </dl>
        </div>
      ),
    },
    {
      id: 'localizacion',
      label: 'Localización',
      icon: <MapPin size={14} />,
      content: (
        <dl className="grid grid-cols-1 gap-4 sm:grid-cols-2 lg:grid-cols-3">
          <Campo label="Provincia" value={cliente.provincia} />
          <Campo label="Municipio" value={cliente.municipio} />
          <Campo label="Sector" value={cliente.sector} />
          <Campo label="Dirección" value={cliente.direccion} />
        </dl>
      ),
    },
    {
      id: 'actividad',
      label: 'Actividad económica',
      icon: <Briefcase size={14} />,
      content: (
        <div>
          {actividad ? (
            <dl className="grid grid-cols-1 gap-4 sm:grid-cols-2 lg:grid-cols-3">
              <Campo label="Situación laboral" value={situacionLaboralLabels[actividad.situacionLaboral]} />
              {actividad.situacionLaboral === SituacionLaboral.Empleado && (
                <>
                  <Campo label="Empresa" value={actividad.nombreEmpresaEmpleador} />
                  <Campo label="Cargo" value={actividad.cargoOcupacion} />
                  <Campo label="Tiempo laborando" value={actividad.tiempoLaborandoMeses ? `${actividad.tiempoLaborandoMeses} meses` : null} />
                </>
              )}
              {actividad.situacionLaboral === SituacionLaboral.Independiente && (
                <>
                  <Campo label="Negocio propio" value={actividad.nombreNegocioPropio} />
                  <Campo label="Tipo de negocio" value={actividad.tipoNegocio} />
                  <Campo label="Tiempo operando" value={actividad.tiempoNegocioMeses ? `${actividad.tiempoNegocioMeses} meses` : null} />
                </>
              )}
              <Campo label="Ingreso mensual" value={formatoMoneda.format(actividad.ingresoMensual)} />
              <Campo label="Otros ingresos" value={formatoMoneda.format(actividad.otrosIngresosMensuales)} />
              <Campo label="Gastos mensuales" value={formatoMoneda.format(actividad.gastosMensualesEstimados)} />
              <Campo label="Dependientes" value={actividad.cantidadDependientes} />
              <Campo
                label="Ahorros"
                value={actividad.tieneAhorros ? formatoMoneda.format(actividad.montoAhorros ?? 0) : 'No'}
              />
              <Campo
                label="Remesas"
                value={actividad.recibeRemesas ? formatoMoneda.format(actividad.montoRemesasMensual ?? 0) + ' /mes' : 'No'}
              />
            </dl>
          ) : null}
          {actividad && (
            <dl className="mt-6 grid grid-cols-1 gap-4 border-t border-navy-100 pt-4 sm:grid-cols-2 lg:grid-cols-3 dark:border-gray-700">
              <div className="sm:col-span-2 lg:col-span-3">
                <p className="text-xs font-semibold uppercase tracking-wide text-navy-500 dark:text-gray-400">
                  Patrimonio declarado
                </p>
              </div>
              <Campo label="Activo — efectivo" value={formatoMoneda.format(actividad.activoEfectivo)} />
              <Campo label="Activo — muebles" value={formatoMoneda.format(actividad.activoMueble)} />
              <Campo label="Activo — inmuebles" value={formatoMoneda.format(actividad.activoInmueble)} />
              <Campo label="Pasivo — obligatorio" value={formatoMoneda.format(actividad.pasivoObligatorio)} />
              <Campo label="Pasivo — hipotecario" value={formatoMoneda.format(actividad.pasivoHipotecario)} />
              <Campo label="Pasivo — otro" value={formatoMoneda.format(actividad.pasivoOtro)} />
              <Campo label="Gasto de vivienda" value={formatoMoneda.format(actividad.gastoVivienda)} />
              <Campo
                label="Tipo de vivienda"
                value={tiposVivienda?.find((t) => t.id === actividad.tipoViviendaId)?.nombre}
              />
            </dl>
          )}
          {!actividad && (
            <p className="text-sm text-navy-500 dark:text-gray-400">Sin datos de actividad económica.</p>
          )}
        </div>
      ),
    },
    {
      id: 'empresas',
      label: 'Empresas',
      icon: <Building2 size={14} />,
      content:
        cliente.empresasParticipacion.length === 0 ? (
          <p className="text-sm text-navy-500 dark:text-gray-400">No participa en ninguna empresa.</p>
        ) : (
          <ul className="flex flex-col gap-3">
            {cliente.empresasParticipacion.map((empresa) => (
              <li
                key={empresa.id}
                className="rounded-md border border-navy-100 p-3 text-sm dark:border-gray-700"
              >
                <p className="font-medium text-navy-900 dark:text-gray-100">
                  {empresa.nombreEmpresa}{' '}
                  <span className="font-normal text-navy-500 dark:text-gray-400">
                    ({tipoRelacionEmpresaLabels[empresa.tipoRelacion]}
                    {empresa.porcentajeParticipacion != null ? ` — ${empresa.porcentajeParticipacion}%` : ''})
                  </span>
                </p>
                {empresa.rnc && <p className="text-navy-500 dark:text-gray-400">RNC: {empresa.rnc}</p>}
                {empresa.actividadEmpresa && (
                  <p className="text-navy-500 dark:text-gray-400">{empresa.actividadEmpresa}</p>
                )}
              </li>
            ))}
          </ul>
        ),
    },
    {
      id: 'documentos',
      label: 'Documentos',
      icon: <FileText size={14} />,
      content:
        cargandoDocumentos || !documentos ? (
          <p className="text-sm text-navy-500 dark:text-gray-400">Cargando documentos…</p>
        ) : (
          <DocumentosChecklist
            documentos={documentos}
            onActualizar={(documentoId, cambios) => actualizarDocumento.mutate({ documentoId, cambios })}
          />
        ),
    },
    {
      id: 'historial',
      label: 'Historial',
      icon: <History size={14} />,
      content:
        !historial || historial.length === 0 ? (
          <p className="text-sm text-navy-500 dark:text-gray-400">Sin cambios auditados todavía.</p>
        ) : (
          <ul className="flex flex-col divide-y divide-navy-100 dark:divide-gray-700">
            {historial.map((h) => (
              <li key={h.id} className="flex flex-col gap-0.5 py-2 text-sm">
                <div className="flex items-center justify-between">
                  <span className="font-medium text-navy-900 dark:text-gray-100">{h.campo}</span>
                  <span className="text-xs text-navy-500 dark:text-gray-400">
                    {new Date(h.fecha).toLocaleString('es-DO')}
                  </span>
                </div>
                <p className="text-navy-500 dark:text-gray-400">
                  {h.valorAnterior ?? '—'} → {h.valorNuevo ?? '—'}
                  {h.motivo ? ` · ${h.motivo}` : ''}
                </p>
              </li>
            ))}
          </ul>
        ),
    },
  ]

  return (
    <div className="flex flex-col gap-6 pb-10">
      <div className="flex items-center justify-between">
        <div>
          <Link
            to="/clientes"
            className="mb-1 inline-flex items-center gap-1 text-sm text-navy-500 hover:underline dark:text-gray-400"
          >
            <ArrowLeft size={14} />
            Volver a Clientes
          </Link>
          <h1 className="text-xl font-semibold text-navy-950 dark:text-gray-50">
            {cliente.nombres} {cliente.apellidos}
          </h1>
          <div className="mt-1 flex items-center gap-2">
            <Badge variant={estadoClienteBadgeVariant[cliente.estado]}>
              {estadoClienteLabels[cliente.estado]}
            </Badge>
            <Badge variant={cliente.tipoPersona === TipoPersona.Juridica ? 'info' : 'neutral'}>
              {tipoPersonaLabels[cliente.tipoPersona]}
            </Badge>
            <span className="text-sm text-navy-500 dark:text-gray-400">
              {tipoDocumentoLabels[cliente.tipoDocumento]}: {cliente.numeroDocumento}
            </span>
          </div>
        </div>
        <Button variant="primary" onClick={() => setEditando(true)}>
          <Pencil size={16} />
          Editar
        </Button>
      </div>

      <Card>
        <Tabs tabs={tabs} value={tabActiva} onChange={setTabActiva} contentClassName="min-h-[420px]" />
      </Card>

      {editando && <ClienteFormModal clienteId={cliente.id} onClose={() => setEditando(false)} />}
      {marcandoSospechoso && (
        <MarcarSospechosoModal
          clienteId={cliente.id}
          enListaSospechosos={cliente.enListaSospechosos}
          onClose={() => setMarcandoSospechoso(false)}
        />
      )}
    </div>
  )
}
