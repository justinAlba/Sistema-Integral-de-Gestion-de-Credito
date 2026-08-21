import { useParams, Link } from 'react-router'
import { useQuery } from '@tanstack/react-query'
import { ArrowLeft, Layers, Percent } from 'lucide-react'
import { Badge, Card, Table, Tabs } from '../../components/ui'
import type { TableColumn, TabItem } from '../../components/ui'
import { modeloScoringApiService, type TramoScoring, type VariableScoring } from '../../services/modeloScoringApiService'

const formatoFecha = (iso: string) => new Date(iso).toLocaleString('es-DO')

/** Sólo lectura — reimprime exactamente la versión archivada, nunca recalcula. */
export function VersionScoringDetallePage() {
  const { version: id } = useParams<{ version: string }>()
  const { data: modelo, isLoading, isError } = useQuery({
    queryKey: ['modelo-scoring', 'version', id],
    queryFn: () => modeloScoringApiService.obtenerVersion(id!),
    enabled: Boolean(id),
  })

  if (isLoading) {
    return <p className="text-sm text-navy-500 dark:text-gray-400">Cargando versión…</p>
  }
  if (isError || !modelo) {
    return <p className="text-sm text-red-700 dark:text-red-400">No se encontró la versión.</p>
  }

  const tabs: TabItem[] = [
    ...modelo.grupos.map((grupo): TabItem => ({
      id: grupo.id,
      label: `Grupo ${grupo.letra} — ${grupo.puntajeMaximo} pts`,
      icon: <Layers size={14} />,
      content: (
        <div>
          {grupo.descripcion && <p className="mb-3 text-sm text-navy-500 dark:text-gray-400">{grupo.descripcion}</p>}
          <div className="flex flex-col gap-4">
            {grupo.variables.map((variable) => (
              <VariableDetalle key={variable.id} variable={variable} />
            ))}
          </div>
        </div>
      ),
    })),
    {
      id: 'bandas',
      label: 'Bandas de riesgo',
      icon: <Percent size={14} />,
      content: (
        <ul className="flex flex-col divide-y divide-navy-100 dark:divide-gray-700">
          {modelo.bandas.map((banda) => (
            <li key={banda.id} className="flex items-center justify-between gap-3 py-2 text-sm">
              <span className="font-medium text-navy-900 dark:text-gray-100">{banda.nombre}</span>
              <span className="text-navy-500 dark:text-gray-400">
                {banda.porcentajeDesde}% – {banda.porcentajeHasta}%
              </span>
              <Badge variant="neutral">{banda.decision}</Badge>
            </li>
          ))}
        </ul>
      ),
    },
  ]

  return (
    <div className="flex flex-col gap-6 pb-10">
      <div>
        <Link
          to="/administracion/scoring/historial"
          className="mb-1 inline-flex items-center gap-1 text-sm text-navy-500 hover:underline dark:text-gray-400"
        >
          <ArrowLeft size={14} />
          Volver al historial
        </Link>
        <div className="flex items-center gap-3">
          <h1 className="text-xl font-semibold text-navy-950 dark:text-gray-50">
            {modelo.nombre} — v{modelo.numeroVersion}
          </h1>
          <Badge variant={modelo.esVigente ? 'success' : 'neutral'}>{modelo.esVigente ? 'Vigente' : modelo.estado}</Badge>
        </div>
        <p className="text-sm text-navy-500 dark:text-gray-400">
          Creada {formatoFecha(modelo.fechaCreacion)}
          {modelo.fechaPublicacion && ` · publicada ${formatoFecha(modelo.fechaPublicacion)}`} · puntaje máximo total{' '}
          {modelo.puntajeMaximoTotal}
        </p>
        {modelo.notas && <p className="mt-1 text-sm text-navy-700 dark:text-gray-300">{modelo.notas}</p>}
      </div>

      <Card>
        <Tabs tabs={tabs} contentClassName="min-h-[420px]" />
      </Card>
    </div>
  )
}

function VariableDetalle({ variable }: { variable: VariableScoring }) {
  const columns: TableColumn<TramoScoring>[] = [
    { header: 'Etiqueta', accessor: (row) => row.etiqueta },
    {
      header: 'Rango / valor',
      accessor: (row) =>
        row.valorCategorico ?? `[${row.limiteInferior ?? '−∞'}, ${row.limiteSuperior ?? '+∞'})`,
    },
    { header: 'Puntaje', accessor: (row) => row.puntaje },
  ]

  return (
    <div className="rounded-md border border-navy-100 p-3 dark:border-gray-700">
      <div className="mb-2 flex items-center justify-between">
        <p className="text-sm font-medium text-navy-900 dark:text-gray-100">
          {variable.nombre} <span className="font-normal text-navy-400 dark:text-gray-500">({variable.codigo})</span>
        </p>
        <div className="flex items-center gap-2">
          <Badge variant="neutral">{variable.puntajeMaximo} pts</Badge>
          {!variable.activa && <Badge variant="danger">Inactiva</Badge>}
          {variable.permiteSobrescritura && <Badge variant="info">Sobrescribible</Badge>}
        </div>
      </div>
      {variable.descripcion && <p className="mb-2 text-xs text-navy-500 dark:text-gray-400">{variable.descripcion}</p>}
      <Table columns={columns} data={variable.tramos} keyField={(row) => row.id} />
    </div>
  )
}
