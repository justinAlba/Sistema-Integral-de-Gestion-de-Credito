// Forma exacta de SIGEC.API.Contracts.Solicitudes.SolicitudDto (camelCase de ASP.NET Core).

export interface CondicionCreditoApi {
  id: string
  tipo: number
  monto: number
  plazoMeses: number
  tasaAnual: number
  tasaMoratoria: number
  metodoAmortizacion: number
  periodicidad: number
  montoInicial: number
  incluyeSeguro: boolean
  comisionPorcentaje: number
  diasGracia: number
  diaPago: number | null
  cuotaCalculada: number | null
  fechaInicioPrevista: string | null
}

export interface RelacionadoSolicitudApi {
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

export interface GarantiaVehiculoApi {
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

export interface GarantiaInmuebleApi {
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

export interface GarantiaApi {
  id: string
  tipoGarantiaId: number
  grupoGarantiaId: number
  descripcion: string
  valorTasado: number
  fechaTasacion: string | null
  fechaVencimientoTasacion: string | null
  ubicacionOMatricula: string | null
  estado: number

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

  datosVehiculo: GarantiaVehiculoApi | null
  datosInmueble: GarantiaInmuebleApi | null
}

export interface SolicitudApi {
  id: string
  numeroSolicitud: string
  clienteId: string
  clienteNombreCompleto: string
  tipoProductoId: number
  destinoCreditoId: number
  clasificacionPrestamoId: number | null
  estado: number
  fechaSolicitud: string
  analistaAsignadoId: string | null
  notasAdicionales: string | null
  razonRechazoId: number | null
  motivoRechazo: string | null
  fechaDecision: string | null
  fechaModificacion: string | null
  condicionesCredito: CondicionCreditoApi[]
  relacionados: RelacionadoSolicitudApi[]
  garantias: GarantiaApi[]
}

export interface SolicitudListItemApi {
  id: string
  numeroSolicitud: string
  clienteId: string
  clienteNombreCompleto: string
  tipoProductoId: number
  estado: number
  fechaSolicitud: string
  montoSolicitado: number | null
}
