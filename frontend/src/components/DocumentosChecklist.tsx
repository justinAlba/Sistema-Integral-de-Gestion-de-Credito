import { useRef } from 'react'
import { Paperclip } from 'lucide-react'
import { Badge, Select } from './ui'
import {
  EstadoDocumento,
  estadoDocumentoBadgeVariant,
  estadoDocumentoLabels,
  tipoDocumentoLabels,
  type DocumentoAdjunto,
} from '../types/documento'

interface DocumentosChecklistProps {
  documentos: DocumentoAdjunto[]
  onActualizar: (
    documentoId: string,
    cambios: Partial<Pick<DocumentoAdjunto, 'estado' | 'nombreArchivo' | 'notas'>>,
  ) => void
}

/**
 * Checklist de documentos reutilizable (Cliente y Solicitud). No hay
 * almacenamiento real de archivos todavía: "Adjuntar" solo registra el
 * nombre del archivo elegido para simular el flujo hasta que exista backend.
 */
export function DocumentosChecklist({ documentos, onActualizar }: DocumentosChecklistProps) {
  const inputRefs = useRef<Record<string, HTMLInputElement | null>>({})

  return (
    <ul className="flex flex-col divide-y divide-navy-100 dark:divide-gray-700">
      {documentos.map((doc) => (
        <li key={doc.id} className="flex flex-col gap-2 py-3 sm:flex-row sm:items-center sm:justify-between">
          <div className="flex items-center gap-3">
            <Badge variant={estadoDocumentoBadgeVariant[doc.estado]}>
              {estadoDocumentoLabels[doc.estado]}
            </Badge>
            <div>
              <p className="text-sm font-medium text-navy-900 dark:text-gray-100">
                {tipoDocumentoLabels[doc.tipo]}
              </p>
              {doc.nombreArchivo && (
                <p className="text-xs text-navy-500 dark:text-gray-400">{doc.nombreArchivo}</p>
              )}
            </div>
          </div>

          <div className="flex items-center gap-2">
            <Select
              value={doc.estado}
              onChange={(e) =>
                onActualizar(doc.id, { estado: Number(e.target.value) as EstadoDocumento })
              }
              className="py-1.5 text-xs"
            >
              {Object.entries(estadoDocumentoLabels).map(([value, label]) => (
                <option key={value} value={value}>
                  {label}
                </option>
              ))}
            </Select>
            <input
              ref={(el) => {
                inputRefs.current[doc.id] = el
              }}
              type="file"
              className="hidden"
              onChange={(e) => {
                const archivo = e.target.files?.[0]
                if (archivo) {
                  onActualizar(doc.id, {
                    nombreArchivo: archivo.name,
                    estado: EstadoDocumento.Recibido,
                  })
                }
              }}
            />
            <button
              type="button"
              onClick={() => inputRefs.current[doc.id]?.click()}
              className="inline-flex items-center gap-1 rounded-md border border-navy-100 px-2.5 py-1.5 text-xs font-medium text-navy-700 hover:bg-navy-50 dark:border-gray-700 dark:text-gray-300 dark:hover:bg-gray-700"
            >
              <Paperclip size={13} />
              Adjuntar
            </button>
          </div>
        </li>
      ))}
    </ul>
  )
}
