import { useMemo, useState } from 'react'
import { useForm } from 'react-hook-form'
import { zodResolver } from '@hookform/resolvers/zod'
import { Link, useParams } from 'react-router'
import { ArrowLeft, Ban, CalendarClock, Landmark, Receipt } from 'lucide-react'
import { Badge, Button, Card, Input, Select, Table, Tabs } from '../../components/ui'
import type { TableColumn } from '../../components/ui'
import { usePrestamo } from '../../hooks/usePrestamo'
import { useRegistrarPago } from '../../hooks/useRegistrarPago'
import { useDescuentosAutomaticos, useDescuentoAutomaticoMutations } from '../../hooks/useDescuentosAutomaticos'
import { registrarPagoSchema, type RegistrarPagoInput, type RegistrarPagoValues } from '../../schemas/pagoSchema'
import {
  EstadoCuota,
  MetodoPago,
  OrigenDescuento,
  estadoCuotaBadgeVariant,
  estadoCuotaLabels,
  estadoPrestamoBadgeVariant,
  estadoPrestamoLabels,
  metodoPagoLabels,
  origenDescuentoLabels,
  type Cuota,
  type DescuentoAutomatico,
} from '../../services/prestamosService'
import { getApiErrorMessage } from '../../services/apiError'

const formatoMoneda = new Intl.NumberFormat('es-DO', {
  style: 'currency',
  currency: 'DOP',
  minimumFractionDigits: 2,
})

/** Formulario de cobro — el backend aplica el monto FIFO (cuota más antigua
 * primero, mora antes que capital nuevo), no se eligen cuotas a mano. */
function FormularioPago({ prestamoId, onDone }: { prestamoId: string; onDone: () => void }) {
  const registrar = useRegistrarPago(prestamoId)
  const {
    register,
    handleSubmit,
    formState: { errors },
  } = useForm<RegistrarPagoInput, unknown, RegistrarPagoValues>({
    resolver: zodResolver(registrarPagoSchema),
    defaultValues: { metodoPago: MetodoPago.Transferencia, referencia: '' },
  })

  const onSubmit = handleSubmit((datos) => {
    registrar.mutate(
      { monto: datos.monto, metodoPago: datos.metodoPago, referencia: datos.referencia },
      { onSuccess: onDone },
    )
  })

  return (
    <form onSubmit={onSubmit} className="flex flex-col gap-4">
      <div className="grid grid-cols-1 gap-4 sm:grid-cols-3">
        <Input
          label="Monto (RD$)"
          type="number"
          step="0.01"
          {...register('monto')}
          error={errors.monto?.message}
        />
        <Select label="Método de pago" {...register('metodoPago', { valueAsNumber: true })}>
          {Object.entries(metodoPagoLabels).map(([value, label]) => (
            <option key={value} value={value}>
              {label}
            </option>
          ))}
        </Select>
        <Input label="Referencia" placeholder="No. de transacción" {...register('referencia')} />
      </div>
      {registrar.isError && (
        <p className="text-sm text-red-700 dark:text-red-400">No se pudo registrar el pago. Verifica el monto.</p>
      )}
      <div className="flex justify-end">
        <Button type="submit" disabled={registrar.isPending}>
          {registrar.isPending ? 'Registrando…' : 'Registrar pago'}
        </Button>
      </div>
    </form>
  )
}

/**
 * Configuración de débito recurrente (nómina o cuenta bancaria) sobre el préstamo. La entidad
 * está validada en el dominio contra datos reales de Advansys (`PR_DEAU`/`PR_DESC`, ~83k filas —
 * el proceso con más volumen de los analizados), pero no tenía ninguna pantalla — ver
 * docs/AUDITORIA-Capacidades-API-sin-UI.md §1.
 */
