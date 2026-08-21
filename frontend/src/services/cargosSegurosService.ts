import { apiClient } from './apiClient'

// Formas exactas de SIGEC.API.Contracts.CargosSeguros.*Dto.
export interface EmpresaProveedoraApi {
  id: number
  nombre: string
  rnc: string | null
  tipoEmpresa: 'Aseguradora' | 'Notaria' | 'Otro'
  activo: boolean
}

export interface TipoCargoSeguroApi {
  id: number
  codigo: string
  nombre: string
  esSeguro: boolean
  activo: boolean
}

export interface ConfiguracionCargoSeguroApi {
  id: number
  tipoCargoSeguroId: number
  tipoCargoSeguroNombre: string
  esSeguro: boolean
  empresaProveedoraId: number
  empresaProveedoraNombre: string
  porcentaje: number
  activo: boolean
}

export interface CalculoCargoSeguroApi {
  configuracionCargoSeguroId: number
  capital: number
  plazoMeses: number
  porcentaje: number
  montoTotal: number
  montoMensual: number
}

/** Opciones del <select> de alta de empresa — valores 1:1 con `SIGEC.Domain.Enums.TipoEmpresaProveedora`. */
export const OPCIONES_TIPO_EMPRESA: { value: number; label: EmpresaProveedoraApi['tipoEmpresa'] }[] = [
  { value: 1, label: 'Aseguradora' },
  { value: 2, label: 'Notaria' },
  { value: 3, label: 'Otro' },
]

/**
 * Mantenimiento de cargos y seguros (`/api/v1/empresas-proveedoras`, `/tipos-cargo-seguro`,
 * `/configuraciones-cargo-seguro`) — ver docs/PLAN-Productos-Cargos-Roles.md §2. La configuración
 * es el mantenimiento en sí: el porcentaje por par (tipo, empresa), calculado contra el capital
 * del préstamo y prorrateado en las cuotas al desembolsar.
 */
export const cargosSegurosService = {
  async listarEmpresas(): Promise<EmpresaProveedoraApi[]> {
    const { data } = await apiClient.get<EmpresaProveedoraApi[]>('/v1/empresas-proveedoras')
    return data
  },
  async crearEmpresa(payload: { nombre: string; rnc?: string; tipoEmpresa: number }): Promise<EmpresaProveedoraApi> {
    const { data } = await apiClient.post<EmpresaProveedoraApi>('/v1/empresas-proveedoras', payload)
    return data
  },
  async cambiarEstadoEmpresa(id: number, activo: boolean): Promise<EmpresaProveedoraApi> {
    const { data } = await apiClient.patch<EmpresaProveedoraApi>(`/v1/empresas-proveedoras/${id}/estado`, { activo })
    return data
  },

  async listarTipos(): Promise<TipoCargoSeguroApi[]> {
    const { data } = await apiClient.get<TipoCargoSeguroApi[]>('/v1/tipos-cargo-seguro')
    return data
  },
  async crearTipo(payload: { codigo: string; nombre: string; esSeguro: boolean }): Promise<TipoCargoSeguroApi> {
    const { data } = await apiClient.post<TipoCargoSeguroApi>('/v1/tipos-cargo-seguro', payload)
    return data
  },
  async cambiarEstadoTipo(id: number, activo: boolean): Promise<TipoCargoSeguroApi> {
    const { data } = await apiClient.patch<TipoCargoSeguroApi>(`/v1/tipos-cargo-seguro/${id}/estado`, { activo })
    return data
  },

  async listarConfiguraciones(): Promise<ConfiguracionCargoSeguroApi[]> {
    const { data } = await apiClient.get<ConfiguracionCargoSeguroApi[]>('/v1/configuraciones-cargo-seguro')
    return data
  },
  async crearConfiguracion(payload: {
    tipoCargoSeguroId: number
    empresaProveedoraId: number
    porcentaje: number
  }): Promise<ConfiguracionCargoSeguroApi> {
    const { data } = await apiClient.post<ConfiguracionCargoSeguroApi>('/v1/configuraciones-cargo-seguro', payload)
    return data
  },
  async cambiarEstadoConfiguracion(id: number, activo: boolean): Promise<ConfiguracionCargoSeguroApi> {
    const { data } = await apiClient.patch<ConfiguracionCargoSeguroApi>(
      `/v1/configuraciones-cargo-seguro/${id}/estado`,
      { activo },
    )
    return data
  },
  async calcular(payload: {
    configuracionCargoSeguroId: number
    capital: number
    plazoMeses: number
  }): Promise<CalculoCargoSeguroApi> {
    const { data } = await apiClient.post<CalculoCargoSeguroApi>('/v1/configuraciones-cargo-seguro/calcular', payload)
    return data
  },
}
