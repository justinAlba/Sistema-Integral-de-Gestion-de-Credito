import { useState } from 'react'
import { Link } from 'react-router'
import { ArrowLeft, Ban, CircleCheck, KeyRound, Pencil, ShieldCheck, UserPlus } from 'lucide-react'
import { Badge, Button, Card, Table } from '../../components/ui'
import type { TableColumn } from '../../components/ui'
import { getApiErrorMessage } from '../../services/apiError'
import { useUsuarios, useUsuarioMutations } from '../../hooks/useUsuarios'
import type { UsuarioApi } from '../../services/usuariosService'
import { UsuarioModal } from './UsuarioModal'
import { AsignarRolesModal } from './AsignarRolesModal'
import { ResetearContrasenaModal } from './ResetearContrasenaModal'

/**
 * Administración de usuarios (Fase 14). Altas, edición de datos personales, activar/inactivar,
 * reasignar roles y reseteo administrativo de contraseña — todo detrás del permiso de negocio
 * 'Usuarios.Administrar'. La matriz de permisos por rol vive aparte, en /administracion/roles.
 */
export function UsuariosPage() {
  const { data: usuarios, isLoading } = useUsuarios()
  const { cambiarEstado } = useUsuarioMutations()
  const [error, setError] = useState<string | null>(null)
  const [modalUsuario, setModalUsuario] = useState<'nuevo' | UsuarioApi | null>(null)
  const [usuarioRoles, setUsuarioRoles] = useState<UsuarioApi | null>(null)
  const [usuarioReset, setUsuarioReset] = useState<UsuarioApi | null>(null)

  const handleCambiarEstado = (usuario: UsuarioApi) => {
    setError(null)
    cambiarEstado.mutate(
      { id: usuario.id, activo: !usuario.activo },
      { onError: (e) => setError(getApiErrorMessage(e, 'No se pudo cambiar el estado del usuario.')) },
    )
  }

  const columnas: TableColumn<UsuarioApi>[] = [
    {
      header: 'Usuario',
      accessor: (u) => (
        <div>
          <p className="font-medium">{u.nombreUsuario}</p>
          <p className="text-xs text-navy-500 dark:text-gray-400">{u.nombres} {u.apellidos}</p>
        </div>
      ),
    },
    { header: 'Email', accessor: (u) => u.email },
    { header: 'Código', accessor: (u) => u.codigoEmpleado },
    {
      header: 'Roles',
      accessor: (u) => (
        <div className="flex flex-wrap gap-1">
          {u.roles.length === 0 ? (
            <span className="text-xs text-navy-400 dark:text-gray-500">Sin roles</span>
          ) : (
            u.roles.map((r) => (
              <Badge key={r.id} variant="info">
                {r.nombre}
              </Badge>
            ))
          )}
        </div>
      ),
    },
    {
      header: 'Estado',
      accessor: (u) => <Badge variant={u.activo ? 'success' : 'neutral'}>{u.activo ? 'Activo' : 'Inactivo'}</Badge>,
    },
    {
      header: '',
      className: 'text-right',
      accessor: (u) => (
        <div className="flex items-center justify-end gap-3">
          <button
            type="button"
            onClick={() => setModalUsuario(u)}
            className="inline-flex items-center gap-1 text-xs text-navy-600 hover:underline dark:text-gray-300"
          >
            <Pencil size={13} />
            Editar
          </button>
          <button
            type="button"
            onClick={() => setUsuarioRoles(u)}
            className="inline-flex items-center gap-1 text-xs text-navy-600 hover:underline dark:text-gray-300"
          >
            <ShieldCheck size={13} />
            Roles
          </button>
          <button
            type="button"
            onClick={() => setUsuarioReset(u)}
            className="inline-flex items-center gap-1 text-xs text-navy-600 hover:underline dark:text-gray-300"
          >
            <KeyRound size={13} />
            Contraseña
          </button>
          <button
            type="button"
            onClick={() => handleCambiarEstado(u)}
            disabled={cambiarEstado.isPending}
            className="inline-flex items-center gap-1 text-xs text-navy-600 hover:underline disabled:opacity-50 dark:text-gray-300"
          >
            {u.activo ? <Ban size={13} /> : <CircleCheck size={13} />}
            {u.activo ? 'Inactivar' : 'Activar'}
          </button>
        </div>
      ),
    },
  ]

  return (
    <div className="flex flex-col gap-4 pb-10">
      <div className="flex items-center justify-between">
        <div className="flex items-center gap-3">
          <Link to="/administracion" className="text-navy-500 hover:text-navy-800 dark:text-gray-400">
            <ArrowLeft size={20} />
          </Link>
          <h1 className="text-xl font-semibold text-navy-950 dark:text-gray-50">Usuarios</h1>
        </div>
        <div className="flex items-center gap-3">
          <Link to="/administracion/roles" className="text-sm text-navy-600 hover:underline dark:text-gray-300">
            Permisos por rol →
          </Link>
          <Button onClick={() => setModalUsuario('nuevo')}>
            <UserPlus size={16} />
            Nuevo usuario
          </Button>
        </div>
      </div>

      {error && (
        <div className="flex items-center justify-between rounded-md bg-red-50 px-4 py-3 text-sm text-red-700 dark:bg-red-900/30 dark:text-red-400">
          <span>{error}</span>
          <button onClick={() => setError(null)} className="font-medium underline">
            cerrar
          </button>
        </div>
      )}

      <Card title="Usuarios registrados">
        <Table
          columns={columnas}
          data={usuarios ?? []}
          keyField={(u) => u.id}
          emptyMessage={isLoading ? 'Cargando…' : 'No hay usuarios registrados.'}
        />
      </Card>

      {modalUsuario && (
        <UsuarioModal
          usuario={modalUsuario === 'nuevo' ? null : modalUsuario}
          onClose={() => setModalUsuario(null)}
        />
      )}
      {usuarioRoles && <AsignarRolesModal usuario={usuarioRoles} onClose={() => setUsuarioRoles(null)} />}
      {usuarioReset && <ResetearContrasenaModal usuario={usuarioReset} onClose={() => setUsuarioReset(null)} />}
    </div>
  )
}
