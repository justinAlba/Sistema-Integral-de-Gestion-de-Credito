import { useMemo } from 'react'
import {
  estatusCuentaBuroLabels,
  monedaSimbolo,
  tipoProductoBuroLabels,
  type ConsultaBuro,
  type ConsultaBuroCuenta,
} from '../../services/procesoEstrategicoService'
import { Badge } from '../../components/ui'

const fmt = (n: number) => n.toLocaleString('es-DO', { minimumFractionDigits: 2, maximumFractionDigits: 2 })

const LEYENDA: { codigo: string; etiqueta: string }[] = [
  { codigo: '0', etiqueta: 'Al día' },
  { codigo: '1', etiqueta: '30 días' },
  { codigo: '2', etiqueta: '60 días' },
  { codigo: '3', etiqueta: '90 días' },
  { codigo: '4', etiqueta: '120 días' },
  { codigo: '5', etiqueta: '150 días' },
  { codigo: '6', etiqueta: '180 días' },
  { codigo: '7', etiqueta: '181 días o más' },
  { codigo: '–', etiqueta: 'Historial no disponible' },
]

/** Color del código de comportamiento — 0 al día, 1-3 mora creciente, 4+ castigada/legal. */
function colorCodigo(codigo: number | null): string {
  if (codigo === null) return 'bg-navy-100 text-navy-400 dark:bg-gray-700 dark:text-gray-500'
  if (codigo === 0) return 'bg-green-100 text-green-800 dark:bg-green-900/40 dark:text-green-400'
  if (codigo <= 3) return 'bg-amber-100 text-amber-800 dark:bg-amber-900/40 dark:text-amber-400'
  return 'bg-red-100 text-red-800 dark:bg-red-900/40 dark:text-red-400'
}

/** Barra de leyenda horizontal — mismo formato que el reporte de referencia (TransUnion). */
function Leyenda() {
  return (
    <div className="flex flex-wrap items-center gap-x-4 gap-y-1 rounded-md bg-blue-50 px-3 py-2 text-sm dark:bg-blue-950/30">
      <span className="font-semibold text-navy-700 dark:text-gray-300">Leyenda comportamiento histórico:</span>
      {LEYENDA.map((l) => (
        <span key={l.codigo} className="flex items-center gap-1">
          <span className={`flex h-5 w-5 items-center justify-center rounded text-[11px] font-semibold ${colorCodigo(l.codigo === '–' ? null : Number(l.codigo))}`}>
            {l.codigo}
          </span>
          <span className="text-navy-600 dark:text-gray-400">{l.etiqueta}</span>
        </span>
      ))}
    </div>
  )
}

function colorBarraUtilizacion(pct: number): string {
  if (pct >= 90) return 'bg-red-600'
  if (pct >= 60) return 'bg-amber-500'
  return 'bg-blue-500'
}

interface FilaAcreedor {
  acreedorNombre: string
  tipoProducto: number
  monedaId: number
  cantidad: number
  aprobado: number
  adeudado: number
  cuota: number
  vencido: number
}

function agruparPorAcreedorYProducto(cuentas: ConsultaBuroCuenta[]): FilaAcreedor[] {
  const mapa = new Map<string, FilaAcreedor>()
  for (const c of cuentas) {
    const clave = `${c.acreedorNombre ?? '—'}__${c.tipoProducto}__${c.monedaId}`
    const fila = mapa.get(clave) ?? {
      acreedorNombre: c.acreedorNombre ?? '—',
      tipoProducto: c.tipoProducto,
      monedaId: c.monedaId,
      cantidad: 0,
      aprobado: 0,
      adeudado: 0,
      cuota: 0,
      vencido: 0,
    }
    fila.cantidad += 1
    fila.aprobado += c.limiteCredito ?? c.montoMaximoAprobado ?? 0
    fila.adeudado += c.balanceActual
    fila.cuota += c.cuotaMinima
    fila.vencido += c.balanceEnMora
    mapa.set(clave, fila)
  }
  return [...mapa.values()]
}

/**
 * Una fila = un acreedor con un tipo de producto, en una moneda. Reemplaza las tres vistas
 * anteriores (tarjetas por acreedor + tabla por tipo de producto + tabla por acreedor), que
 * mostraban exactamente los mismos números tres veces. La barra de utilización reemplaza la
 * columna "Aprobado" separada — es la lectura que más le importa al analista.
 */
