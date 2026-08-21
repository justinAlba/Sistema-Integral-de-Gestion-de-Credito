import { apiClient } from './apiClient'

/**
 * Modelo de scoring — grupos de indicadores, variables, tramos y bandas de riesgo del motor de
 * capacidad de pago (Fase 14). "Editar" crea una versión nueva y archiva la vigente, igual que
 * `politicaCreditoService`: ninguna evaluación ya congelada cambia con esto. El backend rechaza
 * agregar/quitar grupos o variables (`Codigo`, `OrigenDato`, `TipoResolucion`, `TipoDato`,
 * `ReglaAplicabilidad` están cableados a mano en `MotorScoring`/`EvaluarSolicitudHandler`) — sólo
 * se pueden tunear pesos, descripciones, candado de sobrescritura, tramos y bandas.
 */

export interface TramoScoring {
  id: string
  etiqueta: string
  puntaje: number
  limiteInferior: number | null
  limiteSuperior: number | null
  valorCategorico: string | null
  orden: number
}

export interface VariableScoring {
  id: string
  codigo: string
  nombre: string
  descripcion: string | null
  puntajeMaximo: number
  tipoResolucion: string
  tipoDato: string
  unidadNatural: string | null
  reglaAplicabilidad: string
  permiteSobrescritura: boolean
  activa: boolean
  orden: number
  tramos: TramoScoring[]
}

export interface GrupoIndicador {
  id: string
  letra: string
  puntajeMaximo: number
  descripcion: string | null
  orden: number
  variables: VariableScoring[]
}

export interface BandaRiesgo {
  id: string
  nombre: string
  porcentajeDesde: number
  porcentajeHasta: number
  decision: string
  color: string | null
}

export interface ModeloScoring {
  id: string
  numeroVersion: number
  nombre: string
  estado: string
  esVigente: boolean
  puntajeMaximoTotal: number
  notas: string | null
  fechaCreacion: string
  fechaPublicacion: string | null
  grupos: GrupoIndicador[]
  bandas: BandaRiesgo[]
}

export interface ModeloScoringResumen {
  id: string
  numeroVersion: number
  nombre: string
  estado: string
  esVigente: boolean
  notas: string | null
  fechaCreacion: string
  fechaPublicacion: string | null
}

export interface TramoScoringEdit {
  tipo: number
  limiteInferior: number | null
  limiteSuperior: number | null
  valorCategorico: string | null
  etiqueta: string
  puntaje: number
  orden: number
}

export interface VariableScoringEdit {
  codigo: string
  puntajeMaximo: number
  descripcion: string | null
  unidadNatural: string | null
  permiteSobrescritura: boolean
  activa: boolean
  tramos: TramoScoringEdit[]
}

export interface GrupoIndicadorEdit {
  letra: string
  puntajeMaximo: number
  descripcion: string | null
}

export interface BandaRiesgoEdit {
  nombre: string
  porcentajeDesde: number
  porcentajeHasta: number
  decision: number
  color: string | null
}

export interface NuevaVersionModeloScoring {
  notas: string
  grupos: GrupoIndicadorEdit[]
  variables: VariableScoringEdit[]
  bandas: BandaRiesgoEdit[]
}

export const modeloScoringApiService = {
  async obtenerVigente(): Promise<ModeloScoring> {
    const { data } = await apiClient.get<ModeloScoring>('/v1/modelo-scoring/vigente')
    return data
  },

  async obtenerHistorial(): Promise<ModeloScoringResumen[]> {
    const { data } = await apiClient.get<ModeloScoringResumen[]>('/v1/modelo-scoring')
    return data
  },

  async obtenerVersion(id: string): Promise<ModeloScoring> {
    const { data } = await apiClient.get<ModeloScoring>(`/v1/modelo-scoring/${id}`)
    return data
  },

  async crearVersion(datos: NuevaVersionModeloScoring): Promise<ModeloScoring> {
    const { data } = await apiClient.post<ModeloScoring>('/v1/modelo-scoring', datos)
    return data
  },
}
