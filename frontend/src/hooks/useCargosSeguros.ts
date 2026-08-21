import { useMutation, useQuery, useQueryClient } from '@tanstack/react-query'
import { cargosSegurosService } from '../services/cargosSegurosService'

const CLAVE_EMPRESAS = ['empresas-proveedoras']
const CLAVE_TIPOS = ['tipos-cargo-seguro']
const CLAVE_CONFIGURACIONES = ['configuraciones-cargo-seguro']

export function useEmpresasProveedoras() {
  return useQuery({ queryKey: CLAVE_EMPRESAS, queryFn: cargosSegurosService.listarEmpresas })
}

export function useTiposCargoSeguro() {
  return useQuery({ queryKey: CLAVE_TIPOS, queryFn: cargosSegurosService.listarTipos })
}

export function useConfiguracionesCargoSeguro() {
  return useQuery({ queryKey: CLAVE_CONFIGURACIONES, queryFn: cargosSegurosService.listarConfiguraciones })
}

export function useCargoSeguroMutations() {
  const queryClient = useQueryClient()

  const crearEmpresa = useMutation({
    mutationFn: cargosSegurosService.crearEmpresa,
    onSuccess: () => queryClient.invalidateQueries({ queryKey: CLAVE_EMPRESAS }),
  })
  const cambiarEstadoEmpresa = useMutation({
    mutationFn: ({ id, activo }: { id: number; activo: boolean }) => cargosSegurosService.cambiarEstadoEmpresa(id, activo),
    onSuccess: () => queryClient.invalidateQueries({ queryKey: CLAVE_EMPRESAS }),
  })

  const crearTipo = useMutation({
    mutationFn: cargosSegurosService.crearTipo,
    onSuccess: () => queryClient.invalidateQueries({ queryKey: CLAVE_TIPOS }),
  })
  const cambiarEstadoTipo = useMutation({
    mutationFn: ({ id, activo }: { id: number; activo: boolean }) => cargosSegurosService.cambiarEstadoTipo(id, activo),
    onSuccess: () => queryClient.invalidateQueries({ queryKey: CLAVE_TIPOS }),
  })

  const crearConfiguracion = useMutation({
    mutationFn: cargosSegurosService.crearConfiguracion,
    onSuccess: () => queryClient.invalidateQueries({ queryKey: CLAVE_CONFIGURACIONES }),
  })
  const cambiarEstadoConfiguracion = useMutation({
    mutationFn: ({ id, activo }: { id: number; activo: boolean }) => cargosSegurosService.cambiarEstadoConfiguracion(id, activo),
    onSuccess: () => queryClient.invalidateQueries({ queryKey: CLAVE_CONFIGURACIONES }),
  })

  return { crearEmpresa, cambiarEstadoEmpresa, crearTipo, cambiarEstadoTipo, crearConfiguracion, cambiarEstadoConfiguracion }
}
