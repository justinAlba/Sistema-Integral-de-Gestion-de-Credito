import { useState } from 'react'
import { Link } from 'react-router'
import { ArrowLeft, Ban, CircleCheck, Plus } from 'lucide-react'
import { Badge, Button, Card, Input, Select, Table, Tabs } from '../../components/ui'
import type { TableColumn } from '../../components/ui'
import { getApiErrorMessage } from '../../services/apiError'
import {
  useCargoSeguroMutations,
  useConfiguracionesCargoSeguro,
  useEmpresasProveedoras,
  useTiposCargoSeguro,
} from '../../hooks/useCargosSeguros'
import { OPCIONES_TIPO_EMPRESA } from '../../services/cargosSegurosService'
import type {
  ConfiguracionCargoSeguroApi,
  EmpresaProveedoraApi,
  TipoCargoSeguroApi,
} from '../../services/cargosSegurosService'

/**
 * Mantenimiento de cargos y seguros (ver docs/PLAN-Productos-Cargos-Roles.md §2): empresas
 * proveedoras, tipos de cargo/seguro, y la configuración en sí — el porcentaje por par
 * (tipo, empresa) que se aplica sobre el capital del préstamo y se prorratea en las cuotas.
 * Las tres pestañas alimentan, en ese orden, el selector de la tercera.
 */
export function CargosSegurosPage() {
  return (
    <div className="flex flex-col gap-4 pb-10">
      <div className="flex items-center gap-3">
        <Link to="/administracion" className="text-navy-500 hover:text-navy-800 dark:text-gray-400">
          <ArrowLeft size={20} />
        </Link>
        <div>
          <h1 className="text-xl font-semibold text-navy-950 dark:text-gray-50">Cargos y seguros</h1>
          <p className="text-sm text-navy-500 dark:text-gray-400">
            Mantenimiento del porcentaje por empresa — se aplica sobre el capital y se prorratea en las cuotas.
          </p>
        </div>
      </div>

      <Card>
        <Tabs
          tabs={[
            { id: 'configuracion', label: 'Configuración (%)', content: <ConfiguracionTab /> },
            { id: 'tipos', label: 'Tipos de cargo/seguro', content: <TiposTab /> },
            { id: 'empresas', label: 'Empresas proveedoras', content: <EmpresasTab /> },
          ]}
        />
      </Card>
    </div>
  )
}

function EmpresasTab() {
  const { data: empresas, isLoading } = useEmpresasProveedoras()
  const { crearEmpresa, cambiarEstadoEmpresa } = useCargoSeguroMutations()
  const [nombre, setNombre] = useState('')
  const [rnc, setRnc] = useState('')
  const [tipoEmpresa, setTipoEmpresa] = useState(1)
  const [error, setError] = useState<string | null>(null)

  const crear = () => {
    setError(null)
    crearEmpresa.mutate(
      { nombre: nombre.trim(), rnc: rnc.trim() || undefined, tipoEmpresa },
      {
        onSuccess: () => {
          setNombre('')
          setRnc('')
        },
        onError: (e) => setError(getApiErrorMessage(e, 'No se pudo registrar la empresa.')),
      },
    )
  }

  const columnas: TableColumn<EmpresaProveedoraApi>[] = [
    { header: 'Nombre', accessor: (e) => e.nombre },
    { header: 'RNC', accessor: (e) => e.rnc ?? '—' },
    { header: 'Tipo', accessor: (e) => e.tipoEmpresa },
    { header: 'Estado', accessor: (e) => <Badge variant={e.activo ? 'success' : 'neutral'}>{e.activo ? 'Activa' : 'Inactiva'}</Badge> },
    {
      header: '',
      className: 'text-right',
      accessor: (e) => (
        <button
          type="button"
          onClick={() => cambiarEstadoEmpresa.mutate({ id: e.id, activo: !e.activo })}
          className="inline-flex items-center gap-1 text-xs text-navy-600 hover:underline dark:text-gray-300"
        >
          {e.activo ? <Ban size={13} /> : <CircleCheck size={13} />}
          {e.activo ? 'Inactivar' : 'Activar'}
        </button>
      ),
    },
  ]

  return (
    <div className="flex flex-col gap-4">
      {error && <div className="rounded-md bg-red-50 px-3 py-2 text-sm text-red-700 dark:bg-red-900/30 dark:text-red-400">{error}</div>}
      <div className="flex flex-wrap items-end gap-3">
        <Input label="Nombre" value={nombre} onChange={(e) => setNombre(e.target.value)} placeholder="Seguros Universal, S.A." className="min-w-56" />
        <Input label="RNC (opcional)" value={rnc} onChange={(e) => setRnc(e.target.value)} className="w-40" />
        <Select label="Tipo" value={tipoEmpresa} onChange={(e) => setTipoEmpresa(Number(e.target.value))} className="w-40">
          {OPCIONES_TIPO_EMPRESA.map((o) => (
            <option key={o.value} value={o.value}>
              {o.label}
            </option>
          ))}
        </Select>
        <Button onClick={crear} disabled={!nombre.trim() || crearEmpresa.isPending}>
          <Plus size={16} />
          Registrar
        </Button>
      </div>
      <Table columns={columnas} data={empresas ?? []} keyField={(e) => e.id} emptyMessage={isLoading ? 'Cargando…' : 'No hay empresas registradas.'} />
    </div>
  )
}

