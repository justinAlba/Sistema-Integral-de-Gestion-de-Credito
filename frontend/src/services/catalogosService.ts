import { apiClient } from './apiClient'
import type { MunicipioApi, ProvinciaApi } from './catalogoGeograficoService'

export interface TipoProductoApi {
  id: number
  codigo: string
  nombre: string
  activo: boolean
  montoMinimo: number
  montoMaximo: number
  plazoMinimoMeses: number
  plazoMaximoMeses: number
  tasaAnualDefecto: number
  exigeGarantia: boolean
  admiteInicial: boolean
}

export interface DestinoCreditoApi {
  id: number
  codigo: string
  nombre: string
  activo: boolean
  permiteReintegro: boolean
  requiereGarantia: boolean
  requiereSeguro: boolean
}

export interface TipoRelacionadoApi {
  id: number
  codigo: string
  nombre: string
  activo: boolean
  computaIngresoPorDefecto: boolean
  esUnicoPorSolicitud: boolean
}

export interface GrupoGarantiaApi {
  id: number
  codigo: string
  nombre: string
  activo: boolean
  coberturaMinima: number
}

export interface TipoGarantiaApi {
  id: number
  codigo: string
  nombre: string
  activo: boolean
  requiereTasacion: boolean
}

/** Catálogo Alto/Medio/Bajo — hallazgo Advansys/GE_RIES_CLAS, ver
 * docs/ANALISIS-FinancRVB-vs-SIGEC.md §2.2 (Fase 15/16, `CategoriasRiesgoCliente`). */
export interface CategoriaRiesgoClienteApi {
  id: number
  codigo: string
  nombre: string
  activo: boolean
}

/** Propia/alquilada/familiar — hallazgo Advansys/PR_SOLI `TVIVSOLI`, ver
 * docs/ANALISIS-FinancRVB-vs-SIGEC.md §3.1 (Fase 15/16, `TiposVivienda`). */
export interface TipoViviendaApi {
  id: number
  codigo: string
  nombre: string
  activo: boolean
}

/** Bandas regulatorias de mora (A/B/C/D/E) — ver ClasificacionPrestamo en el dominio. */
export interface ClasificacionPrestamoApi {
  id: number
  codigo: string
  nombre: string
  activo: boolean
  diasMoraDesde: number
  diasMoraHasta: number | null
  porcentajeProvision: number
  porcentajeCubierto: number | null
}

/** Catálogos de negocio (`/api/v1/catalogos/*`), cacheados en memoria por sesión del navegador. */
class CatalogosCache {
  private cache = new Map<string, Promise<unknown>>()

  private obtener<T>(clave: string, ruta: string): Promise<T> {
    if (!this.cache.has(clave)) {
      this.cache.set(
        clave,
        apiClient.get<T>(ruta).then((r) => r.data),
      )
    }
    return this.cache.get(clave) as Promise<T>
  }

  tiposProducto = () => this.obtener<TipoProductoApi[]>('tipos-producto', '/v1/catalogos/tipos-producto')
  destinosCredito = () => this.obtener<DestinoCreditoApi[]>('destinos-credito', '/v1/catalogos/destinos-credito')
  tiposRelacionado = () => this.obtener<TipoRelacionadoApi[]>('tipos-relacionado', '/v1/catalogos/tipos-relacionado')
  gruposGarantia = () => this.obtener<GrupoGarantiaApi[]>('grupos-garantia', '/v1/catalogos/grupos-garantia')
  tiposGarantia = () => this.obtener<TipoGarantiaApi[]>('tipos-garantia', '/v1/catalogos/tipos-garantia')
  categoriasRiesgoCliente = () =>
    this.obtener<CategoriaRiesgoClienteApi[]>('categorias-riesgo-cliente', '/v1/catalogos/categorias-riesgo-cliente')
  tiposVivienda = () => this.obtener<TipoViviendaApi[]>('tipos-vivienda', '/v1/catalogos/tipos-vivienda')
  clasificacionesPrestamo = () =>
    this.obtener<ClasificacionPrestamoApi[]>('clasificaciones-prestamo', '/v1/catalogos/clasificaciones-prestamo')
  /** Para el detalle "Sobre el Solar" de una garantía (Provincia/Municipio reales, no texto libre). */
  provincias = () => this.obtener<ProvinciaApi[]>('provincias', '/v1/catalogos/provincias')
  municipios = () => this.obtener<MunicipioApi[]>('municipios', '/v1/catalogos/municipios')
}

export const catalogosService = new CatalogosCache()