function TablaAcreedores({ filas, monedaId }: { filas: FilaAcreedor[]; monedaId: number }) {
  const propias = filas.filter((f) => f.monedaId === monedaId)
  if (propias.length === 0) return null

  const totales = propias.reduce(
    (acc, f) => ({ cantidad: acc.cantidad + f.cantidad, aprobado: acc.aprobado + f.aprobado, adeudado: acc.adeudado + f.adeudado, cuota: acc.cuota + f.cuota, vencido: acc.vencido + f.vencido }),
    { cantidad: 0, aprobado: 0, adeudado: 0, cuota: 0, vencido: 0 },
  )
  const simbolo = monedaSimbolo[monedaId] ?? ''
  const monedaNombre = monedaId === 1 ? 'Pesos' : 'Dólares'

  return (
    <div className="overflow-x-auto rounded-md border border-navy-100 dark:border-gray-700">
      <table className="w-full text-base">
        <thead>
          <tr className="border-b border-navy-100 bg-navy-50 text-left text-sm uppercase text-navy-500 dark:border-gray-700 dark:bg-gray-900 dark:text-gray-400">
            <th className="px-3 py-2" colSpan={2}>Deudas en {monedaNombre}</th>
            <th className="px-3 py-2 text-right">Adeudado</th>
            <th className="px-3 py-2 text-right">Cuota</th>
            <th className="px-3 py-2">Utilización</th>
            <th className="px-3 py-2 text-right">Vencido</th>
          </tr>
        </thead>
        <tbody>
          {propias.map((f) => {
            const pct = f.aprobado > 0 ? Math.round((f.adeudado / f.aprobado) * 100) : 0
            return (
              <tr key={`${f.acreedorNombre}-${f.tipoProducto}`} className="border-b border-navy-50 dark:border-gray-800">
                <td className="px-3 py-2" colSpan={2}>
                  <p className="font-medium text-navy-900 dark:text-gray-100">{f.acreedorNombre}</p>
                  <p className="text-sm text-navy-500 dark:text-gray-400">
                    {tipoProductoBuroLabels[f.tipoProducto] ?? f.tipoProducto} · {f.cantidad} cuenta(s)
                    {f.vencido > 0 && <span className="ml-1 text-red-700 dark:text-red-400">· con vencido</span>}
                  </p>
                </td>
                <td className="px-3 py-2 text-right">{simbolo}{fmt(f.adeudado)}</td>
                <td className="px-3 py-2 text-right">{simbolo}{fmt(f.cuota)}</td>
                <td className="px-3 py-2">
                  <div className="flex items-center gap-2">
                    <div className="h-2 w-20 overflow-hidden rounded-full bg-navy-100 dark:bg-gray-700">
                      <div className={`h-full rounded-full ${colorBarraUtilizacion(pct)}`} style={{ width: `${Math.min(100, pct)}%` }} />
                    </div>
                    <span className="w-9 text-sm text-navy-500 dark:text-gray-400">{pct}%</span>
                  </div>
                  <p className="mt-0.5 text-sm text-navy-400 dark:text-gray-500">de {simbolo}{fmt(f.aprobado)} aprobado</p>
                </td>
                <td className="px-3 py-2 text-right text-red-700 dark:text-red-400">{f.vencido > 0 ? `${simbolo}${fmt(f.vencido)}` : '—'}</td>
              </tr>
            )
          })}
          <tr className="bg-navy-50 font-semibold dark:bg-gray-900">
            <td className="px-3 py-2" colSpan={2}>
              Total ({totales.cantidad} cuenta{totales.cantidad === 1 ? '' : 's'})
            </td>
            <td className="px-3 py-2 text-right">{simbolo}{fmt(totales.adeudado)}</td>
            <td className="px-3 py-2 text-right">{simbolo}{fmt(totales.cuota)}</td>
            <td className="px-3 py-2 text-sm text-navy-500 dark:text-gray-400">de {simbolo}{fmt(totales.aprobado)} aprobado</td>
            <td className="px-3 py-2 text-right text-red-700 dark:text-red-400">{totales.vencido > 0 ? `${simbolo}${fmt(totales.vencido)}` : '—'}</td>
          </tr>
        </tbody>
      </table>
    </div>
  )
}

