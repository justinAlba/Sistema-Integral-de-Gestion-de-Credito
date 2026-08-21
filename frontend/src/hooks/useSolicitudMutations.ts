import { useMutation, useQueryClient } from '@tanstack/react-query'
import { solicitudesService, type CrearSolicitudInput } from '../services/solicitudesService'

/** Mutaciones sobre una Solicitud — conectadas a `SIGEC.API` real (Fase 12). */
export function useSolicitudMutations() {
  const queryClient = useQueryClient()
  const invalidar = () => queryClient.invalidateQueries({ queryKey: ['solicitudes'] })

  const crear = useMutation({
    mutationFn: (datos: CrearSolicitudInput) => solicitudesService.crear(datos),
    onSuccess: invalidar,
  })

  const actualizar = useMutation({
    mutationFn: ({ id, datos }: { id: string; datos: Omit<CrearSolicitudInput, 'clienteId'> }) =>
      solicitudesService.actualizar(id, datos),
    onSuccess: (_datos, variables) => {
      invalidar()
      queryClient.invalidateQueries({ queryKey: ['solicitudes', variables.id] })
    },
  })

  const iniciarProceso = useMutation({
    mutationFn: (id: string) => solicitudesService.iniciarProceso(id),
    onSuccess: invalidar,
  })

  const aceptar = useMutation({
    mutationFn: (id: string) => solicitudesService.aceptar(id),
    onSuccess: invalidar,
  })

  const rechazar = useMutation({
    mutationFn: ({ id, razonRechazoId, motivo }: { id: string; razonRechazoId: number; motivo: string }) =>
      solicitudesService.rechazar(id, razonRechazoId, motivo),
    onSuccess: invalidar,
  })

  const actualizarComputaIngreso = useMutation({
    mutationFn: ({ id, relacionados }: { id: string; relacionados: { relacionadoId: string; computaIngreso: boolean }[] }) =>
      solicitudesService.actualizarComputaIngreso(id, relacionados),
    onSuccess: (_datos, variables) => {
      invalidar()
      queryClient.invalidateQueries({ queryKey: ['solicitudes', variables.id] })
    },
  })

  return { crear, actualizar, iniciarProceso, aceptar, rechazar, actualizarComputaIngreso }
}
