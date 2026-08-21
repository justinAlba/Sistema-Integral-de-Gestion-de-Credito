import { conLatencia } from './mockLatency'
import { useDocumentosStore } from '../store/useDocumentosStore'
import type { DocumentoAdjunto, TipoDocumento } from '../types/documento'

export const documentosService = {
  async listarPorCliente(clienteId: string): Promise<DocumentoAdjunto[]> {
    return conLatencia(useDocumentosStore.getState().obtenerDocumentosCliente(clienteId), 150)
  },

  async listarPorSolicitud(
    solicitudId: string,
    tiposExtra: TipoDocumento[] = [],
  ): Promise<DocumentoAdjunto[]> {
    return conLatencia(
      useDocumentosStore.getState().obtenerDocumentosSolicitud(solicitudId, tiposExtra),
      150,
    )
  },

  async actualizar(
    contexto: 'cliente' | 'solicitud',
    entidadId: string,
    documentoId: string,
    cambios: Partial<Pick<DocumentoAdjunto, 'estado' | 'nombreArchivo' | 'notas'>>,
  ): Promise<void> {
    useDocumentosStore.getState().actualizarDocumento(contexto, entidadId, documentoId, cambios)
    return conLatencia(undefined, 150)
  },
}