function TiposTab() {
  const { data: tipos, isLoading } = useTiposCargoSeguro()
  const { crearTipo, cambiarEstadoTipo } = useCargoSeguroMutations()
  const [codigo, setCodigo] = useState('')
  const [nombre, setNombre] = useState('')
  const [esSeguro, setEsSeguro] = useState(false)
  const [error, setError] = useState<string | null>(null)

  const crear = () => {
    setError(null)
    crearTipo.mutate(
      { codigo: codigo.trim(), nombre: nombre.trim(), esSeguro },
      {
        onSuccess: () => {
          setCodigo('')
          setNombre('')
        },
        onError: (e) => setError(getApiErrorMessage(e, 'No se pudo registrar el tipo.')),
      },
    )
  }

  const columnas: TableColumn<TipoCargoSeguroApi>[] = [
    { header: 'Código', accessor: (t) => t.codigo },
    { header: 'Nombre', accessor: (t) => t.nombre },
    { header: 'Clase', accessor: (t) => <Badge variant={t.esSeguro ? 'info' : 'neutral'}>{t.esSeguro ? 'Seguro' : 'Cargo'}</Badge> },
    { header: 'Estado', accessor: (t) => <Badge variant={t.activo ? 'success' : 'neutral'}>{t.activo ? 'Activo' : 'Inactivo'}</Badge> },
    {
      header: '',
      className: 'text-right',
      accessor: (t) => (
        <button
          type="button"
          onClick={() => cambiarEstadoTipo.mutate({ id: t.id, activo: !t.activo })}
          className="inline-flex items-center gap-1 text-xs text-navy-600 hover:underline dark:text-gray-300"
        >
          {t.activo ? <Ban size={13} /> : <CircleCheck size={13} />}
          {t.activo ? 'Inactivar' : 'Activar'}
        </button>
      ),
    },
  ]

  return (
    <div className="flex flex-col gap-4">
      {error && <div className="rounded-md bg-red-50 px-3 py-2 text-sm text-red-700 dark:bg-red-900/30 dark:text-red-400">{error}</div>}
      <div className="flex flex-wrap items-end gap-3">
        <Input label="Código" value={codigo} onChange={(e) => setCodigo(e.target.value)} placeholder="GASTOS_LEGALES" className="w-48" />
        <Input label="Nombre" value={nombre} onChange={(e) => setNombre(e.target.value)} placeholder="Gastos legales / notariales" className="min-w-56" />
        <label className="mb-2 flex items-center gap-2 text-sm text-navy-800 dark:text-gray-200">
          <input type="checkbox" checked={esSeguro} onChange={(e) => setEsSeguro(e.target.checked)} />
          Es seguro
        </label>
        <Button onClick={crear} disabled={!codigo.trim() || !nombre.trim() || crearTipo.isPending}>
          <Plus size={16} />
          Registrar
        </Button>
      </div>
      <Table columns={columnas} data={tipos ?? []} keyField={(t) => t.id} emptyMessage={isLoading ? 'Cargando…' : 'No hay tipos registrados.'} />
    </div>
  )
}

