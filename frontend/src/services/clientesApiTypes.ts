// Forma exacta de los DTOs de SIGEC.API.Contracts.Clientes — sólo la usa clientesService
// para traducir hacia/desde `types/cliente.ts`. Los nombres siguen el JSON tal como lo
// serializa ASP.NET Core (camelCase).

export interface ConyugeApi {
  conyugeClienteId: string | null
  nombres: string
  apellidos: string
  numeroDocumento: string | null
  telefono: string | null
  ocupacion: string | null
  ingresoMensual: number | null
}

export interface ActividadEconomicaApi {
  tipoSituacionLaboral: number
  situacionLaboralId: number
  ocupacion: string | null
  nombreEmpleador: string | null
  fechaIngresoEmpleo: string | null
  ingresoMensual: number
  otrosIngresos: number
  remesas: number
  gastosMensuales: number
  ahorros: number
  cantidadDependientes: number
  activoEfectivo: number
  activoMueble: number
  activoInmueble: number
  pasivoObligatorio: number
  pasivoHipotecario: number
  pasivoOtro: number
  gastoVivienda: number
  tipoViviendaId: number | null
}

export interface EmpresaParticipacionApi {
  id: string
  nombreEmpresa: string
  rnc: string | null
  tipoRelacion: number
  porcentajeParticipacion: number | null
}

export interface ClienteApi {
  id: string
  tipoPersona: number
  tipoDocumento: number
  numeroDocumento: string
  nombres: string
  apellidos: string
  fechaNacimiento: string | null
  sexo: number | null
  nacionalidad: string
  estadoCivil: number | null
  telefono: string
  telefonoAlterno: string | null
  email: string | null
  sectorId: number
  direccion: string
  estado: number
  fechaRegistro: string
  rnc: string | null
  esPep: boolean
  tipoPep: number | null
  administraFondosPublicos: boolean
  fechaInicioExposicionPep: string | null
  fechaFinExposicionPep: string | null
  esGubernamental: boolean
  categoriaRiesgoId: number | null
  limiteCredito: number | null
  enListaSospechosos: boolean
  conyuge: ConyugeApi | null
  actividadEconomica: ActividadEconomicaApi | null
  empresasParticipacion: EmpresaParticipacionApi[]
}

/** Marca/desmarca la lista de sospechosos AML — `PUT /Clientes/{id}/sospechoso`. */
export interface MarcarSospechosoApiPayload {
  enListaSospechosos: boolean
  nota?: string | null
}

/** Fila de auditoría del expediente — `GET /Clientes/{id}/historial`. */
export interface HistorialCambioApi {
  id: string
  entidadTipo: string
  entidadId: string
  campo: string
  valorAnterior: string | null
  valorNuevo: string | null
  fecha: string
  usuarioId: string
  motivo: string | null
}

export interface ClienteListItemApi {
  id: string
  tipoPersona: number
  numeroDocumento: string
  nombreCompleto: string
  telefono: string
  sectorId: number
  estado: number
  fechaRegistro: string
}

export interface PagedResultApi<T> {
  items: T[]
  page: number
  pageSize: number
  totalCount: number
  totalPages: number
}