/** Franja de indicadores clave — lo primero que debe verse, sin tener que leer cada tabla. */
function ResumenBuro({ consulta }: { consulta: ConsultaBuro }) {
  const cuentasVigentes = consulta.cuentas.filter((c) => !c.estaSaldada)
  const deudaTotal = cuentasVigentes.reduce((s, c) => s + c.balanceActual, 0)
  const enMora = cuentasVigentes.filter((c) => c.balanceEnMora > 0)
  const aprobadoTotal = cuentasVigentes.reduce((s, c) => s + (c.limiteCredito ?? c.montoMaximoAprobado ?? 0), 0)
  const utilizacionPromedio = aprobadoTotal > 0 ? Math.round((deudaTotal / aprobadoTotal) * 100) : 0

  const scoreColor =
    consulta.score >= 700
      ? 'text-green-700 dark:text-green-400'
      : consulta.score >= 500
        ? 'text-amber-700 dark:text-amber-400'
        : 'text-red-700 dark:text-red-400'

  return (
    <div className="grid grid-cols-2 gap-3 rounded-md border border-navy-100 p-4 dark:border-gray-700 sm:grid-cols-4">
      <div>
        <p className="text-sm text-navy-500 dark:text-gray-400">Score (150-950)</p>
        <p className={`text-2xl font-semibold ${scoreColor}`}>{consulta.score}</p>
      </div>
      <div>
        <p className="text-sm text-navy-500 dark:text-gray-400">Cuentas / en mora</p>
        <p className="text-2xl font-semibold text-navy-950 dark:text-gray-50">
          {consulta.cantidadCuentas}{' '}
          {enMora.length > 0 && <span className="text-base font-medium text-red-700 dark:text-red-400">({enMora.length} mora)</span>}
        </p>
      </div>
      <div>
        <p className="text-sm text-navy-500 dark:text-gray-400">Deuda vigente total</p>
        <p className="text-2xl font-semibold text-navy-950 dark:text-gray-50">RD${fmt(deudaTotal)}</p>
      </div>
      <div>
        <p className="text-sm text-navy-500 dark:text-gray-400">Utilización promedio</p>
        <p className={`text-2xl font-semibold ${utilizacionPromedio >= 90 ? 'text-red-700 dark:text-red-400' : utilizacionPromedio >= 60 ? 'text-amber-700 dark:text-amber-400' : 'text-navy-950 dark:text-gray-50'}`}>
          {utilizacionPromedio}%
        </p>
      </div>
      <div className="col-span-2 sm:col-span-4">
        <p className="text-sm text-navy-500 dark:text-gray-400">
          Consultado {new Date(consulta.fechaConsulta).toLocaleString('es-DO')}
          {consulta.reutilizada && ' · reutilizada dentro de vigencia'}
        </p>
      </div>
    </div>
  )
}

/**
 * Detalle del reporte de buró (Fase 12). Tres niveles de lectura, del más al menos usado:
 * 1) resumen de 4 números (score, cuentas, deuda, utilización) — lo único que hace falta para
 *    decidir en la mayoría de los casos; 2) una tabla de deudas por acreedor con barra de
 *    utilización — un único lugar para los montos, sin repetir la misma cifra en tres formatos;
 *    3) el detalle de cuentas y el vector de comportamiento mes a mes, que es información de
 *    auditoría/soporte y queda oculta detrás de un acordeón. No incluye teléfonos/direcciones
 *    del reportado: el buró simulado (Fase 4) no genera ese dato.
 */
