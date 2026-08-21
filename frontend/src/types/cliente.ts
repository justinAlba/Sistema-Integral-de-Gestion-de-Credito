// Espejo de los enums de SIGEC.Domain.Enums — el backend serializa enums como
// números, así que los valores deben coincidir 1:1 con el lado C#.
// Se usan objetos `as const` en vez de `enum` de TypeScript porque el
// proyecto corre con `erasableSyntaxOnly` (TS 6), que no permite `enum`.

export const TipoDocumentoIdentidad = {
  Cedula: 1,
  Pasaporte: 2,
  Rnc: 3,
} as const
export type TipoDocumentoIdentidad =
  (typeof TipoDocumentoIdentidad)[keyof typeof TipoDocumentoIdentidad]

/** Física (individuo) o jurídica (empresa) — hallazgo Advansys/GE_CLIE (19,006 físicas, 22
 * jurídicas reales). Decide qué documento aplica: física usa Cédula/Pasaporte, jurídica usa RNC
 * (una empresa no tiene cédula). Ver docs/ANALISIS-FinancRVB-vs-SIGEC.md §1. */
export const TipoPersona = {
  Fisica: 1,
  Juridica: 2,
} as const
export type TipoPersona = (typeof TipoPersona)[keyof typeof TipoPersona]

export const tipoPersonaLabels: Record<TipoPersona, string> = {
  [TipoPersona.Fisica]: 'Física',
  [TipoPersona.Juridica]: 'Jurídica',
}

export const Sexo = {
  Masculino: 1,
  Femenino: 2,
} as const
export type Sexo = (typeof Sexo)[keyof typeof Sexo]

export const EstadoCivil = {
  Soltero: 1,
  Casado: 2,
  UnionLibre: 3,
  Divorciado: 4,
  Viudo: 5,
} as const
export type EstadoCivil = (typeof EstadoCivil)[keyof typeof EstadoCivil]

export const SituacionLaboral = {
  Empleado: 1,
  Independiente: 2,
  Desempleado: 3,
  Jubilado: 4,
  Estudiante: 5,
} as const
export type SituacionLaboral = (typeof SituacionLaboral)[keyof typeof SituacionLaboral]

export const TipoRelacionEmpresa = {
  Propietario: 1,
  Socio: 2,
  Accionista: 3,
  Representante: 4,
} as const
export type TipoRelacionEmpresa =
  (typeof TipoRelacionEmpresa)[keyof typeof TipoRelacionEmpresa]

export const EstadoCliente = {
  Activo: 1,
  Inactivo: 2,
  Vetado: 3,
} as const
export type EstadoCliente = (typeof EstadoCliente)[keyof typeof EstadoCliente]

/** Persona Expuesta Políticamente (Ley 155-17 contra el lavado de activos). Sólo tiene sentido
 * cuando `Cliente.esPep` es verdadero — hallazgo de la comparación contra Advansys/GE_CLIE, ver
 * docs/ANALISIS-FinancRVB-vs-SIGEC.md §2.2. */
export const TipoPep = {
  Nacional: 1,
  Extranjero: 2,
  OrganismoInternacional: 3,
  FamiliarOAsociadoCercano: 4,
} as const
export type TipoPep = (typeof TipoPep)[keyof typeof TipoPep]

export const tipoDocumentoLabels: Record<TipoDocumentoIdentidad, string> = {
  [TipoDocumentoIdentidad.Cedula]: 'Cédula',
  [TipoDocumentoIdentidad.Pasaporte]: 'Pasaporte',
  [TipoDocumentoIdentidad.Rnc]: 'RNC',
}

/** Qué TipoDocumento puede elegirse según TipoPersona — física no tiene RNC como documento
 * propio (eso va aparte, en Cliente.Rnc); jurídica sólo tiene RNC, no cédula. */
export const tiposDocumentoPorPersona: Record<TipoPersona, TipoDocumentoIdentidad[]> = {
  [TipoPersona.Fisica]: [TipoDocumentoIdentidad.Cedula, TipoDocumentoIdentidad.Pasaporte],
  [TipoPersona.Juridica]: [TipoDocumentoIdentidad.Rnc],
}

export const sexoLabels: Record<Sexo, string> = {
  [Sexo.Masculino]: 'Masculino',
  [Sexo.Femenino]: 'Femenino',
}

export const estadoCivilLabels: Record<EstadoCivil, string> = {
  [EstadoCivil.Soltero]: 'Soltero(a)',
  [EstadoCivil.Casado]: 'Casado(a)',
  [EstadoCivil.UnionLibre]: 'Unión libre',
  [EstadoCivil.Divorciado]: 'Divorciado(a)',
  [EstadoCivil.Viudo]: 'Viudo(a)',
}

export const situacionLaboralLabels: Record<SituacionLaboral, string> = {
  [SituacionLaboral.Empleado]: 'Empleado(a)',
  [SituacionLaboral.Independiente]: 'Independiente',
  [SituacionLaboral.Desempleado]: 'Desempleado(a)',
  [SituacionLaboral.Jubilado]: 'Jubilado(a)',
  [SituacionLaboral.Estudiante]: 'Estudiante',
}

export const tipoRelacionEmpresaLabels: Record<TipoRelacionEmpresa, string> = {
  [TipoRelacionEmpresa.Propietario]: 'Propietario(a)',
  [TipoRelacionEmpresa.Socio]: 'Socio(a)',
  [TipoRelacionEmpresa.Accionista]: 'Accionista',
  [TipoRelacionEmpresa.Representante]: 'Representante',
}

export const estadoClienteLabels: Record<EstadoCliente, string> = {
  [EstadoCliente.Activo]: 'Activo',
  [EstadoCliente.Inactivo]: 'Inactivo',
  [EstadoCliente.Vetado]: 'Vetado',
}

