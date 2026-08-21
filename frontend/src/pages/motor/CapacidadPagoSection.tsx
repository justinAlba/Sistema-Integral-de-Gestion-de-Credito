import { useMemo, useState } from 'react'
import { Badge, Card } from '../../components/ui'
import { useCapacidadPago, usePoliticaCredito } from '../../hooks/useMotorScoring'
import { calcularCapacidad } from '../../utils/motorCapacidad'
import { formatearMoneda, formatearPorcentaje } from '../../utils/format'
import type { CapacidadPago } from '../../types/motorScoring'

/**
 * Etapa 4 del flujo — capacidad de pago.
 *
 * Las casillas controlan el cálculo; el resultado se presenta como un
 * desglose de montos con nombre. Los dos topes de política muestran además
 * la fórmula con los montos reales sustituidos (p. ej. "RD$ 65,086.49 × 33%
 * = RD$ 21,478.54"), para que el analista pueda auditar el cálculo sin
 * salir de la pantalla.
 */
export function CapacidadPagoSection({ solicitudId }: { solicitudId: string }) {
  const { data: capacidadOriginal, isLoading, isError } = useCapacidadPago(solicitudId)
  const { data: politica } = usePoliticaCredito()

  const [computaPorRelacionado, setComputaPorRelacionado] = useState<Record<string, boolean>>({})
  const [consolidaPorCuenta, setConsolidaPorCuenta] = useState<Record<string, boolean>>({})

  const capacidad: CapacidadPago | undefined = useMemo(() => {
    if (!capacidadOriginal) return undefined
    return {
      ...capacidadOriginal,
      relacionados: capacidadOriginal.relacionados.map((r) => ({
        ...r,
        computaIngreso: computaPorRelacionado[r.id] ?? r.computaIngreso,
      })),
      cuentasBuro: capacidadOriginal.cuentasBuro.map((c) => ({
        ...c,
        seConsolida: consolidaPorCuenta[c.id] ?? c.seConsolida,
      })),
    }
  }, [capacidadOriginal, computaPorRelacionado, consolidaPorCuenta])

  const resultado = useMemo(
    () => (capacidad && politica ? calcularCapacidad(capacidad, politica) : undefined),
    [capacidad, politica],
  )

  if (isLoading || !capacidad || !politica || !resultado) {
    return <p className="text-sm text-navy-500 dark:text-gray-400">Cargando capacidad de pago…</p>
  }
  if (isError) {
    return (
      <p className="text-sm text-red-700 dark:text-red-400">
        No se pudo calcular la capacidad de pago de esta solicitud.
      </p>
    )
  }

  const mandaResidual = resultado.topeQueManda === 'residual'

  return (
    <div className="flex flex-col gap-6">
      <Card title="Ingresos del grupo">
        <div className="flex flex-col gap-2">
          {capacidad.relacionados.map((relacionado) => (
            <label
              key={relacionado.id}
              className="flex cursor-pointer flex-wrap items-center gap-3 rounded-md border border-navy-100 px-3 py-2 hover:bg-navy-50 dark:border-gray-700 dark:hover:bg-gray-700/40"
            >
              <input
                type="checkbox"
                checked={relacionado.computaIngreso}
                onChange={(e) =>
                  setComputaPorRelacionado((prev) => ({
                    ...prev,
                    [relacionado.id]: e.target.checked,
                  }))
                }
                className="size-4 rounded border-navy-300 text-navy-700 dark:border-gray-600"
              />
              <span className="min-w-48 flex-1 text-sm font-medium text-navy-900 dark:text-gray-100">
                {relacionado.nombre}
              </span>
              <span className="w-24 text-sm text-navy-500 dark:text-gray-400">
                {relacionado.tipoRelacionado}
              </span>
              <span className="w-36 text-right text-sm text-navy-900 dark:text-gray-100">
                {formatearMoneda(relacionado.ingresoMensual)}
              </span>
              <Badge variant={relacionado.computaIngreso ? 'success' : 'neutral'}>
                {relacionado.computaIngreso ? 'computa' : 'no computa'}
              </Badge>
            </label>
          ))}

          <div className="mt-2 flex items-center justify-between border-t border-navy-100 pt-3 dark:border-gray-700">
            <span className="text-sm font-semibold text-navy-900 dark:text-gray-100">
              Ingreso del grupo
            </span>
            <span className="text-base font-semibold text-navy-950 dark:text-gray-50">
              {formatearMoneda(resultado.ingresoGrupo)}
            </span>
          </div>
        </div>

        <p className="mt-3 text-xs text-navy-500 dark:text-gray-400">
          Un fiador puede respaldar la solicitud sin que su ingreso entre al cálculo. Si computa,
          sus deudas del buró también entran a la carga.
        </p>
      </Card>

      {capacidad.permiteReintegro && (
        <Card title="Deudas a consolidar">
          <p className="mb-3 text-xs text-navy-500 dark:text-gray-400">
            Cuentas reportadas por DataCrédito. Marque las que se cancelan con este préstamo.
          </p>
          <div className="flex flex-col gap-2">
            {capacidad.cuentasBuro.map((cuenta) => (
              <label
                key={cuenta.id}
                className="flex cursor-pointer flex-wrap items-center gap-3 rounded-md border border-navy-100 px-3 py-2 hover:bg-navy-50 dark:border-gray-700 dark:hover:bg-gray-700/40"
              >
                <input
                  type="checkbox"
                  checked={cuenta.seConsolida}
                  onChange={(e) =>
                    setConsolidaPorCuenta((prev) => ({ ...prev, [cuenta.id]: e.target.checked }))
                  }
                  className="size-4 rounded border-navy-300 text-navy-700 dark:border-gray-600"
                />
                <span className="min-w-40 flex-1 text-sm font-medium text-navy-900 dark:text-gray-100">
                  {cuenta.acreedor}
                </span>
                <span className="w-20 text-sm text-navy-500 dark:text-gray-400">
                  {cuenta.tipoProducto}
                </span>
                <span className="w-36 text-right text-sm text-navy-500 dark:text-gray-400">
                  Balance {formatearMoneda(cuenta.balanceActual, false)}
                </span>
                <span className="w-32 text-right text-sm text-navy-900 dark:text-gray-100">
                  Cuota {formatearMoneda(cuenta.cuotaMinima, false)}
                </span>
              </label>
            ))}

            <div className="mt-2 flex items-center justify-between border-t border-navy-100 pt-3 dark:border-gray-700">
              <span className="text-sm font-semibold text-navy-900 dark:text-gray-100">
                Reintegro
              </span>
              <span className="text-base font-semibold text-navy-950 dark:text-gray-50">
                {formatearMoneda(resultado.reintegro)}
              </span>
            </div>
          </div>
        </Card>
      )}

      <Card title="Resumen de capacidad">
        <dl className="flex flex-col divide-y divide-navy-100 dark:divide-gray-700">
          <FilaResumen etiqueta="Ingreso del grupo" valor={resultado.ingresoGrupo} />
          <FilaResumen etiqueta="Gastos declarados" valor={capacidad.gastosDeclarados} />
          <FilaResumen etiqueta="Carga actual (interna y buró)" valor={resultado.cargaActual} />
          <FilaResumen etiqueta="Capacidad base" valor={resultado.capacidadBase} destacada />
          <FilaResumen
            etiqueta="Tope por ratio de endeudamiento"
            detalle={`${politica.porcentajeMaxEndeudamiento}% del ingreso del grupo`}
            formula={`${formatearMoneda(resultado.ingresoGrupo)} × ${politica.porcentajeMaxEndeudamiento}% = ${formatearMoneda(resultado.topeRatio)}`}
            valor={resultado.topeRatio}
            marcada={!mandaResidual}
          />
          <FilaResumen
            etiqueta="Tope por capacidad residual"
            detalle={`${politica.porcentajeMaxComprometible}% de la capacidad disponible`}
            formula={`(${formatearMoneda(resultado.capacidadBase)} + ${formatearMoneda(resultado.reintegro)}) × ${capacidad.factorDestino} × ${politica.porcentajeMaxComprometible}% = ${formatearMoneda(resultado.topeResidual)}`}
            valor={resultado.topeResidual}
            marcada={mandaResidual}
          />
          <FilaResumen etiqueta="Cuota máxima soportable" valor={resultado.cuotaMaxima} destacada />
        </dl>

        <div className="mt-4 flex flex-wrap items-center justify-between gap-3 border-t border-navy-100 pt-4 dark:border-gray-700">
          <div>
            <p className="text-xs font-medium uppercase tracking-wide text-navy-400 dark:text-gray-500">
              Cuota solicitada
            </p>
            <p className="text-sm text-navy-900 dark:text-gray-100">
              {formatearMoneda(capacidad.cuotaSolicitada)} · endeudamiento{' '}
              {formatearPorcentaje(resultado.porcentajeEndeudamiento)}
            </p>
          </div>
          <Badge variant={resultado.cabeEnCapacidad ? 'success' : 'danger'}>
            {resultado.cabeEnCapacidad ? 'Cabe en la capacidad' : 'Excede la capacidad'}
          </Badge>
        </div>

        {capacidad.permiteReintegro && (
          <p className="mt-3 text-sm text-navy-700 dark:text-gray-300">
            Beneficio mensual de consolidar:{' '}
            <span
              className={
                resultado.beneficioConsolidacion > 0
                  ? 'font-medium text-green-700 dark:text-green-400'
                  : 'font-medium text-red-700 dark:text-red-400'
              }
            >
              {resultado.beneficioConsolidacion > 0 ? '+ ' : ''}
              {formatearMoneda(resultado.beneficioConsolidacion)}
            </span>
            {resultado.beneficioConsolidacion <= 0 && ' — no mejora el flujo con estas condiciones.'}
          </p>
        )}
      </Card>
    </div>
  )
}

