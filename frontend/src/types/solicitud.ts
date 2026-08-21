// Espejo de SIGEC.Domain.Enums — igual convención que types/cliente.ts.

export const EstadoSolicitud = {
  Temporal: 1,
  Creada: 2,
  EnProceso: 3,
  Analisis: 4,
  Aceptada: 5,
  Rechazada: 6,
  Desembolsada: 7,
} as const
export type EstadoSolicitud = (typeof EstadoSolicitud)[keyof typeof EstadoSolicitud]

export const estadoSolicitudLabels: Record<EstadoSolicitud, string> = {
  [EstadoSolicitud.Temporal]: 'Temporal',
  [EstadoSolicitud.Creada]: 'Creada',
  [EstadoSolicitud.EnProceso]: 'En proceso',
  [EstadoSolicitud.Analisis]: 'En análisis',
  [EstadoSolicitud.Aceptada]: 'Aceptada',
  [EstadoSolicitud.Rechazada]: 'Rechazada',
  [EstadoSolicitud.Desembolsada]: 'Desembolsada',
}

export const estadoSolicitudBadgeVariant: Record<
  EstadoSolicitud,
  'success' | 'neutral' | 'danger' | 'warning'
> = {
  [EstadoSolicitud.Temporal]: 'neutral',
  [EstadoSolicitud.Creada]: 'neutral',
  [EstadoSolicitud.EnProceso]: 'warning',
  [EstadoSolicitud.Analisis]: 'warning',
  [EstadoSolicitud.Aceptada]: 'success',
  [EstadoSolicitud.Rechazada]: 'danger',
  [EstadoSolicitud.Desembolsada]: 'success',
}

export const TipoCondicionCredito = {
  Solicitada: 1,
  Recomendada: 2,
  Aprobada: 3,
  Ajustada: 4,
} as const
export type TipoCondicionCredito = (typeof TipoCondicionCredito)[keyof typeof TipoCondicionCredito]

export const MetodoAmortizacion = { Frances: 1, Aleman: 2 } as const
export type MetodoAmortizacion = (typeof MetodoAmortizacion)[keyof typeof MetodoAmortizacion]

export const Periodicidad = { Semanal: 1, Quincenal: 2, Mensual: 3 } as const
export type Periodicidad = (typeof Periodicidad)[keyof typeof Periodicidad]

export const periodicidadLabels: Record<Periodicidad, string> = {
  [Periodicidad.Semanal]: 'Semanal',
  [Periodicidad.Quincenal]: 'Quincenal',
  [Periodicidad.Mensual]: 'Mensual',
}

export const EstadoGarantia = { Activa: 1, Liberada: 2, Ejecutada: 3 } as const
export type EstadoGarantia = (typeof EstadoGarantia)[keyof typeof EstadoGarantia]

// Cheque queda en el enum por si aparece en datos históricos (espejo 1:1 de
// SIGEC.Domain.Enums.MetodoDesembolso), pero el formulario de desembolso sólo ofrece
// Transferencia/Efectivo — ver `metodoDesembolsoOpciones` en SolicitudDetallePage.tsx.
export const MetodoDesembolso = { Transferencia: 1, Cheque: 2, Efectivo: 3 } as const
export type MetodoDesembolso = (typeof MetodoDesembolso)[keyof typeof MetodoDesembolso]
export const metodoDesembolsoLabels: Record<MetodoDesembolso, string> = {
  [MetodoDesembolso.Transferencia]: 'Transferencia',
  [MetodoDesembolso.Cheque]: 'Cheque',
  [MetodoDesembolso.Efectivo]: 'Efectivo',
}

export const MetodoPago = { Efectivo: 1, Transferencia: 2, Cheque: 3, Debito: 4, DescuentoNomina: 5 } as const
export type MetodoPago = (typeof MetodoPago)[keyof typeof MetodoPago]
export const metodoPagoLabels: Record<MetodoPago, string> = {
  [MetodoPago.Efectivo]: 'Efectivo',
  [MetodoPago.Transferencia]: 'Transferencia',
  [MetodoPago.Cheque]: 'Cheque',
  [MetodoPago.Debito]: 'Débito',
  [MetodoPago.DescuentoNomina]: 'Descuento de nómina',
}