export const tipoPepLabels: Record<TipoPep, string> = {
  [TipoPep.Nacional]: 'Nacional',
  [TipoPep.Extranjero]: 'Extranjero',
  [TipoPep.OrganismoInternacional]: 'Organismo internacional',
  [TipoPep.FamiliarOAsociadoCercano]: 'Familiar o asociado cercano',
}

/** Variante de Badge según el estado del cliente. */
export const estadoClienteBadgeVariant: Record<EstadoCliente, 'success' | 'neutral' | 'danger'> = {
  [EstadoCliente.Activo]: 'success',
  [EstadoCliente.Inactivo]: 'neutral',
  [EstadoCliente.Vetado]: 'danger',
}

/** Los 32 divisiones provinciales de República Dominicana (31 provincias + Distrito Nacional). */
export const PROVINCIAS_RD = [
  'Distrito Nacional',
  'Azua',
  'Bahoruco',
  'Barahona',
  'Dajabón',
  'Duarte',
  'Elías Piña',
  'El Seibo',
  'Espaillat',
  'Hato Mayor',
  'Hermanas Mirabal',
  'Independencia',
  'La Altagracia',
  'La Romana',
  'La Vega',
  'María Trinidad Sánchez',
  'Monseñor Nouel',
  'Monte Cristi',
  'Monte Plata',
  'Pedernales',
  'Peravia',
  'Puerto Plata',
  'Samaná',
  'Sánchez Ramírez',
  'San Cristóbal',
  'San José de Ocoa',
  'San Juan',
  'San Pedro de Macorís',
  'Santiago',
  'Santiago Rodríguez',
  'Santo Domingo',
  'Valverde',
] as const

export interface ActividadEconomica {
  id: string
  situacionLaboral: SituacionLaboral
  nombreEmpresaEmpleador: string | null
  cargoOcupacion: string | null
  tiempoLaborandoMeses: number | null
  telefonoEmpleador: string | null
  nombreNegocioPropio: string | null
  tipoNegocio: string | null
  tiempoNegocioMeses: number | null
  ingresoMensual: number
  otrosIngresosMensuales: number
  /** Alimenta la variable "Ingresos vs gastos" del motor de scoring (Evaluaciones). */
  gastosMensualesEstimados: number
  tieneAhorros: boolean
  montoAhorros: number | null
  recibeRemesas: boolean
  montoRemesasMensual: number | null
  cantidadDependientes: number
  /** Patrimonio declarado — hallazgo Advansys/PR_SOLI (activos/pasivos/vivienda), ver
   * docs/PLAN-Productos-Cargos-Roles.md y docs/ANALISIS-FinancRVB-vs-SIGEC.md §3.1. */
  activoEfectivo: number
  activoMueble: number
  activoInmueble: number
  pasivoObligatorio: number
  pasivoHipotecario: number
  pasivoOtro: number
  gastoVivienda: number
  tipoViviendaId: number | null
}

export interface EmpresaParticipacion {
  id: string
  nombreEmpresa: string
  rnc: string | null
  tipoRelacion: TipoRelacionEmpresa
  porcentajeParticipacion: number | null
  actividadEmpresa: string | null
}

export interface Cliente {
  id: string
  /** Física (individuo) o jurídica (empresa) — decide qué del resto aplica. */
  tipoPersona: TipoPersona
  tipoDocumento: TipoDocumentoIdentidad
  numeroDocumento: string
  /** Nombres (física) o razón social (jurídica). */
  nombres: string
  /** Sólo aplica a física — una empresa no tiene apellidos. */
  apellidos: string
  /** null si es jurídica — no aplica. */
  fechaNacimiento: string | null
  /** null si es jurídica — no aplica. */
  sexo: Sexo | null
  nacionalidad: string
  /** null si es jurídica — no aplica. */
  estadoCivil: EstadoCivil | null
  telefono: string
  telefonoAlterno: string | null
  email: string | null
  provincia: string
  municipio: string
  sector: string | null
  direccion: string
  conyugeNombres: string | null
  conyugeApellidos: string | null
  conyugeDocumento: string | null
  conyugeTelefono: string | null
  conyugeOcupacion: string | null
  estado: EstadoCliente
  fechaRegistro: string
  /** Cumplimiento KYC/AML — hallazgo Advansys/GE_CLIE, ver docs/ANALISIS-FinancRVB-vs-SIGEC.md §2.2. */
  rnc: string | null
  esPep: boolean
  tipoPep: TipoPep | null
  administraFondosPublicos: boolean
  fechaInicioExposicionPep: string | null
  fechaFinExposicionPep: string | null
  esGubernamental: boolean
  categoriaRiesgoId: number | null
  limiteCredito: number | null
  /** Marca AML — `PUT /Clientes/{id}/sospechoso`, endpoint dedicado con auditoría. */
  enListaSospechosos: boolean
  actividadEconomica: ActividadEconomica | null
  empresasParticipacion: EmpresaParticipacion[]
}

/** Una fila de auditoría del expediente (marcas AML y futuros cambios de campo). */
export interface HistorialCambio {
  id: string
  campo: string
  valorAnterior: string | null
  valorNuevo: string | null
  fecha: string
  usuarioId: string
  motivo: string | null
}

export interface ClienteListItem {
  id: string
  tipoPersona: TipoPersona
  numeroDocumento: string
  nombreCompleto: string
  telefono: string
  provincia: string
  estado: EstadoCliente
  fechaRegistro: string
}

export interface PagedResult<T> {
  items: T[]
  page: number
  pageSize: number
  totalCount: number
  totalPages: number
}
