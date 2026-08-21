import { useEffect, useState } from 'react'
import { Link } from 'react-router'
import { useMutation, useQuery, useQueryClient } from '@tanstack/react-query'
import { ChevronDown, ChevronRight, EyeOff, History, Layers, Percent, Plus, Trash2 } from 'lucide-react'
import { Badge, Button, Card, Input, Select, Tabs } from '../../components/ui'
import type { TabItem } from '../../components/ui'
import { getApiErrorMessage } from '../../services/apiError'
import {
  modeloScoringApiService,
  type BandaRiesgoEdit,
  type GrupoIndicadorEdit,
  type VariableScoringEdit,
} from '../../services/modeloScoringApiService'

const decisionLabels: Record<number, string> = {
  1: 'Aprobación automática',
  2: 'Aprobación condicionada',
  3: 'Revisión manual',
}

interface VariableEditState extends VariableScoringEdit {
  id: string
  nombre: string
  tipoDato: string
}

interface GrupoEditState extends GrupoIndicadorEdit {
  id: string
}

/**
 * Configuración del modelo de scoring (Fase 14) — conectado a la API real
 * (`ModeloScoringController`). No se pueden agregar ni quitar grupos/variables desde aquí: su
 * Código y su regla de aplicabilidad están cableados a mano en el motor. Lo que sí se tunea:
 * pesos, descripciones, candado de sobrescritura, tramos completos y bandas de riesgo.
 * "Guardar" crea una versión nueva y la activa — la anterior queda archivada.
 */
