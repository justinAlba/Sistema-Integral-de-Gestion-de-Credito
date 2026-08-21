// Checklist de documentos — frontend-only por ahora (no hay almacenamiento
// real de archivos ni backend para esto todavía; "adjuntar" solo guarda el
// nombre del archivo localmente para simular el flujo).

export const TipoDocumento = {
  CedulaIdentidad: 1,
  ComprobanteIngresos: 2,
  ComprobanteDomicilio: 3,
  ReferenciasPersonales: 4,
  ReferenciasComerciales: 5,
  EstadosBancarios: 6,
  TituloPropiedad: 7,
  MatriculaVehiculo: 8,
  Otro: 9,
} as const
export type TipoDocumento = (typeof TipoDocumento)[keyof typeof TipoDocumento]

export const EstadoDocumento = {
  Pendiente: 1,
  Recibido: 2,
  Verificado: 3,
  Rechazado: 4,
} as const
export type EstadoDocumento = (typeof EstadoDocumento)[keyof typeof EstadoDocumento]

export const tipoDocumentoLabels: Record<TipoDocumento, string> = {
  [TipoDocumento.CedulaIdentidad]: 'Cédula de identidad',
  [TipoDocumento.ComprobanteIngresos]: 'Comprobante de ingresos',
  [TipoDocumento.ComprobanteDomicilio]: 'Comprobante de domicilio',
  [TipoDocumento.ReferenciasPersonales]: 'Referencias personales',
  [TipoDocumento.ReferenciasComerciales]: 'Referencias comerciales',
  [TipoDocumento.EstadosBancarios]: 'Estados bancarios',
  [TipoDocumento.TituloPropiedad]: 'Título de propiedad',
  [TipoDocumento.MatriculaVehiculo]: 'Matrícula de vehículo',
  [TipoDocumento.Otro]: 'Otro',
}

export const estadoDocumentoLabels: Record<EstadoDocumento, string> = {
  [EstadoDocumento.Pendiente]: 'Pendiente',
  [EstadoDocumento.Recibido]: 'Recibido',
  [EstadoDocumento.Verificado]: 'Verificado',
  [EstadoDocumento.Rechazado]: 'Rechazado',
}

export const estadoDocumentoBadgeVariant: Record<
  EstadoDocumento,
  'success' | 'warning' | 'danger' | 'neutral' | 'info'
> = {
  [EstadoDocumento.Pendiente]: 'neutral',
  [EstadoDocumento.Recibido]: 'info',
  [EstadoDocumento.Verificado]: 'success',
  [EstadoDocumento.Rechazado]: 'danger',
}

export interface DocumentoAdjunto {
  id: string
  tipo: TipoDocumento
  estado: EstadoDocumento
  nombreArchivo: string | null
  notas: string | null
  fechaActualizacion: string
}
