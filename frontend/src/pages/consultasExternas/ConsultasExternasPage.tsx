import { useState } from 'react'
import { Search, ShieldCheck, ShieldAlert, Landmark } from 'lucide-react'
import { Button, Card, Input } from '../../components/ui'
import {
  useConsultarBuroExterno,
  useConsultarJceExterno,
  useHistorialBuroExterno,
} from '../../hooks/useConsultasExternas'
import { getApiErrorMessage } from '../../services/apiError'
import type { ConsultaExternaBuroApi } from '../../services/consultasExternasApiTypes'
import type { ConsultaBuro } from '../../services/procesoEstrategicoService'
import { BuroDetalle } from '../evaluaciones/BuroDetalle'

/** Adapta la respuesta standalone a la forma que espera `BuroDetalle` — mismo componente que Evaluaciones. */
function aConsultaBuro(reporte: ConsultaExternaBuroApi): ConsultaBuro {
  return {
    id: reporte.id,
    clienteId: reporte.clienteId ?? '',
    solicitudId: '', // no aplica: esta consulta no está atada a una solicitud
    proveedor: reporte.proveedor,
    score: reporte.score,
    fechaConsulta: reporte.fechaConsulta,
    cantidadCuentas: reporte.cantidadCuentas,
    reutilizada: reporte.reutilizada,
    cuentas: reporte.cuentas.map((c) => ({
      id: c.id,
      acreedorId: c.acreedorId,
      acreedorNombre: c.acreedorNombre,
      tipoProducto: c.tipoProducto,
      numeroCuenta: c.numeroCuenta,
      monedaId: c.monedaId,
      limiteCredito: c.limiteCredito,
      balanceActual: c.balanceActual,
      balanceEnMora: c.balanceEnMora,
      cuotaMinima: c.cuotaMinima,
      fechaApertura: c.fechaApertura,
      fechaCierre: c.fechaCierre,
      estatus: c.estatus,
      montoMaximoAprobado: c.montoMaximoAprobado,
      estaSaldada: c.estaSaldada,
      comportamientos: c.comportamientos,
    })),
  }
}

/**
 * Módulo de Consultas Externas — buró (simulado) y JCE (stub) por cédula, sin necesidad de
 * abrir/trabajar una solicitud. Conectado directo a `ConsultasExternasController` (backend
 * real, no mock). El detalle del buró reutiliza `BuroDetalle` (Evaluaciones, Fase 12) para que
 * ambas pantallas se lean igual. Ver docs/PLAN-Motor-Capacidad-Pago.md §§ 4 y 7 para el alcance
 * de cada integración simulada.
 */