export function ConfiguracionScoringPage() {
  const queryClient = useQueryClient()
  const [error, setError] = useState<string | null>(null)

  const { data: vigente, isLoading } = useQuery({
    queryKey: ['modelo-scoring', 'vigente'],
    queryFn: () => modeloScoringApiService.obtenerVigente(),
  })

  const [grupos, setGrupos] = useState<GrupoEditState[]>([])
  const [variables, setVariables] = useState<VariableEditState[]>([])
  const [bandas, setBandas] = useState<BandaRiesgoEdit[]>([])
  const [notas, setNotas] = useState('')
  // Cada variable arranca replegada — si no, la pantalla queda con todos los tramos de las
  // ~15 variables desplegados a la vez y hay que hacer scroll interminable para llegar a bandas.
  const [variablesAbiertas, setVariablesAbiertas] = useState<Record<string, boolean>>({})
  // Las variables inactivas (Activa=false) no se pueden eliminar del modelo — su Código está
  // cableado al motor — pero no tiene sentido que un indicador retirado le siga apareciendo al
  // analista en el día a día. Por defecto se ocultan; este toggle las trae de vuelta para
  // reactivarlas si algún día cambia la política.
  const [mostrarInactivas, setMostrarInactivas] = useState(false)

  useEffect(() => {
    if (!vigente) return
    setGrupos(vigente.grupos.map((g) => ({ id: g.id, letra: g.letra, puntajeMaximo: g.puntajeMaximo, descripcion: g.descripcion })))
    setVariables(
      vigente.grupos.flatMap((g) =>
        g.variables.map((v) => ({
          id: v.id,
          codigo: v.codigo,
          nombre: v.nombre,
          tipoDato: v.tipoDato,
          puntajeMaximo: v.puntajeMaximo,
          descripcion: v.descripcion,
          unidadNatural: v.unidadNatural,
          permiteSobrescritura: v.permiteSobrescritura,
          activa: v.activa,
          tramos: v.tramos.map((t) => ({
            tipo: t.valorCategorico != null ? 2 : 1,
            limiteInferior: t.limiteInferior,
            limiteSuperior: t.limiteSuperior,
            valorCategorico: t.valorCategorico,
            etiqueta: t.etiqueta,
            puntaje: t.puntaje,
            orden: t.orden,
          })),
        })),
      ),
    )
    setBandas(
      vigente.bandas.map((b) => ({
        nombre: b.nombre,
        porcentajeDesde: b.porcentajeDesde,
        porcentajeHasta: b.porcentajeHasta,
        decision: b.decision === 'AprobacionAutomatica' ? 1 : b.decision === 'AprobacionCondicionada' ? 2 : 3,
        color: b.color,
      })),
    )
  }, [vigente])

  const mGuardar = useMutation({
    mutationFn: () =>
      modeloScoringApiService.crearVersion({
        notas,
        grupos: grupos.map(({ id: _id, ...g }) => g),
        variables: variables.map(({ id: _id, nombre: _n, tipoDato: _t, ...v }) => v),
        bandas,
      }),
    onSuccess: (nueva) => {
      queryClient.setQueryData(['modelo-scoring', 'vigente'], nueva)
      queryClient.invalidateQueries({ queryKey: ['modelo-scoring', 'historial'] })
      setNotas('')
      setError(null)
    },
    onError: (e) => setError(getApiErrorMessage(e, 'No se pudo guardar la nueva versión.')),
  })

  if (isLoading || !vigente) {
    return <p className="text-sm text-navy-500 dark:text-gray-400">Cargando modelo de scoring…</p>
  }

  const actualizarGrupo = (letra: string, cambios: Partial<GrupoIndicadorEdit>) =>
    setGrupos((prev) => prev.map((g) => (g.letra === letra ? { ...g, ...cambios } : g)))

  const actualizarVariable = (codigo: string, cambios: Partial<VariableScoringEdit>) =>
    setVariables((prev) => prev.map((v) => (v.codigo === codigo ? { ...v, ...cambios } : v)))

  const actualizarTramo = (codigoVariable: string, indice: number, cambios: Partial<VariableEditState['tramos'][number]>) =>
    setVariables((prev) =>
      prev.map((v) =>
        v.codigo === codigoVariable
          ? { ...v, tramos: v.tramos.map((t, i) => (i === indice ? { ...t, ...cambios } : t)) }
          : v,
      ),
    )

  const agregarTramo = (variable: VariableEditState) =>
    setVariables((prev) =>
      prev.map((v) =>
        v.codigo === variable.codigo
          ? {
              ...v,
              tramos: [
                ...v.tramos,
                {
                  tipo: variable.tipoDato === 'Categorico' ? 2 : 1,
                  limiteInferior: null,
                  limiteSuperior: null,
                  valorCategorico: variable.tipoDato === 'Categorico' ? '' : null,
                  etiqueta: '',
                  puntaje: 0,
                  orden: v.tramos.length + 1,
                },
              ],
            }
          : v,
      ),
    )

  const quitarTramo = (codigoVariable: string, indice: number) =>
    setVariables((prev) =>
      prev.map((v) => (v.codigo === codigoVariable ? { ...v, tramos: v.tramos.filter((_, i) => i !== indice) } : v)),
    )

  const actualizarBanda = (indice: number, cambios: Partial<BandaRiesgoEdit>) =>
    setBandas((prev) => prev.map((b, i) => (i === indice ? { ...b, ...cambios } : b)))

  const agregarBanda = () =>
    setBandas((prev) => [...prev, { nombre: '', porcentajeDesde: 0, porcentajeHasta: 0, decision: 3, color: null }])

  const quitarBanda = (indice: number) => setBandas((prev) => prev.filter((_, i) => i !== indice))

  const puedeGuardar = notas.trim().length > 0 && !mGuardar.isPending

  // Suma total del modelo: el puntaje máximo de cada grupo debe cuadrar exactamente en 100 —
  // es la base sobre la que se calcula el porcentaje (obtenido / máximo aplicable) que luego
  // se compara contra las bandas de riesgo. Si no suma 100 el porcentaje deja de tener sentido.
  const sumaGrupos = grupos.reduce((s, g) => s + (Number(g.puntajeMaximo) || 0), 0)
  const modeloCuadra = sumaGrupos === 100

  const tabsGrupos: TabItem[] = grupos.map((grupo) => {
    const todasLasVariablesDelGrupo = variables.filter((v) =>
      vigente.grupos.find((g) => g.letra === grupo.letra)?.variables.some((vv) => vv.codigo === v.codigo),
    )
    const inactivasDelGrupo = todasLasVariablesDelGrupo.filter((v) => !v.activa)
    const variablesDelGrupo = mostrarInactivas
      ? todasLasVariablesDelGrupo
      : todasLasVariablesDelGrupo.filter((v) => v.activa)
    // Sumatoria en vivo: sólo las variables activas cuentan para el puntaje máximo del grupo —
    // una inactiva no aporta ni resta al motor (MotorScoring.Evaluar la filtra por completo), así
    // que no debe pesar en si "cuadra" contra lo que el grupo dice que reparte.
    const sumaVariables = todasLasVariablesDelGrupo
      .filter((v) => v.activa)
      .reduce((s, v) => s + (Number(v.puntajeMaximo) || 0), 0)
    const grupoCuadra = sumaVariables === grupo.puntajeMaximo
    return {
      id: grupo.id,
      label: `Grupo ${grupo.letra}`,
      icon: <Layers size={14} />,
      content: (
        <div>
          <div className="mb-4 grid grid-cols-1 gap-4 sm:grid-cols-2">
            <Input
              label="Puntaje máximo del grupo"
              type="number"
              step="0.01"
              value={grupo.puntajeMaximo}
              onChange={(e) => actualizarGrupo(grupo.letra, { puntajeMaximo: Number(e.target.value) })}
            />
            <Input
              label="Descripción"
              value={grupo.descripcion ?? ''}
              onChange={(e) => actualizarGrupo(grupo.letra, { descripcion: e.target.value || null })}
            />
          </div>

          <div
            className={`mb-4 flex items-center justify-between rounded-md border px-3 py-2 text-sm ${
              grupoCuadra
                ? 'border-green-200 bg-green-50 text-green-700 dark:border-green-900 dark:bg-green-900/20 dark:text-green-400'
                : 'border-amber-200 bg-amber-50 text-amber-700 dark:border-amber-900 dark:bg-amber-900/20 dark:text-amber-400'
            }`}
          >
            <span>Suma del puntaje máximo de las variables</span>
            <span className="font-semibold tabular-nums">
              {sumaVariables} / {grupo.puntajeMaximo} pts
              {!grupoCuadra && (sumaVariables > grupo.puntajeMaximo ? ' — excede el límite del grupo' : ' — falta para completar el grupo')}
            </span>
          </div>

          {inactivasDelGrupo.length > 0 && (
            <label className="mb-4 flex w-fit items-center gap-2 text-xs text-navy-500 dark:text-gray-400">
              <input
                type="checkbox"
                checked={mostrarInactivas}
                onChange={(e) => setMostrarInactivas(e.target.checked)}
              />
              <EyeOff size={12} />
              Mostrar {inactivasDelGrupo.length === 1 ? 'la variable inactiva' : `las ${inactivasDelGrupo.length} variables inactivas`} de este modelo
            </label>
          )}

          <div className="flex flex-col gap-4">
            {variablesDelGrupo.map((variable) => {
              const abierta = variablesAbiertas[variable.id] ?? false
              const maxTramo = variable.tramos.reduce((m, t) => Math.max(m, t.puntaje), 0)
              const tramoExcede = variable.tramos.some((t) => t.puntaje > variable.puntajeMaximo)
              return (
              <div key={variable.id} className="overflow-hidden rounded-md border border-navy-100 dark:border-gray-700">
                <button
                  type="button"
                  onClick={() => setVariablesAbiertas((prev) => ({ ...prev, [variable.id]: !abierta }))}
                  className="flex w-full items-center gap-2 px-3 py-2.5 text-left hover:bg-navy-50 dark:hover:bg-gray-700/40"
                >
                  {abierta ? <ChevronDown size={14} className="shrink-0 text-navy-400 dark:text-gray-500" /> : <ChevronRight size={14} className="shrink-0 text-navy-400 dark:text-gray-500" />}
                  <span className="flex-1 truncate text-sm font-medium text-navy-900 dark:text-gray-100">
                    {variable.nombre} <span className="font-normal text-navy-400 dark:text-gray-500">({variable.codigo})</span>
                  </span>
                  <span
                    className={`text-xs font-semibold tabular-nums ${
                      tramoExcede ? 'text-red-600 dark:text-red-400' : 'text-navy-500 dark:text-gray-400'
                    }`}
                  >
                    tramos {maxTramo}/{variable.puntajeMaximo} pts
                  </span>
                  <Badge variant="neutral">{variable.tipoDato}</Badge>
                </button>

                {abierta && (
                <div className="border-t border-navy-100 p-3 dark:border-gray-700">
                <div className="mb-3 grid grid-cols-1 gap-3 sm:grid-cols-2">
                  <Input
                    label="Puntaje máximo"
                    type="number"
                    step="0.01"
                    value={variable.puntajeMaximo}
                    onChange={(e) => actualizarVariable(variable.codigo, { puntajeMaximo: Number(e.target.value) })}
                  />
                  <Input
                    label="Unidad natural"
                    value={variable.unidadNatural ?? ''}
                    onChange={(e) => actualizarVariable(variable.codigo, { unidadNatural: e.target.value || null })}
                  />
                  <div className="sm:col-span-2">
                    <Input
                      label="Descripción (visible al analista)"
                      value={variable.descripcion ?? ''}
                      onChange={(e) => actualizarVariable(variable.codigo, { descripcion: e.target.value || null })}
                    />
                  </div>
                  <label className="flex items-center gap-2 text-sm text-navy-900 dark:text-gray-200">
                    <input
                      type="checkbox"
                      checked={variable.permiteSobrescritura}
                      onChange={(e) => actualizarVariable(variable.codigo, { permiteSobrescritura: e.target.checked })}
                    />
                    Permite sobrescritura manual
                  </label>
                  <label className="flex items-center gap-2 text-sm text-navy-900 dark:text-gray-200">
                    <input
                      type="checkbox"
                      checked={variable.activa}
                      onChange={(e) => actualizarVariable(variable.codigo, { activa: e.target.checked })}
                    />
                    Activa
                  </label>
                </div>

                <p className="mb-2 text-xs font-medium uppercase tracking-wide text-navy-400 dark:text-gray-500">
                  Tramos
                </p>
                <div className="flex flex-col gap-2">
                  {variable.tramos.map((tramo, indice) => (
                    <div key={indice} className="grid grid-cols-1 items-end gap-2 sm:grid-cols-5">
                      <Input
                        label="Etiqueta"
                        value={tramo.etiqueta}
                        onChange={(e) => actualizarTramo(variable.codigo, indice, { etiqueta: e.target.value })}
                      />
                      {variable.tipoDato === 'Categorico' ? (
                        <Input
                          label="Valor categórico"
                          value={tramo.valorCategorico ?? ''}
                          onChange={(e) => actualizarTramo(variable.codigo, indice, { valorCategorico: e.target.value })}
                        />
                      ) : (
                        <>
                          <Input
                            label="Desde (inclusive)"
                            type="number"
                            placeholder="sin piso"
                            value={tramo.limiteInferior ?? ''}
                            onChange={(e) =>
                              actualizarTramo(variable.codigo, indice, {
                                limiteInferior: e.target.value === '' ? null : Number(e.target.value),
                              })
                            }
                          />
                          <Input
                            label="Hasta (exclusive)"
                            type="number"
                            placeholder="sin techo"
                            value={tramo.limiteSuperior ?? ''}
                            onChange={(e) =>
                              actualizarTramo(variable.codigo, indice, {
                                limiteSuperior: e.target.value === '' ? null : Number(e.target.value),
                              })
                            }
                          />
                        </>
                      )}
                      <Input
                        label="Puntaje"
                        type="number"
                        step="0.01"
                        value={tramo.puntaje}
                        onChange={(e) => actualizarTramo(variable.codigo, indice, { puntaje: Number(e.target.value) })}
                      />
                      <Button variant="secondary" onClick={() => quitarTramo(variable.codigo, indice)}>
                        <Trash2 size={14} />
                      </Button>
                    </div>
                  ))}
                  <Button
                    variant="secondary"
                    className="w-fit"
                    onClick={() => agregarTramo(variable)}
                  >
                    <Plus size={14} />
                    Agregar tramo
                  </Button>
                </div>
                </div>
                )}
              </div>
              )
            })}
          </div>
        </div>
      ),
    }
  })

  const tabs: TabItem[] = [
    ...tabsGrupos,
    {
      id: 'bandas',
      label: 'Bandas de riesgo',
      icon: <Percent size={14} />,
      content: (
        <div>
          <p className="mb-3 text-xs text-navy-500 dark:text-gray-400">
            Deben cubrir 0% a 100% sin huecos ni solapamiento.
          </p>
          <div className="flex flex-col gap-3">
            {bandas.map((banda, indice) => (
              <div key={indice} className="grid grid-cols-1 items-end gap-2 sm:grid-cols-5">
                <Input label="Nombre" value={banda.nombre} onChange={(e) => actualizarBanda(indice, { nombre: e.target.value })} />
                <Input
                  label="Desde (%)"
                  type="number"
                  value={banda.porcentajeDesde}
                  onChange={(e) => actualizarBanda(indice, { porcentajeDesde: Number(e.target.value) })}
                />
                <Input
                  label="Hasta (%)"
                  type="number"
                  value={banda.porcentajeHasta}
                  onChange={(e) => actualizarBanda(indice, { porcentajeHasta: Number(e.target.value) })}
                />
                <Select
                  label="Decisión"
                  value={banda.decision}
                  onChange={(e) => actualizarBanda(indice, { decision: Number(e.target.value) })}
                >
                  {Object.entries(decisionLabels).map(([value, label]) => (
                    <option key={value} value={value}>
                      {label}
                    </option>
                  ))}
                </Select>
                <Button variant="secondary" onClick={() => quitarBanda(indice)}>
                  <Trash2 size={14} />
                </Button>
              </div>
            ))}
            <Button variant="secondary" className="w-fit" onClick={agregarBanda}>
              <Plus size={14} />
              Agregar banda
            </Button>
          </div>
        </div>
      ),
    },
  ]

  return (
    <div className="flex flex-col gap-6 pb-10">
      <div className="flex items-start justify-between gap-3">
        <div>
          <h1 className="text-xl font-semibold text-navy-950 dark:text-gray-50">Configuración del modelo de scoring</h1>
          <p className="text-sm text-navy-500 dark:text-gray-400">
            Editando a partir de la versión vigente (v{vigente.numeroVersion}). Guardar crea una{' '}
            <strong>nueva versión</strong> y la activa — la anterior queda archivada pero conservada, porque las
            evaluaciones ya hechas la siguen referenciando y no deben cambiar.
          </p>
        </div>
        <Link to="/administracion/scoring/historial">
          <Button variant="secondary" className="shrink-0">
            <History size={16} />
            Ver historial de versiones
          </Button>
        </Link>
      </div>

      <div
        className={`flex items-center justify-between rounded-md border px-4 py-3 text-sm ${
          modeloCuadra
            ? 'border-green-200 bg-green-50 text-green-700 dark:border-green-900 dark:bg-green-900/20 dark:text-green-400'
            : 'border-amber-200 bg-amber-50 text-amber-700 dark:border-amber-900 dark:bg-amber-900/20 dark:text-amber-400'
        }`}
      >
        <span className="font-medium">Suma del puntaje máximo de todos los grupos</span>
        <span className="font-semibold tabular-nums">
          {sumaGrupos} / 100 pts
          {!modeloCuadra && (sumaGrupos > 100 ? ' — excede el máximo del modelo' : ' — falta para completar el modelo')}
        </span>
      </div>

      {error && (
        <div className="flex items-center justify-between rounded-md bg-red-50 px-4 py-3 text-sm text-red-700 dark:bg-red-900/30 dark:text-red-400">
          <span>{error}</span>
          <button onClick={() => setError(null)} className="font-medium underline">cerrar</button>
        </div>
      )}

      <Card>
        <Tabs tabs={tabs} contentClassName="min-h-[420px]" />
      </Card>

      <Card title="Motivo del cambio">
        <p className="mb-2 text-xs text-navy-500 dark:text-gray-400">
          Obligatorio — queda como registro de auditoría de por qué cambió el modelo.
        </p>
        <textarea
          value={notas}
          onChange={(e) => setNotas(e.target.value)}
          rows={2}
          placeholder="Ej. Ajuste de tramos de score de buró tras revisión de comité de riesgo."
          className="w-full rounded-md border border-navy-200 px-3 py-2 text-sm dark:border-gray-600 dark:bg-gray-800 dark:text-gray-100"
        />
      </Card>

      <div className="flex justify-end gap-3">
        <Button disabled={!puedeGuardar} onClick={() => mGuardar.mutate()}>
          {mGuardar.isPending ? 'Guardando…' : 'Guardar como nueva versión y activar'}
        </Button>
      </div>
    </div>
  )
}
