import { apiClient } from './apiClient'

// Forma exacta de SIGEC.API.Contracts.Productos.ProductoDto / ProductoCargoSeguroDto.
export interface ProductoCargoSeguroApi {
  id: number
  configuracionCargoSeguroId: number
  tipoCargoSeguroNombre: string
  esSeguro: boolean
  empresaProveedoraNombre: string
  porcentaje: number
  obligatorio: boolean
  activo: boolean
}

export interface ProductoApi {
  id: number
  codigo: string
  nombre: string
  activo: boolean
  montoMinimo: number
  montoMaximo: number
  plazoMinimoMeses: number
  plazoMaximoMeses: number
  tasaAnualDefecto: number
  tasaMoratoriaDefecto: number
  exigeGarantia: boolean
  admiteInicial: boolean
  puntajeScoring: number
  cargosSeguros: ProductoCargoSeguroApi[]
}

export interface ProductoPayload {
  codigo: string
  nombre: string
  montoMinimo: number
  montoMaximo: number
  plazoMinimoMeses: number
  plazoMaximoMeses: number
  tasaAnualDefecto: number
  tasaMoratoriaDefecto: number
  exigeGarantia: boolean
  admiteInicial: boolean
  puntajeScoring: number
}

/**
 * Mantenimiento de Producto de crédito (`/api/v1/productos`) — a diferencia de
 * `catalogosService.tiposProducto()` (solo lectura, catálogo de Fase 2), este administra el
 * catálogo completo: alta, edición, activar/inactivar y su predefinición de cargos/seguros.
 * Ver docs/PLAN-Productos-Cargos-Roles.md.
 */
export const productosService = {
  async listar(): Promise<ProductoApi[]> {
    const { data } = await apiClient.get<ProductoApi[]>('/v1/productos')
    return data
  },

  async obtener(id: number): Promise<ProductoApi> {
    const { data } = await apiClient.get<ProductoApi>(`/v1/productos/${id}`)
    return data
  },

  async crear(payload: ProductoPayload): Promise<ProductoApi> {
    const { data } = await apiClient.post<ProductoApi>('/v1/productos', payload)
    return data
  },

  async actualizar(id: number, payload: ProductoPayload): Promise<ProductoApi> {
    const { data } = await apiClient.put<ProductoApi>(`/v1/productos/${id}`, payload)
    return data
  },

  async cambiarEstado(id: number, activo: boolean): Promise<ProductoApi> {
    const { data } = await apiClient.patch<ProductoApi>(`/v1/productos/${id}/estado`, { activo })
    return data
  },

  async actualizarCargosSeguros(
    id: number,
    items: { configuracionCargoSeguroId: number; obligatorio: boolean }[],
  ): Promise<ProductoApi> {
    const { data } = await apiClient.put<ProductoApi>(`/v1/productos/${id}/cargos-seguros`, { items })
    return data
  },
}