export function BuroDetalle({ consulta }: { consulta: ConsultaBuro }) {
  const monedasPresentes = useMemo(() => [...new Set(consulta.cuentas.map((c) => c.monedaId))], [consulta.cuentas])
  const filasAcreedor = useMemo(() => agruparPorAcreedorYProducto(consulta.cuentas), [consulta.cuentas])

  return (
    <div className="flex flex-col gap-6">
      <ResumenBuro consulta={consulta} />

      <div>
        <h3 className="mb-2 text-base font-semibold text-navy-900 dark:text-gray-100">Deudas por acreedor</h3>
        <div className="flex flex-col gap-4">
          {monedasPresentes.map((m) => (
            <TablaAcreedores key={m} filas={filasAcreedor} monedaId={m} />
          ))}
        </div>
      </div>

      <details className="rounded-md border border-navy-100 dark:border-gray-700">
        <summary className="cursor-pointer list-none rounded-md bg-navy-50 px-3 py-2 text-base font-semibold text-navy-900 marker:content-none dark:bg-gray-900 dark:text-gray-100">
          Ver detalle de cuentas y comportamiento histórico ({consulta.cantidadCuentas})
        </summary>
        <div className="flex flex-col gap-3 border-t border-navy-100 p-3 dark:border-gray-700">
          <p className="text-sm text-navy-500 dark:text-gray-400">
            Vector de comportamiento — un código por mes, los últimos 12, de más antiguo a más reciente.
          </p>
          <Leyenda />
          <div className="flex flex-col gap-2">
            {consulta.cuentas.map((cuenta, i) => (
              <div key={cuenta.id} className="rounded-md border border-navy-100 p-3 dark:border-gray-700">
                <div className="flex flex-wrap items-center justify-between gap-2">
                  <div>
                    <p className="text-base font-semibold text-navy-950 dark:text-gray-100">
                      {String(i + 1).padStart(2, '0')}) {cuenta.acreedorNombre} — {tipoProductoBuroLabels[cuenta.tipoProducto] ?? cuenta.tipoProducto}
                    </p>
                    <p className="text-sm text-navy-500 dark:text-gray-400">
                      {cuenta.numeroCuenta ?? '—'} · Moneda {monedaSimbolo[cuenta.monedaId] ?? cuenta.monedaId} · Apertura{' '}
                      {cuenta.fechaApertura ?? '—'}
                      {cuenta.fechaCierre && ` · Cierre ${cuenta.fechaCierre}`}
                    </p>
                  </div>
                  <Badge variant={cuenta.estatus === 1 ? 'success' : cuenta.estatus >= 4 ? 'danger' : 'warning'}>
                    {estatusCuentaBuroLabels[cuenta.estatus] ?? cuenta.estatus}
                  </Badge>
                </div>

                <dl className="mt-2 grid grid-cols-2 gap-2 text-base sm:grid-cols-4">
                  <div>
                    <dt className="text-sm text-navy-500 dark:text-gray-400">Límite/Aprobado</dt>
                    <dd>{monedaSimbolo[cuenta.monedaId]}{fmt(cuenta.limiteCredito ?? cuenta.montoMaximoAprobado ?? 0)}</dd>
                  </div>
                  <div>
                    <dt className="text-sm text-navy-500 dark:text-gray-400">Balance actual</dt>
                    <dd>{monedaSimbolo[cuenta.monedaId]}{fmt(cuenta.balanceActual)}</dd>
                  </div>
                  <div>
                    <dt className="text-sm text-navy-500 dark:text-gray-400">Balance en mora</dt>
                    <dd className={cuenta.balanceEnMora > 0 ? 'text-red-700 dark:text-red-400' : ''}>
                      {monedaSimbolo[cuenta.monedaId]}{fmt(cuenta.balanceEnMora)}
                    </dd>
                  </div>
                  <div>
                    <dt className="text-sm text-navy-500 dark:text-gray-400">Cuota mínima</dt>
                    <dd>{monedaSimbolo[cuenta.monedaId]}{fmt(cuenta.cuotaMinima)}</dd>
                  </div>
                </dl>

                <div className="mt-2 flex flex-wrap gap-1">
                  {cuenta.comportamientos
                    .slice()
                    .sort((a, b) => b.anioMes - a.anioMes)
                    .slice(0, 12)
                    .reverse()
                    .map((mes) => (
                      <span
                        key={mes.anioMes}
                        title={`${mes.anioMes} · ${mes.codigo === null ? 'Historial no disponible' : (LEYENDA.find((l) => l.codigo === String(mes.codigo))?.etiqueta ?? mes.codigo)}`}
                        className={`flex h-7 w-10 items-center justify-center rounded text-sm font-medium ${colorCodigo(mes.codigo)}`}
                      >
                        {mes.codigo ?? '—'}
                      </span>
                    ))}
                </div>
              </div>
            ))}
          </div>
        </div>
      </details>
    </div>
  )
}
