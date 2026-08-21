import { useMutation, useQuery, useQueryClient } from '@tanstack/react-query'
import { rolesService } from '../services/rolesService'

const CLAVE_ROLES = ['roles']
const CLAVE_PERMISOS = ['permisos']

export function useRoles() {
  return useQuery({ queryKey: CLAVE_ROLES, queryFn: rolesService.listar })
}

export function usePermisos() {
  return useQuery({ queryKey: CLAVE_PERMISOS, queryFn: rolesService.listarPermisos })
}

export function useRolMutations() {
  const queryClient = useQueryClient()

  const actualizarPermisos = useMutation({
    mutationFn: ({ rolId, permisosIds }: { rolId: number; permisosIds: number[] }) =>
      rolesService.actualizarPermisos(rolId, permisosIds),
    onSuccess: () => queryClient.invalidateQueries({ queryKey: CLAVE_ROLES }),
  })

  const crear = useMutation({
    mutationFn: rolesService.crear,
    onSuccess: () => queryClient.invalidateQueries({ queryKey: CLAVE_ROLES }),
  })

  const cambiarEstado = useMutation({
    mutationFn: ({ rolId, activo }: { rolId: number; activo: boolean }) => rolesService.cambiarEstado(rolId, activo),
    onSuccess: () => queryClient.invalidateQueries({ queryKey: CLAVE_ROLES }),
  })

  return { actualizarPermisos, crear, cambiarEstado }
}
