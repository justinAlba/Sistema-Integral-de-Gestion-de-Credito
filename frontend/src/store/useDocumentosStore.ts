import { create } from 'zustand'
import { persist } from 'zustand/middleware'
import { EstadoDocumento, TipoDocumento, type DocumentoAdjunto } from '../types/documento'

/**
 * Checklist de documentos, frontend-only (no hay backend ni almacenamiento
 * real de archivos todavía — "adjuntar" solo guarda el nombre del archivo).
 * Se guarda por contexto: `documentosCliente[clienteId]` /
 * `documentosSolicitud[solicitudId]`, cada uno con su propia lista de
 * documentos requeridos.
 */

function nuevoDocumento(tipo: TipoDocumento): DocumentoAdjunto {
  return {
    id: crypto.randomUUID(),
    tipo,
    estado: EstadoDocumento.Pendiente,
    nombreArchivo: null,
    notas: null,
    fechaActualizacion: new Date().toISOString().slice(0, 10),
  }
}

export const DOCUMENTOS_REQUERIDOS_CLIENTE: TipoDocumento[] = [
  TipoDocumento.CedulaIdentidad,
  TipoDocumento.ComprobanteIngresos,
  TipoDocumento.ComprobanteDomicilio,
]

export const DOCUMENTOS_REQUERIDOS_SOLICITUD: TipoDocumento[] = [
  TipoDocumento.ReferenciasPersonales,
  TipoDocumento.ReferenciasComerciales,
  TipoDocumento.EstadosBancarios,
]

interface DocumentosState {
  documentosCliente: Record<string, DocumentoAdjunto[]>
  documentosSolicitud: Record<string, DocumentoAdjunto[]>

  obtenerDocumentosCliente: (clienteId: string) => DocumentoAdjunto[]
  obtenerDocumentosSolicitud: (solicitudId: string, tiposExtra?: TipoDocumento[]) => DocumentoAdjunto[]
  actualizarDocumento: (
    contexto: 'cliente' | 'solicitud',
    entidadId: string,
    documentoId: string,
    cambios: Partial<Pick<DocumentoAdjunto, 'estado' | 'nombreArchivo' | 'notas'>>,
  ) => void
}

function listaOInicial(
  registro: Record<string, DocumentoAdjunto[]>,
  entidadId: string,
  tiposRequeridos: TipoDocumento[],
): DocumentoAdjunto[] {
  return registro[entidadId] ?? tiposRequeridos.map(nuevoDocumento)
}

export const useDocumentosStore = create<DocumentosState>()(
  persist(
    (set, get) => ({
      documentosCliente: {},
      documentosSolicitud: {},

      obtenerDocumentosCliente: (clienteId) =>
        listaOInicial(get().documentosCliente, clienteId, DOCUMENTOS_REQUERIDOS_CLIENTE),

      obtenerDocumentosSolicitud: (solicitudId, tiposExtra = []) =>
        listaOInicial(get().documentosSolicitud, solicitudId, [
          ...DOCUMENTOS_REQUERIDOS_SOLICITUD,
          ...tiposExtra,
        ]),

      actualizarDocumento: (contexto, entidadId, documentoId, cambios) => {
        const clave = contexto === 'cliente' ? 'documentosCliente' : 'documentosSolicitud'
        const tiposRequeridos =
          contexto === 'cliente' ? DOCUMENTOS_REQUERIDOS_CLIENTE : DOCUMENTOS_REQUERIDOS_SOLICITUD

        set((state) => {
          const listaActual = state[clave][entidadId] ?? tiposRequeridos.map(nuevoDocumento)
          return {
            [clave]: {
              ...state[clave],
              [entidadId]: listaActual.map((doc) =>
                doc.id === documentoId
                  ? { ...doc, ...cambios, fechaActualizacion: new Date().toISOString().slice(0, 10) }
                  : doc,
              ),
            },
          } as Partial<DocumentosState>
        })
      },
    }),
    { name: 'sigec-mock-documentos' },
  ),
)
