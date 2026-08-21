import { useMemo, useState } from 'react'
import { Ban, CircleCheck, Package, Pencil, Plus, ShieldPlus } from 'lucide-react'
import { Badge, Button, Card, FiltrosAvanzados, Table, valoresFiltrosVacios } from '../components/ui'
import type { CampoFiltro, TableColumn } from '../components/ui'
import { getApiErrorMessage } from '../services/apiError'
import { useProductoMutations, useProductos } from '../hooks/useProductos'
import type { ProductoApi } from '../services/productosService'
import { ProductoModal } from './productos/ProductoModal'
import { ProductoCargosSegurosModal } from './productos/ProductoCargosSegurosModal'

const formatoMoneda = new Intl.NumberFormat('es-DO', { style: 'currency', currency: 'DOP', minimumFractionDigits: 0 })

const CAMPOS_FILTRO: CampoFiltro[] = [
  { campo: 'busqueda', label: 'Buscar', tipo: 'texto', placeholder: 'Código o nombre…', ancho: 'lg' },
  {
    campo: 'estado',
    label: 'Estado',
    tipo: 'select',
    opciones: [
      { value: 'activo', label: 'Activos' },
      { value: 'inactivo', label: 'Inactivos' },
    ],
  },
  {
    campo: 'garantia',
    label: 'Garantía',
    tipo: 'select',
    opciones: [
      { value: 'exige', label: 'Exige garantía' },
      { value: 'no-exige', label: 'No exige garantía' },
    ],
  },
]

/**
 * Mantenimiento de Producto de crédito — las clasificaciones de préstamo de la institución
 * (consumo, comercial, hipotecario, vehicular…) con su tasa, mora y cargos/seguros predefinidos.
 * Ver docs/PLAN-Productos-Cargos-Roles.md.
 */
