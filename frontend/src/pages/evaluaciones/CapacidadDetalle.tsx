import { Badge } from '../../components/ui'
import type { ConsultaBuroCuenta, CapacidadPago } from '../../services/procesoEstrategicoService'
import { tipoProductoBuroLabels } from '../../services/procesoEstrategicoService'

const formatoMoneda = new Intl.NumberFormat('es-DO', { style: 'currency', currency: 'DOP' })
const formatoPct = (n: number) => `${n.toFixed(2)}%`

/**
 * Mismo diseño que el prototipo original (`CapacidadPagoSection`), con datos reales. Los
 * montos (ingresoMensual, ingresoGrupo) vienen del último cálculo archivado de capacidad — si
 * el analista togglea "computa" aquí, esos montos quedan desactualizados hasta recalcular
 * (por eso el banner de "solicitud modificada" en la página que envuelve este componente).
 */
export function IngresosDelGrupo({
  capacidad,
  tipoRelacionadoLabel,
  editable = false,
  guardandoId,
  onToggleComputa,
  computaIngresoActual,
}: {
  capacidad: CapacidadPago
  tipoRelacionadoLabel: (id: number) => string
  /** Habilita el checkbox de "computa" — sólo con la solicitud en evaluación (EnProceso/Analisis). */
  editable?: boolean
  /** relacionadoId cuyo toggle está guardándose (deshabilita esa fila mientras tanto). */
  guardandoId?: string | null
  onToggleComputa?: (relacionadoId: string, computaIngreso: boolean) => void
  /**
   * Estado ACTUAL de ComputaIngreso por relacionadoId (desde la solicitud, no desde este
   * cálculo archivado) — si difiere de `r.computaIngreso` es que se editó después de calcular
   * y el monto de abajo todavía no lo refleja.
   */
  computaIngresoActual?: Record<string, boolean>
}) {
  return (
    <div>
      <h3 className="mb-1 text-base font-semibold text-navy-900 dark:text-gray-100">Ingresos del grupo</h3>
      <div className="flex flex-col gap-2">
        {capacidad.relacionadosIngreso.map((r) => {
          const computaAhora = computaIngresoActual?.[r.relacionadoId] ?? r.computaIngreso
          const cambioSinRecalcular = computaAhora !== r.computaIngreso
          return (
          <div
            key={r.clienteId}
            className="flex flex-wrap items-center gap-3 rounded-md border border-navy-100 px-3 py-2 dark:border-gray-700"
          >
            {editable && (
              <input
                type="checkbox"
                checked={computaAhora}
                disabled={guardandoId === r.relacionadoId}
                onChange={(e) => onToggleComputa?.(r.relacionadoId, e.target.checked)}
                className="size-4 rounded border-navy-300 text-navy-700 dark:border-gray-600"
              />
            )}
            <span className="min-w-48 flex-1 text-base font-medium text-navy-900 dark:text-gray-100">{r.nombreCompleto}</span>
            <span className="w-32 text-base text-navy-500 dark:text-gray-400">{tipoRelacionadoLabel(r.tipoRelacionadoId)}</span>
            <span className="w-36 text-right text-base text-navy-900 dark:text-gray-100">{formatoMoneda.format(r.ingresoMensual)}</span>
            <Badge variant={computaAhora ? 'success' : 'neutral'}>{computaAhora ? 'computa' : 'no computa'}</Badge>
            {cambioSinRecalcular && (
              <span className="w-full text-xs text-amber-700 dark:text-amber-400">
                Cambió desde el último cálculo — el monto de arriba todavía no lo refleja.
              </span>
            )}
          </div>
          )
        })}

        <div className="mt-2 flex items-center justify-between border-t border-navy-100 pt-3 dark:border-gray-700">
          <span className="text-base font-semibold text-navy-900 dark:text-gray-100">Ingreso del grupo</span>
          <span className="text-base font-semibold text-navy-950 dark:text-gray-50">{formatoMoneda.format(capacidad.ingresoGrupo)}</span>
        </div>
      </div>
      <p className="mt-3 text-sm text-navy-500 dark:text-gray-400">
        {editable
          ? 'Un fiador puede respaldar la solicitud sin que su ingreso entre al cálculo. Si desmarca o marca a alguien aquí, recalcule la capacidad de pago abajo para que el monto refleje el cambio.'
          : 'Quién computa se define al armar la solicitud (etapa de relacionados) — un fiador puede respaldar sin que su ingreso entre al cálculo.'}
      </p>
    </div>
  )
}

