import { useEffect, useState } from 'react'
import { Link } from 'react-router'
import { ArrowLeft, Ban, CircleCheck, Plus } from 'lucide-react'
import { Button, Card, Input } from '../../components/ui'
import { getApiErrorMessage } from '../../services/apiError'
import { useRoles, usePermisos, useRolMutations } from '../../hooks/useRoles'
import type { PermisoApi } from '../../services/rolesService'

/**
 * Roles y Permisos (Fase 14, ampliada en docs/PLAN-Productos-Cargos-Roles.md §3). Permisos sigue
 * siendo un catálogo fijo (sólo el código sabe verificarlos); Roles ya admite alta y
 * activar/inactivar — la matriz Rol×Permiso se reconfigura eligiendo el rol y guardando el set
 * completo de permisos tildados (reemplaza, no acumula — ver ActualizarPermisosRolHandler).
 */
export function RolesPermisosPage() {
  const { data: roles, isLoading: cargandoRoles } = useRoles()
  const { data: permisos, isLoading: cargandoPermisos } = usePermisos()
  const { actualizarPermisos, crear, cambiarEstado } = useRolMutations()

  const [rolId, setRolId] = useState<number | null>(null)
  const [permisosIds, setPermisosIds] = useState<number[]>([])
  const [error, setError] = useState<string | null>(null)
  const [guardado, setGuardado] = useState(false)
  const [mostrarAlta, setMostrarAlta] = useState(false)

  const rolSeleccionado = roles?.find((r) => r.id === rolId) ?? null

  useEffect(() => {
    if (rolSeleccionado) {
      setPermisosIds(rolSeleccionado.permisos.map((p) => p.id))
    }
    // rolSeleccionado cambia de referencia en cada refetch — comparar por id evita reventar la
    // selección del usuario cada vez que React Query revalida en segundo plano.
    // eslint-disable-next-line react-hooks/exhaustive-deps
  }, [rolId])

  const seleccionarRol = (id: number) => {
    setRolId(id)
    setError(null)
    setGuardado(false)
  }

  const togglePermiso = (id: number) => {
    setGuardado(false)
    setPermisosIds((prev) => (prev.includes(id) ? prev.filter((p) => p !== id) : [...prev, id]))
  }

  const guardar = () => {
    if (!rolId) return
    setError(null)
    setGuardado(false)
    actualizarPermisos.mutate(
      { rolId, permisosIds },
      {
        onSuccess: () => setGuardado(true),
        onError: (e) => setError(getApiErrorMessage(e, 'No se pudieron actualizar los permisos.')),
      },
    )
  }

  const handleCambiarEstado = () => {
    if (!rolSeleccionado) return
    setError(null)
    cambiarEstado.mutate(
      { rolId: rolSeleccionado.id, activo: !rolSeleccionado.activo },
      { onError: (e) => setError(getApiErrorMessage(e, 'No se pudo cambiar el estado del rol.')) },
    )
  }

  const permisosPorModulo = (permisos ?? []).reduce<Record<string, PermisoApi[]>>((acc, p) => {
    (acc[p.modulo] ??= []).push(p)
    return acc
  }, {})

  return (
    <div className="flex flex-col gap-4 pb-10">
      <div className="flex items-center justify-between">
        <div className="flex items-center gap-3">
          <Link to="/administracion/usuarios" className="text-navy-500 hover:text-navy-800 dark:text-gray-400">
            <ArrowLeft size={20} />
          </Link>
          <h1 className="text-xl font-semibold text-navy-950 dark:text-gray-50">Roles y permisos</h1>
        </div>
        <Button variant="secondary" onClick={() => setMostrarAlta((v) => !v)}>
          <Plus size={16} />
          Nuevo rol
        </Button>
      </div>

      {error && (
        <div className="rounded-md bg-red-50 px-4 py-3 text-sm text-red-700 dark:bg-red-900/30 dark:text-red-400">
          {error}
        </div>
      )}

      {mostrarAlta && (
        <NuevoRolForm
          permisos={permisos ?? []}
          onCreado={() => setMostrarAlta(false)}
          onError={(msg) => setError(msg)}
          crear={crear}
        />
      )}

      <Card title="Rol">
        <div className="flex flex-wrap gap-2">
          {(roles ?? []).map((r) => (
            <button
              key={r.id}
              type="button"
              onClick={() => seleccionarRol(r.id)}
              className={`flex items-center gap-1.5 rounded-full px-3 py-1.5 text-sm font-medium transition-colors ${
                rolId === r.id
                  ? 'bg-navy-800 text-white dark:bg-navy-600'
                  : 'bg-navy-50 text-navy-700 hover:bg-navy-100 dark:bg-gray-800 dark:text-gray-300 dark:hover:bg-gray-700'
              } ${!r.activo ? 'opacity-50' : ''}`}
            >
              {r.nombre}
              {!r.activo && <span className="text-[10px] uppercase">inactivo</span>}
            </button>
          ))}
          {cargandoRoles && <span className="text-sm text-navy-500 dark:text-gray-400">Cargando…</span>}
        </div>
      </Card>

      {rolSeleccionado && (
        <Card
          title={`Permisos de ${rolSeleccionado.nombre}`}
          actions={
            <button
              type="button"
              onClick={handleCambiarEstado}
              disabled={cambiarEstado.isPending}
              className="inline-flex items-center gap-1 text-xs text-navy-600 hover:underline disabled:opacity-50 dark:text-gray-300"
            >
              {rolSeleccionado.activo ? <Ban size={13} /> : <CircleCheck size={13} />}
              {rolSeleccionado.activo ? 'Inactivar rol' : 'Activar rol'}
            </button>
          }
        >
          <div className="flex flex-col gap-4">
            {rolSeleccionado.descripcion && (
              <p className="text-sm text-navy-500 dark:text-gray-400">{rolSeleccionado.descripcion}</p>
            )}
            {cargandoPermisos ? (
              <p className="text-sm text-navy-500 dark:text-gray-400">Cargando permisos…</p>
            ) : (
              Object.entries(permisosPorModulo).map(([modulo, items]) => (
                <div key={modulo} className="flex flex-col gap-2">
                  <p className="text-xs font-semibold uppercase tracking-wide text-navy-500 dark:text-gray-400">
                    {modulo}
                  </p>
                  <div className="flex flex-col gap-1.5 pl-1">
                    {items.map((p) => (
                      <label key={p.id} className="flex items-center gap-2 text-sm text-navy-800 dark:text-gray-200">
                        <input type="checkbox" checked={permisosIds.includes(p.id)} onChange={() => togglePermiso(p.id)} />
                        {p.nombre}
                      </label>
                    ))}
                  </div>
                </div>
              ))
            )}

            <div className="flex items-center gap-3 border-t border-navy-100 pt-4 dark:border-gray-700">
              <Button onClick={guardar} disabled={actualizarPermisos.isPending}>
                {actualizarPermisos.isPending ? 'Guardando…' : 'Guardar permisos'}
              </Button>
              {guardado && <span className="text-sm text-green-700 dark:text-green-400">Permisos actualizados.</span>}
            </div>
          </div>
        </Card>
      )}
    </div>
  )
}