export function ProductosPage() {
  const { data: productos, isLoading, isError } = useProductos()
  const { cambiarEstado } = useProductoMutations()

  const [modalProducto, setModalProducto] = useState<ProductoApi | null | undefined>(undefined)
  const [modalCargosSeguros, setModalCargosSeguros] = useState<ProductoApi | null>(null)
  const [error, setError] = useState<string | null>(null)
  const [filtros, setFiltros] = useState<Record<string, string>>(valoresFiltrosVacios(['busqueda', 'estado', 'garantia']))

  const filas = useMemo(() => {
    const busqueda = filtros.busqueda.trim().toLowerCase()
    return (productos ?? []).filter((p) => {
      if (busqueda && !`${p.codigo} ${p.nombre}`.toLowerCase().includes(busqueda)) return false
      if (filtros.estado === 'activo' && !p.activo) return false
      if (filtros.estado === 'inactivo' && p.activo) return false
      if (filtros.garantia === 'exige' && !p.exigeGarantia) return false
      if (filtros.garantia === 'no-exige' && p.exigeGarantia) return false
      return true
    })
  }, [productos, filtros])

  const handleCambiarEstado = (producto: ProductoApi) => {
    setError(null)
    cambiarEstado.mutate(
      { id: producto.id, activo: !producto.activo },
      { onError: (e) => setError(getApiErrorMessage(e, 'No se pudo cambiar el estado del producto.')) },
    )
  }

  const columnas: TableColumn<ProductoApi>[] = [
    {
      header: 'Producto',
      accessor: (p) => (
        <div className="flex flex-col">
          <span className="font-medium text-navy-900 dark:text-gray-100">{p.nombre}</span>
          <span className="text-xs text-navy-500 dark:text-gray-400">{p.codigo}</span>
        </div>
      ),
    },
    {
      header: 'Monto',
      accessor: (p) => `${formatoMoneda.format(p.montoMinimo)} – ${formatoMoneda.format(p.montoMaximo)}`,
    },
    { header: 'Plazo', accessor: (p) => `${p.plazoMinimoMeses} – ${p.plazoMaximoMeses} meses` },
    { header: 'Tasa anual', accessor: (p) => `${p.tasaAnualDefecto.toFixed(2)}%` },
    { header: 'Tasa mora', accessor: (p) => `${p.tasaMoratoriaDefecto.toFixed(2)}%` },
    {
      header: 'Cargos/seguros',
      accessor: (p) =>
        p.cargosSeguros.length > 0 ? (
          <Badge variant="info">{p.cargosSeguros.length} predefinido(s)</Badge>
        ) : (
          <span className="text-xs text-navy-400 dark:text-gray-500">Ninguno</span>
        ),
    },
    {
      header: 'Garantía',
      accessor: (p) => (p.exigeGarantia ? <Badge variant="warning">Exige</Badge> : <Badge variant="neutral">No exige</Badge>),
    },
    {
      header: 'Estado',
      accessor: (p) => <Badge variant={p.activo ? 'success' : 'neutral'}>{p.activo ? 'Activo' : 'Inactivo'}</Badge>,
    },
    {
      header: '',
      className: 'text-right',
      accessor: (p) => (
        <div className="flex items-center justify-end gap-3">
          <button
            type="button"
            onClick={() => setModalCargosSeguros(p)}
            className="inline-flex items-center gap-1 text-xs text-navy-600 hover:underline dark:text-gray-300"
          >
            <ShieldPlus size={13} />
            Cargos/seguros
          </button>
          <button
            type="button"
            onClick={() => setModalProducto(p)}
            className="inline-flex items-center gap-1 text-xs text-navy-600 hover:underline dark:text-gray-300"
          >
            <Pencil size={13} />
            Editar
          </button>
          <button
            type="button"
            onClick={() => handleCambiarEstado(p)}
            disabled={cambiarEstado.isPending}
            className="inline-flex items-center gap-1 text-xs text-navy-600 hover:underline disabled:opacity-50 dark:text-gray-300"
          >
            {p.activo ? <Ban size={13} /> : <CircleCheck size={13} />}
            {p.activo ? 'Inactivar' : 'Activar'}
          </button>
        </div>
      ),
    },
  ]

  return (
    <div className="flex flex-col gap-4 pb-10">
      <div className="flex items-center justify-between">
        <div>
          <h1 className="flex items-center gap-2 text-xl font-semibold text-navy-950 dark:text-gray-50">
            <Package size={20} className="text-navy-500 dark:text-gray-400" />
            Productos de crédito
          </h1>
          <p className="text-sm text-navy-500 dark:text-gray-400">
            Clasificaciones de préstamo de la institución — tasa, mora y cargos/seguros predefinidos por producto.
          </p>
        </div>
        <Button onClick={() => setModalProducto(null)}>
          <Plus size={16} />
          Nuevo producto
        </Button>
      </div>

      {error && (
        <div className="rounded-md bg-red-50 px-4 py-3 text-sm text-red-700 dark:bg-red-900/30 dark:text-red-400">{error}</div>
      )}

      <FiltrosAvanzados
        campos={CAMPOS_FILTRO}
        valores={filtros}
        onCambiar={(campo, valor) => setFiltros((prev) => ({ ...prev, [campo]: valor }))}
        onLimpiar={() => setFiltros(valoresFiltrosVacios(['busqueda', 'estado', 'garantia']))}
      />

      <Card>
        {isError ? (
          <p className="py-6 text-center text-sm text-red-700 dark:text-red-400">No se pudo cargar el catálogo de productos.</p>
        ) : (
          <Table
            columns={columnas}
            data={filas}
            keyField={(p) => p.id}
            emptyMessage={isLoading ? 'Cargando…' : 'No hay productos que coincidan con los filtros.'}
          />
        )}
      </Card>

      {modalProducto !== undefined && <ProductoModal producto={modalProducto} onClose={() => setModalProducto(undefined)} />}
      {modalCargosSeguros && (
        <ProductoCargosSegurosModal producto={modalCargosSeguros} onClose={() => setModalCargosSeguros(null)} />
      )}
    </div>
  )
}