function DescuentosAutomaticosContent({ prestamoId }: { prestamoId: string }) {
  const { data: descuentos, isLoading } = useDescuentosAutomaticos(prestamoId)
  const { crear, desactivar } = useDescuentoAutomaticoMutations(prestamoId)
  const [mostrarFormulario, setMostrarFormulario] = useState(false)
  const [origen, setOrigen] = useState<OrigenDescuento>(OrigenDescuento.Nomina)
  const [nombreEmpleadorOBanco, setNombreEmpleadorOBanco] = useState('')
  const [numeroCuentaOReferencia, setNumeroCuentaOReferencia] = useState('')
  const [monto, setMonto] = useState('')
  const [fechaInicio, setFechaInicio] = useState(() => new Date().toISOString().slice(0, 10))

  const columnas: TableColumn<DescuentoAutomatico>[] = [
    { header: 'Origen', accessor: (d) => origenDescuentoLabels[d.origen] },
    { header: 'Empleador/Banco', accessor: (d) => d.nombreEmpleadorOBanco ?? '—' },
    { header: 'Cuenta/Referencia', accessor: (d) => d.numeroCuentaOReferencia ?? '—' },
    { header: 'Monto', accessor: (d) => formatoMoneda.format(d.monto) },
    { header: 'Desde', accessor: (d) => d.fechaInicio },
    {
      header: 'Estado',
      accessor: (d) => <Badge variant={d.activo ? 'success' : 'neutral'}>{d.activo ? 'Activo' : 'Inactivo'}</Badge>,
    },
    {
      header: 'Acciones',
      accessor: (d) =>
        d.activo ? (
          <Button
            className="px-2 py-1 text-xs"
            variant="secondary"
            onClick={() => desactivar.mutate(d.id)}
            disabled={desactivar.isPending}
          >
            <Ban size={14} />
            Desactivar
          </Button>
        ) : null,
    },
  ]

  return (
    <div>
      <div className="mb-4 flex justify-end">
        <Button variant="secondary" className="px-2 py-1 text-xs" onClick={() => setMostrarFormulario((v) => !v)}>
          {mostrarFormulario ? 'Cancelar' : 'Configurar débito'}
        </Button>
      </div>
      {mostrarFormulario && (
        <div className="mb-4 flex flex-wrap items-end gap-3 border-b border-navy-100 pb-4 dark:border-gray-700">
          <Select label="Origen" value={origen} onChange={(e) => setOrigen(Number(e.target.value) as OrigenDescuento)}>
            {Object.entries(origenDescuentoLabels).map(([value, label]) => (
              <option key={value} value={value}>
                {label}
              </option>
            ))}
          </Select>
          <Input
            label={origen === OrigenDescuento.Nomina ? 'Empleador' : 'Banco'}
            value={nombreEmpleadorOBanco}
            onChange={(e) => setNombreEmpleadorOBanco(e.target.value)}
          />
          <Input
            label="Cuenta/Referencia"
            value={numeroCuentaOReferencia}
            onChange={(e) => setNumeroCuentaOReferencia(e.target.value)}
          />
          <Input label="Monto (RD$)" type="number" step="0.01" min="0.01" value={monto} onChange={(e) => setMonto(e.target.value)} />
          <Input label="Fecha inicio" type="date" value={fechaInicio} onChange={(e) => setFechaInicio(e.target.value)} />
          <Button
            onClick={() =>
              crear.mutate(
                {
                  origen,
                  nombreEmpleadorOBanco: nombreEmpleadorOBanco || undefined,
                  numeroCuentaOReferencia: numeroCuentaOReferencia || undefined,
                  monto: Number(monto),
                  fechaInicio,
                },
                {
                  onSuccess: () => {
                    setMostrarFormulario(false)
                    setNombreEmpleadorOBanco('')
                    setNumeroCuentaOReferencia('')
                    setMonto('')
                  },
                },
              )
            }
            disabled={!monto || Number(monto) <= 0 || crear.isPending}
          >
            {crear.isPending ? 'Guardando…' : 'Guardar'}
          </Button>
        </div>
      )}
      {crear.isError && (
        <p className="mb-2 text-sm text-red-700 dark:text-red-400">
          {getApiErrorMessage(crear.error, 'No se pudo configurar el descuento.')}
        </p>
      )}
      {isLoading ? (
        <p className="text-sm text-navy-500 dark:text-gray-400">Cargando…</p>
      ) : !descuentos || descuentos.length === 0 ? (
        <p className="text-sm text-navy-500 dark:text-gray-400">Sin débitos automáticos configurados.</p>
      ) : (
        <Table columns={columnas} data={descuentos} keyField={(d) => d.id} />
      )}
    </div>
  )
}