interface NuevoRolFormProps {
  permisos: PermisoApi[]
  onCreado: () => void
  onError: (mensaje: string) => void
  crear: ReturnType<typeof useRolMutations>['crear']
}

function NuevoRolForm({ permisos, onCreado, onError, crear }: NuevoRolFormProps) {
  const [codigo, setCodigo] = useState('')
  const [nombre, setNombre] = useState('')
  const [descripcion, setDescripcion] = useState('')
  const [permisosIds, setPermisosIds] = useState<number[]>([])

  const togglePermiso = (id: number) =>
    setPermisosIds((prev) => (prev.includes(id) ? prev.filter((p) => p !== id) : [...prev, id]))

  const permisosPorModulo = permisos.reduce<Record<string, PermisoApi[]>>((acc, p) => {
    (acc[p.modulo] ??= []).push(p)
    return acc
  }, {})

  const confirmar = () => {
    crear.mutate(
      { codigo: codigo.trim(), nombre: nombre.trim(), descripcion: descripcion.trim() || undefined, permisosIds },
      { onSuccess: onCreado, onError: (e) => onError(getApiErrorMessage(e, 'No se pudo crear el rol.')) },
    )
  }

  return (
    <Card title="Nuevo rol operativo">
      <div className="flex flex-col gap-4">
        <div className="grid grid-cols-2 gap-3">
          <Input label="Código" value={codigo} onChange={(e) => setCodigo(e.target.value)} placeholder="GESTOR_CARTERA" />
          <Input label="Nombre" value={nombre} onChange={(e) => setNombre(e.target.value)} placeholder="Gestor de cartera" />
        </div>
        <Input label="Descripción (opcional)" value={descripcion} onChange={(e) => setDescripcion(e.target.value)} />

        <div className="flex flex-col gap-3">
          <span className="text-sm font-medium text-navy-900 dark:text-gray-200">Permisos iniciales</span>
          {Object.entries(permisosPorModulo).map(([modulo, items]) => (
            <div key={modulo} className="flex flex-col gap-1.5">
              <p className="text-xs font-semibold uppercase tracking-wide text-navy-500 dark:text-gray-400">{modulo}</p>
              <div className="flex flex-wrap gap-x-4 gap-y-1 pl-1">
                {items.map((p) => (
                  <label key={p.id} className="flex items-center gap-1.5 text-sm text-navy-800 dark:text-gray-200">
                    <input type="checkbox" checked={permisosIds.includes(p.id)} onChange={() => togglePermiso(p.id)} />
                    {p.nombre}
                  </label>
                ))}
              </div>
            </div>
          ))}
        </div>

        <div className="flex justify-end gap-2 border-t border-navy-100 pt-4 dark:border-gray-700">
          <Button variant="secondary" onClick={onCreado}>
            Cancelar
          </Button>
          <Button onClick={confirmar} disabled={!codigo.trim() || !nombre.trim() || crear.isPending}>
            {crear.isPending ? 'Creando…' : 'Crear rol'}
          </Button>
        </div>
      </div>
    </Card>
  )
}