export interface CondicionCredito {
  id: string
  tipo: TipoCondicionCredito
  monto: number
  plazoMeses: number
  tasaAnual: number
  tasaMoratoria: number
  metodoAmortizacion: MetodoAmortizacion
  periodicidad: Periodicidad
  montoInicial: number
  incluyeSeguro: boolean
  comisionPorcentaje: number
  diasGracia: number
  diaPago: number | null
  cuotaCalculada: number | null
  fechaInicioPrevista: string | null
}

export interface RelacionadoSolicitud {
  id: string
  clienteId: string
  clienteNombreCompleto: string
  tipoRelacionadoId: number
  esTitular: boolean
  computaIngreso: boolean
  ingresoReconocido: number | null
  justificacionIngreso: string | null
  orden: number
}

/** Validado contra la pestaña "Garantía de Vehículo" del registro de garantías de Advansys
 * — sólo presente cuando el grupo de garantía es Vehículos. */
export interface GarantiaVehiculo {
  tipo: string | null
  marca: string | null
  modelo: string | null
  color: string | null
  anio: number | null
  chasis: string | null
  numeroMotor: string | null
  numeroSerie: string | null
  emisionMatricula: string | null
  placa: string | null
  puertas: number | null
  pasajeros: number | null
  cilindros: number | null
  duenoMatricula: string | null
  cedulaDuenoMatricula: string | null
  esPropio: boolean
  nombreVendedor: string | null
  direccionVendedor: string | null
  cedulaVendedor: string | null
  rncPersonaFisicaVendedor: boolean
  financiadoPor: string | null
  telefonoVendedor: string | null
  compradoACredito: boolean
  matriculaConOposicion: boolean
  valorOrganismoRecaudador: number | null
  valorVenta: number | null
}

/** Validado contra la pestaña "Sobre el Solar" del registro de garantías de Advansys —
 * sólo presente cuando el grupo de garantía es Bienes raíces. */
export interface GarantiaInmueble {
  numeroSolar: string | null
  numeroManzana: string | null
  porcion: string | null
  numeroLibro: string | null
  numeroFolio: string | null
  provinciaId: number | null
  provinciaNombre: string | null
  municipioId: number | null
  municipioNombre: string | null
  propiedadesVivienda: string | null
  estadoVivienda: string | null
  extension: number | null
  parcela: string | null
  distritoCatastral: string | null
  limites: string | null
  valorTerreno: number | null
  areaTerreno: number | null
  valorConstruccion: number | null
  areaConstruccion: number | null
}

export interface Garantia {
  id: string
  tipoGarantiaId: number
  grupoGarantiaId: number
  descripcion: string
  valorTasado: number
  fechaTasacion: string | null
  fechaVencimientoTasacion: string | null
  ubicacionOMatricula: string | null
  estado: EstadoGarantia

  idAlterno: string | null
  direccionPropiedad: string | null
  numeroRegistro: string | null
  esNueva: boolean
  fechaRecibida: string | null
  anioConstruccion: number | null
  propietario: string | null
  garanteId: string | null
  garanteNombre: string | null
  carpetaImagenes: string | null
  notas: string | null

  asegurada: boolean
  aseguradora: string | null
  numeroPoliza: string | null
  fechaPoliza: string | null
  vencePoliza: string | null

  datosVehiculo: GarantiaVehiculo | null
  datosInmueble: GarantiaInmueble | null
}

export interface Solicitud {
  id: string
  numeroSolicitud: string
  clienteId: string
  clienteNombreCompleto: string
  tipoProductoId: number
  destinoCreditoId: number
  clasificacionPrestamoId: number | null
  estado: EstadoSolicitud
  fechaSolicitud: string
  analistaAsignadoId: string | null
  notasAdicionales: string | null
  razonRechazoId: number | null
  motivoRechazo: string | null
  fechaDecision: string | null
  /** Null si nunca se editó. Sirve para detectar si capacidad/evaluación quedaron desactualizadas. */
  fechaModificacion: string | null
  condicionesCredito: CondicionCredito[]
  relacionados: RelacionadoSolicitud[]
  garantias: Garantia[]
}

export interface SolicitudListItem {
  id: string
  numeroSolicitud: string
  clienteId: string
  clienteNombreCompleto: string
  tipoProductoId: number
  estado: EstadoSolicitud
  fechaSolicitud: string
  montoSolicitado: number | null
}
