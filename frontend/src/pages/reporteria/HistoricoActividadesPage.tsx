import { useMemo } from 'react'
import { useQueries } from '@tanstack/react-query'
import { Link } from 'react-router'
import { ArrowLeft } from 'lucide-react'
import { Card, Table } from '../../components/ui'
import type { TableColumn } from '../../components/ui'
import { usePrestamos } from '../../hooks/usePrestamos'
import { prestamosService } from '../../services/prestamosService'

const formatoMoneda = new Intl.NumberFormat('es-DO', {
  style: 'currency',
  currency: 'DOP',
  minimumFractionDigits: 2,
})

interface FilaPago {
  id: string
  fecha: string
  prestamoId: string
  numeroPrestamo: string
  clienteNombre: string
  detalle: string
  monto: number
}

/** Histórico de pagos de todos los préstamos — no hay notas de débito/crédito
 * ni reversión del lado del servidor todavía, así que solo se listan cobros
 * reales (`Pago`), un `GET /v1/prestamos/{id}` por préstamo. */
export function HistoricoActividadesPage() {
  // TODO(docs/PLAN-Paginacion-Listados.md § 6.1 ítem 1): sigue siendo el patrón N+1 documentado
  // como defecto — un GET por préstamo. pageSize:100 sólo evita que se rompa con la paginación
  // que sí se aplicó al endpoint; el reemplazo real es un endpoint de pagos paginado y dedicado.
  const { data, isLoading: cargandoPrestamos, isError: errorPrestamos } = usePrestamos({ pageSize: 100 })
  const prestamos = data?.items

  const detalles = useQueries({
    queries: (prestamos ?? []).map((p) => ({
      queryKey: ['prestamos', p.id],
      queryFn: () => prestamosService.obtenerPorId(p.id),
      enabled: Boolean(prestamos),
    })),
  })

  const cargando = cargandoPrestamos || detalles.some((d) => d.isLoading)
  const conError = errorPrestamos || detalles.some((d) => d.isError)

  const filas = useMemo<FilaPago[]>(() => {
    const resumenes = prestamos ?? []
    const porId = new Map(resumenes.map((p) => [p.id, p]))
    const todas: FilaPago[] = []
    for (const consulta of detalles) {
      const detalle = consulta.data
      if (!detalle) continue
      const resumen = porId.get(detalle.id)
      for (const pago of detalle.pagos) {
        todas.push({
          id: pago.id,
          fecha: pago.fecha,
          prestamoId: detalle.id,
          numeroPrestamo: detalle.numeroPrestamo,
          clienteNombre: resumen?.clienteNombre ?? '—',
          detalle: `${pago.metodoPago}${pago.referencia ? ` · ${pago.referencia}` : ''}`,
          monto: pago.monto,
        })
      }
    }
    return todas.sort((a, b) => b.fecha.localeCompare(a.fecha))
  }, [prestamos, detalles])

  const columns: TableColumn<FilaPago>[] = [
    { header: 'Fecha', accessor: (row) => new Date(row.fecha).toLocaleDateString('es-DO') },
    {
      header: 'Préstamo',
      accessor: (row) => (
        <Link
          to={`/prestamos/${row.prestamoId}`}
          className="font-medium text-navy-800 hover:underline dark:text-navy-400"
        >
          {row.numeroPrestamo}
        </Link>
      ),
    },
    { header: 'Cliente', accessor: (row) => row.clienteNombre },
    { header: 'Detalle', accessor: (row) => row.detalle },
    { header: 'Monto', accessor: (row) => formatoMoneda.format(row.monto) },
  ]

  return (
    <div className="flex flex-col gap-4">
      <div>
        <Link
          to="/reporteria"
          className="mb-1 inline-flex items-center gap-1 text-sm text-navy-500 hover:underline dark:text-gray-400"
        >
          <ArrowLeft size={14} />
          Volver a Reportería
        </Link>
        <h1 className="text-xl font-semibold text-navy-950 dark:text-gray-50">Histórico de pagos</h1>
      </div>

      <Card>
        {conError ? (
          <p className="py-6 text-center text-sm text-red-700 dark:text-red-400">
            No se pudo cargar el histórico de pagos.
          </p>
        ) : (
          <Table
            columns={columns}
            data={filas}
            keyField={(row) => row.id}
            emptyMessage={cargando ? 'Cargando…' : 'Aún no se ha registrado ningún pago.'}
          />
        )}
      </Card>
    </div>
  )
}
