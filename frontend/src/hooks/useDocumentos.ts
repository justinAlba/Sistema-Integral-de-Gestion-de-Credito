import { useMutation, useQuery, useQueryClient } from '@tanstack/react-query'
import { documentosService } from '../services/documentosService'
import type { DocumentoAdjunto, TipoDocumento } from '../types/documento'

export function useDocumentosCliente(clienteId: string | undefined) {
  return useQuery({
    queryKey: ['documentos', 'cliente', clienteId],
    queryFn: () => documentosService.listarPorCliente(clienteId!),
    enabled: Boolean(clienteId),
  })
}

export function useDocumentosSolicitud(solicitudId: string | undefined, tiposExtra: TipoDocumento[] = []) {
  return useQuery({
    queryKey: ['documentos', 'solicitud', solicitudId, tiposExtra],
    queryFn: () => documentosService.listarPorSolicitud(solicitudId!, tiposExtra),
    enabled: Boolean(solicitudId),
  })
}

export function useActualizarDocumento(
  contexto: 'cliente' | 'solicitud',
  entidadId: string | undefined,
) {
  const queryClient = useQueryClient()
  return useMutation({
    mutationFn: ({
      documentoId,
      cambios,
    }: {
      documentoId: string
      cambios: Partial<Pick<DocumentoAdjunto, 'estado' | 'nombreArchivo' | 'notas'>>
    }) => documentosService.actualizar(contexto, entidadId!, documentoId, cambios),
    onSuccess: () => {
      queryClient.invalidateQueries({ queryKey: ['documentos', contexto, entidadId] })
    },
  })
}
