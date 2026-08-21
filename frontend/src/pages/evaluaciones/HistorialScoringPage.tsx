import { Link } from 'react-router'
import { useQuery } from '@tanstack/react-query'
import { ArrowLeft } from 'lucide-react'
import { Badge, Card, Table } from '../../components/ui'
import type { TableColumn } from '../../components/ui'
import { modeloScoringApiService, type ModeloScoringResumen } from '../../services/modeloScoringApiService'

const formatoFecha = (iso: string) => new Date(iso).toLocaleString('es-DO')

export function HistorialScoringPage() {
  const { data: historial, isLoading, isError } = useQuery({
    queryKey: ['modelo-scoring', 'historial'],
    queryFn: () => modeloScoringApiService.obtenerHistorial(),
  })

  const columns: TableColumn<ModeloScoringResumen>[] = [
    {
      header: 'Versión',
      accessor: (row) => (
        <Link
          to={`/administracion/scoring/historial/${row.id}`}
          className="font-medium text-navy-800 hover:underline dark:text-navy-400"
        >
          v{row.numeroVersion}
        </Link>
      ),
    },
    { header: 'Nombre', accessor: (row) => row.nombre },
    {
      header: 'Estado',
      accessor: (row) => (
        <Badge variant={row.esVigente ? 'success' : row.estado === 'Archivado' ? 'neutral' : 'warning'}>
          {row.esVigente ? 'Vigente' : row.estado}
        </Badge>
      ),
    },
    { header: 'Publicada', accessor: (row) => (row.fechaPublicacion ? formatoFecha(row.fechaPublicacion) : '—') },
    { header: 'Notas', accessor: (row) => row.notas ?? '—' },
  ]

  return (
    <div className="flex flex-col gap-4">
      <div>
        <Link
          to="/administracion/scoring"
          className="mb-1 inline-flex items-center gap-1 text-sm text-navy-500 hover:underline dark:text-gray-400"
        >
          <ArrowLeft size={14} />
          Volver a Configuración del modelo
        </Link>
        <h1 className="text-xl font-semibold text-navy-950 dark:text-gray-50">Historial de versiones del modelo</h1>
      </div>

      <Card>
        {isError ? (
          <p className="py-6 text-center text-sm text-red-700 dark:text-red-400">
            No se pudo cargar el historial de versiones.
          </p>
        ) : (
          <Table
            columns={columns}
            data={historial ?? []}
            keyField={(row) => row.id}
            emptyMessage={isLoading ? 'Cargando…' : 'No hay versiones registradas.'}
          />
        )}
      </Card>
    </div>
  )
}
