import { useMutation, useQuery, useQueryClient } from '@tanstack/react-query'
import { usuariosService } from '../services/usuariosService'
import type { ActualizarUsuarioPayload, CrearUsuarioPayload } from '../services/usuariosService'

const CLAVE = ['usuarios']

export function useUsuarios() {
  return useQuery({ queryKey: CLAVE, queryFn: usuariosService.listar })
}

export function useUsuarioMutations() {
  const queryClient = useQueryClient()
  const invalidar = () => queryClient.invalidateQueries({ queryKey: CLAVE })

  const crear = useMutation({
    mutationFn: (payload: CrearUsuarioPayload) => usuariosService.crear(payload),
    onSuccess: invalidar,
  })

  const actualizar = useMutation({
    mutationFn: ({ id, payload }: { id: string; payload: ActualizarUsuarioPayload }) =>
      usuariosService.actualizar(id, payload),
    onSuccess: invalidar,
  })

  const cambiarEstado = useMutation({
    mutationFn: ({ id, activo }: { id: string; activo: boolean }) => usuariosService.cambiarEstado(id, activo),
    onSuccess: invalidar,
  })

  const resetearContrasena = useMutation({
    mutationFn: ({ id, contrasenaNueva }: { id: string; contrasenaNueva: string }) =>
      usuariosService.resetearContrasena(id, contrasenaNueva),
  })

  const asignarRoles = useMutation({
    mutationFn: ({ id, rolesIds }: { id: string; rolesIds: number[] }) => usuariosService.asignarRoles(id, rolesIds),
    onSuccess: invalidar,
  })

  return { crear, actualizar, cambiarEstado, resetearContrasena, asignarRoles }
}