export function DeudasAConsolidar({
  cuentas,
  seleccionadas,
  onToggle,
  disabled,
  reintegro,
}: {
  cuentas: ConsultaBuroCuenta[]
  seleccionadas: string[]
  onToggle: (cuentaId: string, marcada: boolean) => void
  disabled: boolean
  reintegro: number | null
}) {
  return (
    <div>
      <h3 className="mb-1 text-base font-semibold text-navy-900 dark:text-gray-100">Deudas a consolidar</h3>
      <p className="mb-3 text-sm text-navy-500 dark:text-gray-400">
        Cuentas reportadas por el buró (pestaña anterior). Marca las que se cancelan con este préstamo.
      </p>
      <div className="flex flex-col gap-2">
        {cuentas.map((cuenta) => (
          <label
            key={cuenta.id}
            className="flex cursor-pointer flex-wrap items-center gap-3 rounded-md border border-navy-100 px-3 py-2 hover:bg-navy-50 dark:border-gray-700 dark:hover:bg-gray-700/40"
          >
            <input
              type="checkbox"
              checked={seleccionadas.includes(cuenta.id)}
              disabled={disabled}
              onChange={(e) => onToggle(cuenta.id, e.target.checked)}
              className="size-4 rounded border-navy-300 text-navy-700 dark:border-gray-600"
            />
            <span className="min-w-40 flex-1 text-base font-medium text-navy-900 dark:text-gray-100">{cuenta.acreedorNombre}</span>
            <span className="w-32 text-base text-navy-500 dark:text-gray-400">{tipoProductoBuroLabels[cuenta.tipoProducto]}</span>
            <span className="w-36 text-right text-base text-navy-500 dark:text-gray-400">
              Balance {formatoMoneda.format(cuenta.balanceActual)}
            </span>
            <span className="w-32 text-right text-base text-navy-900 dark:text-gray-100">Cuota {formatoMoneda.format(cuenta.cuotaMinima)}</span>
          </label>
        ))}

        {reintegro !== null && (
          <div className="mt-2 flex items-center justify-between border-t border-navy-100 pt-3 dark:border-gray-700">
            <span className="text-base font-semibold text-navy-900 dark:text-gray-100">Reintegro</span>
            <span className="text-base font-semibold text-navy-950 dark:text-gray-50">{formatoMoneda.format(reintegro)}</span>
          </div>
        )}
      </div>
    </div>
  )
}

/**
 * Cuentas del buró que ya están reflejadas en los gastos declarados del expediente (un
 * préstamo o un pago de telecom que el cliente ya declaró a mano) — se excluyen de la carga
 * externa para no restarlas dos veces. Distinto de "Deudas a consolidar": esa deuda sigue
 * viva, sólo se pide no contarla aquí.
 */
export function CuentasExcluidasDeCarga({
  cuentas,
  seleccionadas,
  onToggle,
  onMotivoChange,
  disabled,
}: {
  cuentas: ConsultaBuroCuenta[]
  seleccionadas: Record<string, string>
  onToggle: (cuentaId: string, marcada: boolean) => void
  onMotivoChange: (cuentaId: string, motivo: string) => void
  disabled: boolean
}) {
  return (
    <div>
      <h3 className="mb-1 text-base font-semibold text-navy-900 dark:text-gray-100">Cuentas ya declaradas en gastos</h3>
      <p className="mb-3 text-sm text-navy-500 dark:text-gray-400">
        Marca las cuentas del buró cuya cuota el socio ya declaró en sus gastos mensuales del expediente, para no
        restarla dos veces. Requiere un motivo breve (queda auditado).
      </p>
      <div className="flex flex-col gap-2">
        {cuentas.map((cuenta) => {
          const marcada = cuenta.id in seleccionadas
          return (
            <div
              key={cuenta.id}
              className="flex flex-col gap-2 rounded-md border border-navy-100 px-3 py-2 dark:border-gray-700"
            >
              <label className="flex cursor-pointer flex-wrap items-center gap-3">
                <input
                  type="checkbox"
                  checked={marcada}
                  disabled={disabled}
                  onChange={(e) => onToggle(cuenta.id, e.target.checked)}
                  className="size-4 rounded border-navy-300 text-navy-700 dark:border-gray-600"
                />
                <span className="min-w-40 flex-1 text-base font-medium text-navy-900 dark:text-gray-100">{cuenta.acreedorNombre}</span>
                <span className="w-32 text-base text-navy-500 dark:text-gray-400">{tipoProductoBuroLabels[cuenta.tipoProducto]}</span>
                <span className="w-32 text-right text-base text-navy-900 dark:text-gray-100">Cuota {formatoMoneda.format(cuenta.cuotaMinima)}</span>
              </label>
              {marcada && (
                <input
                  type="text"
                  value={seleccionadas[cuenta.id]}
                  disabled={disabled}
                  onChange={(e) => onMotivoChange(cuenta.id, e.target.value)}
                  placeholder="Motivo (p. ej. ya declarado como gasto de telecom)"
                  className="ml-7 rounded-md border border-navy-200 px-2 py-1 text-sm text-navy-900 dark:border-gray-600 dark:bg-gray-800 dark:text-gray-100"
                />
              )}
            </div>
          )
        })}
      </div>
    </div>
  )
}