interface FilaResumenProps {
  etiqueta: string
  detalle?: string
  formula?: string
  valor: number
  destacada?: boolean
  marcada?: boolean
}

function FilaResumen({ etiqueta, detalle, formula, valor, destacada = false, marcada = false }: FilaResumenProps) {
  return (
    <div className="flex items-center justify-between gap-4 py-2.5">
      <div>
        <dt
          className={
            destacada
              ? 'text-sm font-semibold text-navy-950 dark:text-gray-50'
              : 'text-sm text-navy-700 dark:text-gray-300'
          }
        >
          {etiqueta}
          {marcada && (
            <span className="ml-2 text-xs font-medium text-navy-500 dark:text-navy-400">
              (aplica)
            </span>
          )}
        </dt>
        {detalle && <dd className="text-xs text-navy-400 dark:text-gray-500">{detalle}</dd>}
        {formula && (
          <dd className="font-mono text-xs text-navy-400 dark:text-gray-500">{formula}</dd>
        )}
      </div>
      <dd
        className={
          destacada
            ? 'shrink-0 text-base font-semibold text-navy-950 dark:text-gray-50'
            : 'shrink-0 text-sm text-navy-900 dark:text-gray-100'
        }
      >
        {formatearMoneda(valor)}
      </dd>
    </div>
  )
}
