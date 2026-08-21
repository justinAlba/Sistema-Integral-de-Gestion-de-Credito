import { apiClient } from './apiClient'

/**
 * Servicio de Préstamos — conectado a `PrestamosController` (API real, Fase 9/11).
 * A diferencia del modelo mock retirado, el pago no elige cuotas a mano: el backend
 * aplica el monto FIFO (la cuota más antigua sin saldar primero, mora antes que capital
 * nuevo) — ver `RegistrarPagoHandler`. No hay notas de débito/crédito ni reversión de
 * pagos todavía del lado del servidor, así que el frontend tampoco los ofrece.
 */

export const EstadoPrestamo = {
  Vigente: 'Vigente',
  Atrasado: 'Atrasado',
  Cancelado: 'Cancelado',
  Castigado: 'Castigado',
} as const
export type EstadoPrestamo = (typeof EstadoPrestamo)[keyof typeof EstadoPrestamo]

export const estadoPrestamoLabels: Record<string, string> = {
  Vigente: 'Vigente',
  Atrasado: 'Atrasado',
  Cancelado: 'Cancelado',
  Castigado: 'Castigado',
}

export const estadoPrestamoBadgeVariant: Record<string, 'success' | 'warning' | 'danger' | 'neutral'> = {
  Vigente: 'success',
  Atrasado: 'warning',
  Cancelado: 'neutral',
  Castigado: 'danger',
}

export const EstadoCuota = {
  Pendiente: 'Pendiente',
  Parcial: 'Parcial',
  Pagada: 'Pagada',
  Atrasada: 'Atrasada',
} as const

export const estadoCuotaLabels: Record<string, string> = {
  Pendiente: 'Pendiente',
  Parcial: 'Parcial',
  Pagada: 'Pagada',
  Atrasada: 'Atrasada',
}

export const estadoCuotaBadgeVariant: Record<string, 'success' | 'warning' | 'danger' | 'neutral'> = {
  Pendiente: 'neutral',
  Parcial: 'warning',
  Pagada: 'success',
  Atrasada: 'danger',
}

/** Espejo de `SIGEC.Domain.Enums.MetodoPago` — se serializa como número. */
export const MetodoPago = {
  Efectivo: 1,
  Transferencia: 2,
  Cheque: 3,
  TarjetaDebito: 4,
  TarjetaCredito: 5,
} as const
export type MetodoPago = (typeof MetodoPago)[keyof typeof MetodoPago]

export const metodoPagoLabels: Record<number, string> = {
  1: 'Efectivo',
  2: 'Transferencia',
  3: 'Cheque',
  4: 'Tarjeta de débito',
  5: 'Tarjeta de crédito',
}

export interface PrestamoResumen {
  id: string
  numeroPrestamo: string
  clienteId: string
  clienteNombre: string
  montoDesembolsado: number
  saldoCapital: number
  fechaDesembolso: string
  diasMoraActual: number
  estado: string
}

export interface Cuota {
  id: string
  numero: number
  fechaVencimiento: string
  capital: number
  interes: number
  seguro: number
  cargoTotal: number
  mora: number
  cuotaTotal: number
  montoPagado: number
  saldoPendiente: number
  fechaPago: string | null
  estado: string
}

export interface Pago {
  id: string
  prestamoId: string
  fecha: string
  monto: number
  metodoPago: string
  referencia: string | null
  montoSinAplicar: number
}

export interface PrestamoDetalle {
  id: string
  numeroPrestamo: string
  montoDesembolsado: number
  saldoCapital: number
  diasMoraActual: number
  estado: string
  cuotas: Cuota[]
  pagos: Pago[]
}

export interface DatosPago {
  monto: number
  metodoPago: number
  referencia: string | null
}

/** Espejo de `SIGEC.Domain.Enums.OrigenDescuento`. */
export const OrigenDescuento = {
  Nomina: 1,
  CuentaBancaria: 2,
} as const
export type OrigenDescuento = (typeof OrigenDescuento)[keyof typeof OrigenDescuento]

export const origenDescuentoLabels: Record<number, string> = {
  1: 'Nómina',
  2: 'Cuenta bancaria',
}

export interface DescuentoAutomatico {
  id: string
  prestamoId: string
  origen: OrigenDescuento
  nombreEmpleadorOBanco: string | null
  numeroCuentaOReferencia: string | null
  monto: number
  activo: boolean
  fechaInicio: string
  fechaFin: string | null
}

export interface CrearDescuentoAutomaticoInput {
  origen: OrigenDescuento
  nombreEmpleadorOBanco?: string
  numeroCuentaOReferencia?: string
  monto: number
  fechaInicio: string
  fechaFin?: string
}

export interface FiltroPrestamos {
  page?: number
  pageSize?: number
  busqueda?: string
  estado?: string
  diasMoraMin?: number
  diasMoraMax?: number
  soloCarteraViva?: boolean
}

export interface PrestamosPaginados {
  items: PrestamoResumen[]
  page: number
  pageSize: number
  totalCount: number
  totalPages: number
}

export interface ResumenMoraTramo {
  tramoId: string
  cantidad: number
  saldoTotal: number
}

export const prestamosService = {
  async listar(filtro: FiltroPrestamos = {}): Promise<PrestamosPaginados> {
    const { data } = await apiClient.get<PrestamosPaginados>('/v1/prestamos', {
      params: {
        page: filtro.page ?? 1,
        pageSize: filtro.pageSize ?? 10,
        busqueda: filtro.busqueda || undefined,
        estado: filtro.estado || undefined,
        diasMoraMin: filtro.diasMoraMin,
        diasMoraMax: filtro.diasMoraMax,
        soloCarteraViva: filtro.soloCarteraViva || undefined,
      },
    })
    return data
  },

  async resumenMora(): Promise<ResumenMoraTramo[]> {
    const { data } = await apiClient.get<{ tramoId: string; cantidad: number; saldoTotal: number }[]>(
      '/v1/prestamos/resumen-mora',
    )
    return data
  },

  async obtenerPorId(id: string): Promise<PrestamoDetalle> {
    const { data } = await apiClient.get<PrestamoDetalle>(`/v1/prestamos/${id}`)
    return data
  },

  async registrarPago(prestamoId: string, datos: DatosPago): Promise<Pago> {
    const { data } = await apiClient.post<Pago>(`/v1/prestamos/${prestamoId}/pagos`, datos)
    return data
  },

  async listarDescuentosAutomaticos(prestamoId: string): Promise<DescuentoAutomatico[]> {
    const { data } = await apiClient.get<DescuentoAutomatico[]>(`/v1/prestamos/${prestamoId}/descuentos-automaticos`)
    return data
  },

  async crearDescuentoAutomatico(
    prestamoId: string,
    datos: CrearDescuentoAutomaticoInput,
  ): Promise<DescuentoAutomatico> {
    const { data } = await apiClient.post<DescuentoAutomatico>(
      `/v1/prestamos/${prestamoId}/descuentos-automaticos`,
      datos,
    )
    return data
  },

  async desactivarDescuentoAutomatico(prestamoId: string, descuentoId: string): Promise<DescuentoAutomatico> {
    const { data } = await apiClient.put<DescuentoAutomatico>(
      `/v1/prestamos/${prestamoId}/descuentos-automaticos/${descuentoId}/desactivar`,
    )
    return data
  },
}
