import { useEffect, useState } from 'react'
import { Link } from 'react-router'
import { Plus } from 'lucide-react'
import { Badge, Button, Card, Input, Pagination, Select, Table } from '../../components/ui'
import type { TableColumn } from '../../components/ui'
import { useClientes } from '../../hooks/useClientes'
import { ClienteFormModal } from './ClienteFormModal'
import {
  EstadoCliente,
  TipoPersona,
  estadoClienteBadgeVariant,
  estadoClienteLabels,
  tipoPersonaLabels,
  type ClienteListItem,
} from '../../types/cliente'

const estadoFiltroOptions: { value: '' | EstadoCliente; label: string }[] = [
  { value: '', label: 'Todos los estados' },
  { value: EstadoCliente.Activo, label: estadoClienteLabels[EstadoCliente.Activo] },
  { value: EstadoCliente.Inactivo, label: estadoClienteLabels[EstadoCliente.Inactivo] },
  { value: EstadoCliente.Vetado, label: estadoClienteLabels[EstadoCliente.Vetado] },
]

export function ClientesListPage() {
  const [busquedaInput, setBusquedaInput] = useState('')
  const [busqueda, setBusqueda] = useState('')
  const [estado, setEstado] = useState<'' | EstadoCliente>('')
  const [page, setPage] = useState(1)
  const [pageSize, setPageSize] = useState(10)
  const [modalNuevoAbierto, setModalNuevoAbierto] = useState(false)

  // Debounce simple de la búsqueda por texto para no disparar una petición por tecla.
  useEffect(() => {
    const timeout = setTimeout(() => {
      setBusqueda(busquedaInput)
      setPage(1)
    }, 400)
    return () => clearTimeout(timeout)
  }, [busquedaInput])

  const { data, isLoading, isError } = useClientes({
    page,
    pageSize,
    busqueda: busqueda || undefined,
    estado: estado === '' ? undefined : estado,
  })

  const columns: TableColumn<ClienteListItem>[] = [
    { header: 'Documento', accessor: (row) => row.numeroDocumento },
    {
      header: 'Tipo',
      accessor: (row) => (
        <Badge variant={row.tipoPersona === TipoPersona.Juridica ? 'info' : 'neutral'}>
          {tipoPersonaLabels[row.tipoPersona]}
        </Badge>
      ),
    },
    {
      header: 'Nombre',
      accessor: (row) => (
        <Link
          to={`/clientes/${row.id}`}
          className="font-medium text-navy-800 hover:underline dark:text-navy-400"
        >
          {row.nombreCompleto}
        </Link>
      ),
    },
    { header: 'Teléfono', accessor: (row) => row.telefono },
    { header: 'Provincia', accessor: (row) => row.provincia },
    {
      header: 'Estado',
      accessor: (row) => (
        <Badge variant={estadoClienteBadgeVariant[row.estado]}>
          {estadoClienteLabels[row.estado]}
        </Badge>
      ),
    },
  ]

  const totalPages = data?.totalPages ?? 0

  return (
    <div className="flex flex-col gap-4">
      <div className="flex items-center justify-between">
        <div>
          <h1 className="text-xl font-semibold text-navy-950 dark:text-gray-50">Clientes</h1>
        </div>
        <Button variant="primary" onClick={() => setModalNuevoAbierto(true)}>
          <Plus size={16} />
          Nuevo cliente
        </Button>
      </div>

      <Card>
        <div className="mb-4 flex flex-col gap-3 sm:flex-row sm:items-end">
          <div className="flex-1">
            <Input
              label="Buscar"
              placeholder="Nombre, apellido o número de documento"
              value={busquedaInput}
              onChange={(e) => setBusquedaInput(e.target.value)}
            />
          </div>
          <div className="sm:w-56">
            <Select
              label="Estado"
              value={estado}
              onChange={(e) => {
                const value = e.target.value
                setEstado(value === '' ? '' : (Number(value) as EstadoCliente))
                setPage(1)
              }}
            >
              {estadoFiltroOptions.map((option) => (
                <option key={option.label} value={option.value}>
                  {option.label}
                </option>
              ))}
            </Select>
          </div>
        </div>

        {isError ? (
          <p className="py-6 text-center text-sm text-red-700 dark:text-red-400">
            No se pudo cargar el listado de clientes. Verifica que la API esté corriendo y
            conectada a SQL Server.
          </p>
        ) : (
          <>
            <Table
              columns={columns}
              data={data?.items ?? []}
              keyField={(row) => row.id}
              emptyMessage={
                isLoading ? 'Cargando clientes…' : 'No hay clientes que coincidan con el filtro.'
              }
            />

            <Pagination
              page={data?.page ?? page}
              totalPages={totalPages}
              totalCount={data?.totalCount ?? 0}
              pageSize={pageSize}
              onPageChange={setPage}
              onPageSizeChange={(nuevoTamano) => {
                setPageSize(nuevoTamano)
                setPage(1)
              }}
              etiqueta="clientes"
            />
          </>
        )}
      </Card>

      {modalNuevoAbierto && (
        <ClienteFormModal clienteId={null} onClose={() => setModalNuevoAbierto(false)} />
      )}
    </div>
  )
}