export function ConsultasExternasPage() {
  const [cedula, setCedula] = useState('')
  const [cedulaConsultada, setCedulaConsultada] = useState<string | null>(null)
  const [consultarEnBuro, setConsultarEnBuro] = useState(true)
  const [consultarEnJce, setConsultarEnJce] = useState(true)

  const consultarBuro = useConsultarBuroExterno()
  const consultarJce = useConsultarJceExterno()
  const { data: historial } = useHistorialBuroExterno(cedulaConsultada)

  const handleConsultar = () => {
    const numero = cedula.trim()
    if (!numero || (!consultarEnBuro && !consultarEnJce)) return
    setCedulaConsultada(numero)
    if (consultarEnBuro) consultarBuro.mutate(numero)
    if (consultarEnJce) consultarJce.mutate(numero)
  }

  const reporte = consultarBuro.data
  const jce = consultarJce.data

  return (
    <div className="flex flex-col gap-4">
      <div>
        <h1 className="text-xl font-semibold text-navy-950 dark:text-gray-50">Consultas Externas</h1>
        <p className="text-sm text-navy-500 dark:text-gray-400">
          Buró de crédito y Junta Central Electoral, por cédula, sin necesidad de una
          solicitud abierta. Ambas integraciones son simuladas por ahora (ver
          docs/PLAN-Motor-Capacidad-Pago.md) — el buró reutiliza la consulta si hay una
          vigente dentro de los últimos 30 días.
        </p>
      </div>

      <Card>
        <form
          className="flex flex-col gap-4"
          onSubmit={(e) => {
            e.preventDefault()
            handleConsultar()
          }}
        >
          <div className="flex flex-col gap-3 sm:flex-row sm:items-end">
            <div className="flex-1">
              <Input
                label="Cédula"
                placeholder="001-1234567-8"
                value={cedula}
                onChange={(e) => setCedula(e.target.value)}
              />
            </div>
            <Button
              type="submit"
              disabled={
                (!consultarEnBuro && !consultarEnJce) || consultarBuro.isPending || consultarJce.isPending
              }
            >
              <Search size={16} />
              {consultarBuro.isPending || consultarJce.isPending ? 'Consultando…' : 'Consultar'}
            </Button>
          </div>

          <div>
            <span className="mb-2 block text-xs font-medium text-navy-500 dark:text-gray-400">
              Consultar en
            </span>
            <div className="flex max-w-xs flex-col gap-2">
              <label
                className={`flex cursor-pointer items-center gap-3 rounded-md border px-3 py-2 transition-colors ${
                  consultarEnBuro
                    ? 'border-navy-300 bg-navy-50 dark:border-gray-500 dark:bg-gray-700/40'
                    : 'border-navy-100 hover:bg-navy-50 dark:border-gray-700 dark:hover:bg-gray-700/40'
                }`}
              >
                <input
                  type="checkbox"
                  checked={consultarEnBuro}
                  onChange={(e) => setConsultarEnBuro(e.target.checked)}
                  className="size-4 rounded border-navy-300 text-navy-700 dark:border-gray-600"
                />
                <Landmark size={16} className="text-navy-500 dark:text-gray-400" />
                <span className="text-sm font-medium text-navy-900 dark:text-gray-100">Buró de crédito</span>
              </label>
              <label
                className={`flex cursor-pointer items-center gap-3 rounded-md border px-3 py-2 transition-colors ${
                  consultarEnJce
                    ? 'border-navy-300 bg-navy-50 dark:border-gray-500 dark:bg-gray-700/40'
                    : 'border-navy-100 hover:bg-navy-50 dark:border-gray-700 dark:hover:bg-gray-700/40'
                }`}
              >
                <input
                  type="checkbox"
                  checked={consultarEnJce}
                  onChange={(e) => setConsultarEnJce(e.target.checked)}
                  className="size-4 rounded border-navy-300 text-navy-700 dark:border-gray-600"
                />
                <ShieldCheck size={16} className="text-navy-500 dark:text-gray-400" />
                <span className="text-sm font-medium text-navy-900 dark:text-gray-100">Junta Central Electoral</span>
              </label>
            </div>
          </div>
        </form>
      </Card>

      {jce && (
        <Card title="Identidad (JCE)">
          <div className="flex items-center gap-2 text-sm">
            {jce.vigenteEnJce ? (
              <>
                <ShieldCheck size={18} className="text-green-700 dark:text-green-400" />
                <span className="text-navy-900 dark:text-gray-100">Cédula vigente en la JCE.</span>
              </>
            ) : (
              <>
                <ShieldAlert size={18} className="text-red-700 dark:text-red-400" />
                <span className="text-navy-900 dark:text-gray-100">
                  {jce.vigenteEnJce === null ? 'La JCE no pudo responder.' : 'Cédula no vigente en la JCE.'}
                </span>
              </>
            )}
          </div>
        </Card>
      )}
      {consultarJce.isError && (
        <p className="text-sm text-red-700 dark:text-red-400">
          {getApiErrorMessage(consultarJce.error, 'No se pudo validar la cédula en la JCE.')}
        </p>
      )}

      {reporte && (
        <Card title="Buró de crédito">
          <BuroDetalle consulta={aConsultaBuro(reporte)} />
        </Card>
      )}
      {consultarBuro.isError && (
        <p className="text-sm text-red-700 dark:text-red-400">
          {getApiErrorMessage(consultarBuro.error, 'No se pudo consultar el buró.')}
        </p>
      )}

      {historial && historial.length > 1 && (
        <Card title="Historial de consultas de esta cédula">
          <ul className="flex flex-col gap-1 text-sm text-navy-700 dark:text-gray-300">
            {historial.map((h) => (
              <li key={h.id} className="flex justify-between border-b border-navy-50 py-1 last:border-0 dark:border-gray-700">
                <span>{new Date(h.fechaConsulta).toLocaleString('es-DO')}</span>
                <span>Score {h.score} · {h.cantidadCuentas} cuentas</span>
              </li>
            ))}
          </ul>
        </Card>
      )}
    </div>
  )
}