function FilaResumen({
  etiqueta,
  detalle,
  formula,
  valor,
  destacada = false,
  marcada = false,
}: {
  etiqueta: string
  detalle?: string
  formula?: string
  valor: number
  destacada?: boolean
  marcada?: boolean
}) {
  return (
    <div className="flex items-center justify-between gap-4 py-1.5">
      <div>
        <dt className={destacada ? 'text-base font-semibold text-navy-950 dark:text-gray-50' : 'text-base text-navy-700 dark:text-gray-300'}>
          {etiqueta}
          {marcada && <span className="ml-2 text-sm font-medium text-navy-500 dark:text-navy-400">(aplica)</span>}
        </dt>
        {detalle && <dd className="text-sm text-navy-400 dark:text-gray-500">{detalle}</dd>}
        {formula && <dd className="font-mono text-sm text-navy-400 dark:text-gray-500">{formula}</dd>}
      </div>
      <dd
        className={`shrink-0 text-right tabular-nums ${destacada ? 'text-base font-semibold text-navy-950 dark:text-gray-50' : 'text-base text-navy-900 dark:text-gray-100'}`}
      >
        {formatoMoneda.format(valor)}
      </dd>
    </div>
  )
}

export function ResumenDeCapacidad({
  capacidad,
  porcentajeMaxEndeudamiento,
  porcentajeMaxComprometible,
  permiteReintegro,
}: {
  capacidad: CapacidadPago
  porcentajeMaxEndeudamiento: number
  porcentajeMaxComprometible: number
  permiteReintegro: boolean
}) {
  const mandaResidual = capacidad.topeQueManda === 'Residual'

  return (
    <div>
      <h3 className="mb-2 text-base font-semibold text-navy-900 dark:text-gray-100">Resumen de capacidad</h3>
      <dl className="flex flex-col divide-y divide-navy-100 dark:divide-gray-700">
        <FilaResumen etiqueta="Ingreso del grupo" valor={capacidad.ingresoGrupo} />
        <FilaResumen etiqueta="Gastos declarados" valor={capacidad.gastosDeclarados} />
        <FilaResumen etiqueta="Carga actual (interna y buró)" valor={capacidad.cargaActual} />
        <FilaResumen etiqueta="Capacidad base" valor={capacidad.capacidadBase} destacada />
        <FilaResumen
          etiqueta="Tope por ratio de endeudamiento"
          detalle={`${porcentajeMaxEndeudamiento}% del ingreso del grupo`}
          formula={`${formatoMoneda.format(capacidad.ingresoGrupo)} × ${porcentajeMaxEndeudamiento}% = ${formatoMoneda.format(capacidad.topeRatio)}`}
          valor={capacidad.topeRatio}
          marcada={!mandaResidual}
        />
        <FilaResumen
          etiqueta="Tope por capacidad residual"
          detalle={`${porcentajeMaxComprometible}% de la capacidad disponible`}
          formula={`(${formatoMoneda.format(capacidad.capacidadBase)} + ${formatoMoneda.format(capacidad.reintegro)}) × ${capacidad.factorDestinoAplicado} × ${porcentajeMaxComprometible}% = ${formatoMoneda.format(capacidad.topeResidual)}`}
          valor={capacidad.topeResidual}
          marcada={mandaResidual}
        />
        <FilaResumen etiqueta="Cuota máxima soportable" valor={Math.max(0, capacidad.cuotaMaxima)} destacada />
      </dl>

      <div className="mt-4 flex flex-wrap items-center justify-between gap-3 border-t border-navy-100 pt-4 dark:border-gray-700">
        <div>
          <p className="text-sm font-medium uppercase tracking-wide text-navy-400 dark:text-gray-500">Cuota solicitada</p>
          <p className="text-base text-navy-900 dark:text-gray-100">
            {formatoMoneda.format(capacidad.cuotaSolicitada)} · endeudamiento {formatoPct(capacidad.porcentajeEndeudamiento)}
          </p>
        </div>
        <Badge variant={capacidad.cabeEnCapacidad ? 'success' : 'danger'}>
          {capacidad.cabeEnCapacidad ? 'Cabe en la capacidad' : 'Excede la capacidad'}
        </Badge>
      </div>

      {permiteReintegro && (
        <p className="mt-3 text-base text-navy-700 dark:text-gray-300">
          Beneficio mensual de consolidar:{' '}
          <span className={capacidad.beneficioConsolidacion > 0 ? 'font-medium text-green-700 dark:text-green-400' : 'font-medium text-red-700 dark:text-red-400'}>
            {capacidad.beneficioConsolidacion > 0 ? '+ ' : ''}
            {formatoMoneda.format(capacidad.beneficioConsolidacion)}
          </span>
          {capacidad.beneficioConsolidacion <= 0 && ' — no mejora el flujo con estas condiciones.'}
        </p>
      )}
    </div>
  )
}