function ConfiguracionTab() {
  const { data: configuraciones, isLoading } = useConfiguracionesCargoSeguro()
  const { data: tipos } = useTiposCargoSeguro()
  const { data: empresas } = useEmpresasProveedoras()
  const { crearConfiguracion, cambiarEstadoConfiguracion } = useCargoSeguroMutations()

  const [tipoCargoSeguroId, setTipoCargoSeguroId] = useState<number | ''>('')
  const [empresaProveedoraId, setEmpresaProveedoraId] = useState<number | ''>('')
  const [porcentaje, setPorcentaje] = useState('')
  const [error, setError] = useState<string | null>(null)

  const tiposActivos = (tipos ?? []).filter((t) => t.activo)
  const empresasActivas = (empresas ?? []).filter((e) => e.activo)

  const crear = () => {
    if (!tipoCargoSeguroId || !empresaProveedoraId) return
    setError(null)
    crearConfiguracion.mutate(
      { tipoCargoSeguroId, empresaProveedoraId, porcentaje: Number(porcentaje) },
      {
        onSuccess: () => setPorcentaje(''),
        onError: (e) => setError(getApiErrorMessage(e, 'No se pudo registrar la configuración.')),
      },
    )
  }

  const columnas: TableColumn<ConfiguracionCargoSeguroApi>[] = [
    { header: 'Tipo', accessor: (c) => c.tipoCargoSeguroNombre },
    { header: 'Clase', accessor: (c) => <Badge variant={c.esSeguro ? 'info' : 'neutral'}>{c.esSeguro ? 'Seguro' : 'Cargo'}</Badge> },
    { header: 'Empresa proveedora', accessor: (c) => c.empresaProveedoraNombre },
    { header: '% sobre capital', accessor: (c) => `${c.porcentaje.toFixed(2)}%` },
    { header: 'Estado', accessor: (c) => <Badge variant={c.activo ? 'success' : 'neutral'}>{c.activo ? 'Activa' : 'Inactiva'}</Badge> },
    {
      header: '',
      className: 'text-right',
      accessor: (c) => (
        <button
          type="button"
          onClick={() => cambiarEstadoConfiguracion.mutate({ id: c.id, activo: !c.activo })}
          className="inline-flex items-center gap-1 text-xs text-navy-600 hover:underline dark:text-gray-300"
        >
          {c.activo ? <Ban size={13} /> : <CircleCheck size={13} />}
          {c.activo ? 'Inactivar' : 'Activar'}
        </button>
      ),
    },
  ]

  return (
    <div className="flex flex-col gap-4">
      <p className="text-sm text-navy-500 dark:text-gray-400">
        El porcentaje se aplica una sola vez sobre el capital del préstamo y se prorratea en partes iguales entre las
        cuotas del plazo: <span className="font-mono">MontoMensual = (Capital × % / 100) / PlazoMeses</span>.
      </p>
      {error && <div className="rounded-md bg-red-50 px-3 py-2 text-sm text-red-700 dark:bg-red-900/30 dark:text-red-400">{error}</div>}
      <div className="flex flex-wrap items-end gap-3">
        <Select
          label="Tipo de cargo/seguro"
          value={tipoCargoSeguroId}
          onChange={(e) => setTipoCargoSeguroId(e.target.value ? Number(e.target.value) : '')}
          className="w-56"
        >
          <option value="">Selecciona…</option>
          {tiposActivos.map((t) => (
            <option key={t.id} value={t.id}>
              {t.nombre}
            </option>
          ))}
        </Select>
        <Select
          label="Empresa proveedora"
          value={empresaProveedoraId}
          onChange={(e) => setEmpresaProveedoraId(e.target.value ? Number(e.target.value) : '')}
          className="w-56"
        >
          <option value="">Selecciona…</option>
          {empresasActivas.map((e) => (
            <option key={e.id} value={e.id}>
              {e.nombre}
            </option>
          ))}
        </Select>
        <Input
          label="Porcentaje sobre capital (%)"
          type="number" step="0.01" min="0" max="100"
          value={porcentaje}
          onChange={(e) => setPorcentaje(e.target.value)}
          className="w-40"
        />
        <Button
          onClick={crear}
          disabled={!tipoCargoSeguroId || !empresaProveedoraId || porcentaje.trim() === '' || crearConfiguracion.isPending}
        >
          <Plus size={16} />
          Registrar
        </Button>
      </div>
      <Table
        columns={columnas}
        data={configuraciones ?? []}
        keyField={(c) => c.id}
        emptyMessage={isLoading ? 'Cargando…' : 'No hay configuraciones registradas.'}
      />
    </div>
  )
}