export function PrestamoDetallePage() {
  const { id } = useParams<{ id: string }>()
  const { data: prestamo, isLoading, isError } = usePrestamo(id)
  const [mostrarFormularioPago, setMostrarFormularioPago] = useState(false)
  const [tabActiva, setTabActiva] = useState('amortizacion')

  const cuotasPendientes = useMemo(
    () => (prestamo?.cuotas ?? []).filter((c) => c.estado !== EstadoCuota.Pagada),
    [prestamo],
  )

  if (isLoading) {
    return <p className="text-sm text-navy-500 dark:text-gray-400">Cargando préstamo…</p>
  }
  if (isError || !prestamo || !id) {
    return <p className="text-sm text-red-700 dark:text-red-400">No se encontró el préstamo.</p>
  }

  const columnasCuotas: TableColumn<Cuota>[] = [
    { header: '#', accessor: (row) => row.numero },
    { header: 'Vencimiento', accessor: (row) => row.fechaVencimiento },
    { header: 'Capital', accessor: (row) => formatoMoneda.format(row.capital) },
    { header: 'Interés', accessor: (row) => formatoMoneda.format(row.interes) },
    { header: 'Seguro', accessor: (row) => formatoMoneda.format(row.seguro) },
    { header: 'Cargos', accessor: (row) => formatoMoneda.format(row.cargoTotal) },
    { header: 'Mora', accessor: (row) => formatoMoneda.format(row.mora) },
    { header: 'Cuota', accessor: (row) => formatoMoneda.format(row.cuotaTotal) },
    { header: 'Pagado', accessor: (row) => formatoMoneda.format(row.montoPagado) },
    { header: 'Saldo', accessor: (row) => formatoMoneda.format(row.saldoPendiente) },
    {
      header: 'Estado',
      accessor: (row) => (
        <Badge variant={estadoCuotaBadgeVariant[row.estado]}>{estadoCuotaLabels[row.estado]}</Badge>
      ),
    },
  ]

  return (
    <div className="flex flex-col gap-6 pb-10">
      <div className="flex items-start justify-between">
        <div>
          <Link
            to="/prestamos"
            className="mb-1 inline-flex items-center gap-1 text-sm text-navy-500 hover:underline dark:text-gray-400"
          >
            <ArrowLeft size={14} />
            Volver a Préstamos
          </Link>
          <div className="flex items-center gap-3">
            <h1 className="text-xl font-semibold text-navy-950 dark:text-gray-50">{prestamo.numeroPrestamo}</h1>
            <Badge variant={estadoPrestamoBadgeVariant[prestamo.estado]}>
              {estadoPrestamoLabels[prestamo.estado]}
            </Badge>
          </div>
        </div>
        {cuotasPendientes.length > 0 && (
          <Button variant="primary" onClick={() => setMostrarFormularioPago((v) => !v)}>
            {mostrarFormularioPago ? 'Cancelar' : 'Registrar pago'}
          </Button>
        )}
      </div>

      {prestamo.diasMoraActual > 0 && (
        <div className="rounded-md border border-amber-200 bg-amber-50 px-4 py-3 text-sm text-amber-900 dark:border-amber-900 dark:bg-amber-950/40 dark:text-amber-300">
          Préstamo con {prestamo.diasMoraActual} día(s) de mora en la cuota más antigua sin saldar.
        </div>
      )}

      {mostrarFormularioPago && (
        <Card title="Registrar pago">
          <FormularioPago prestamoId={id} onDone={() => setMostrarFormularioPago(false)} />
        </Card>
      )}

      <Card title="Resumen del préstamo">
        <dl className="grid grid-cols-1 gap-4 sm:grid-cols-2 lg:grid-cols-4">
          <div>
            <dt className="text-xs font-medium uppercase tracking-wide text-navy-400 dark:text-gray-500">
              Monto desembolsado
            </dt>
            <dd className="text-sm text-navy-900 dark:text-gray-100">
              {formatoMoneda.format(prestamo.montoDesembolsado)}
            </dd>
          </div>
          <div>
            <dt className="text-xs font-medium uppercase tracking-wide text-navy-400 dark:text-gray-500">
              Saldo capital
            </dt>
            <dd className="text-sm text-navy-900 dark:text-gray-100">
              {formatoMoneda.format(prestamo.saldoCapital)}
            </dd>
          </div>
          <div>
            <dt className="text-xs font-medium uppercase tracking-wide text-navy-400 dark:text-gray-500">
              Cantidad de cuotas
            </dt>
            <dd className="text-sm text-navy-900 dark:text-gray-100">{prestamo.cuotas.length}</dd>
          </div>
          <div>
            <dt className="text-xs font-medium uppercase tracking-wide text-navy-400 dark:text-gray-500">
              Días de mora
            </dt>
            <dd className="text-sm text-navy-900 dark:text-gray-100">{prestamo.diasMoraActual}</dd>
          </div>
        </dl>
      </Card>

      <Card>
        <Tabs
          tabs={[
            {
              id: 'amortizacion',
              label: 'Tabla de amortización',
              icon: <CalendarClock size={14} />,
              content: <Table columns={columnasCuotas} data={prestamo.cuotas} keyField={(row) => row.id} />,
            },
            {
              id: 'descuentos',
              label: 'Descuentos automáticos',
              icon: <Landmark size={14} />,
              content: <DescuentosAutomaticosContent prestamoId={id} />,
            },
            {
              id: 'pagos',
              label: 'Pagos registrados',
              icon: <Receipt size={14} />,
              content:
                prestamo.pagos.length === 0 ? (
                  <p className="text-sm text-navy-500 dark:text-gray-400">Sin pagos registrados aún.</p>
                ) : (
                  <ul className="flex flex-col divide-y divide-navy-100 dark:divide-gray-700">
                    {prestamo.pagos.map((pago) => (
                      <li key={pago.id} className="flex items-center justify-between gap-3 py-2 text-sm">
                        <div>
                          <p className="font-medium text-navy-900 dark:text-gray-100">
                            {formatoMoneda.format(pago.monto)}
                          </p>
                          <p className="text-navy-500 dark:text-gray-400">
                            {new Date(pago.fecha).toLocaleDateString('es-DO')} · {pago.metodoPago}
                            {pago.referencia ? ` · ${pago.referencia}` : ''}
                          </p>
                        </div>
                      </li>
                    ))}
                  </ul>
                ),
            },
          ]}
          value={tabActiva}
          onChange={setTabActiva}
          contentClassName="min-h-[360px]"
        />
      </Card>
    </div>
  )
}
