import { apiClient } from './apiClient'
import type {
  CondicionCredito,
  EstadoSolicitud,
  Garantia,
  GarantiaInmueble,
  GarantiaVehiculo,
  RelacionadoSolicitud,
  Solicitud,
  SolicitudListItem,
} from '../types/solicitud'
import type {
  CondicionCreditoApi,
  GarantiaApi,
  GarantiaInmuebleApi,
  GarantiaVehiculoApi,
  RelacionadoSolicitudApi,
  SolicitudApi,
  SolicitudListItemApi,
} from './solicitudesApiTypes'
import type { PagedResultApi } from './clientesApiTypes'

export interface FiltroSolicitudes {
  page?: number
  pageSize?: number
  estado?: EstadoSolicitud
  clienteId?: string
  /** Matea número de solicitud, nombre/apellido y cédula/RNC del cliente titular. */
  busqueda?: string
}

export interface CondicionCreditoInput {
  monto: number
  plazoMeses: number
  tasaAnual: number
  tasaMoratoria: number
  montoInicial: number
  incluyeSeguro: boolean
  comisionPorcentaje: number
  diasGracia: number
}

export interface RelacionadoInput {
  clienteId: string
  tipoRelacionadoId: number
  esTitular: boolean
  computaIngreso: boolean
}

export interface GarantiaVehiculoInput {
  tipo?: string | null
  marca?: string | null
  modelo?: string | null
  color?: string | null
  anio?: number | null
  chasis?: string | null
  numeroMotor?: string | null
  numeroSerie?: string | null
  emisionMatricula?: string | null
  placa?: string | null
  puertas?: number | null
  pasajeros?: number | null
  cilindros?: number | null
  duenoMatricula?: string | null
  cedulaDuenoMatricula?: string | null
  esPropio?: boolean
  nombreVendedor?: string | null
  direccionVendedor?: string | null
  cedulaVendedor?: string | null
  rncPersonaFisicaVendedor?: boolean
  financiadoPor?: string | null
  telefonoVendedor?: string | null
  compradoACredito?: boolean
  matriculaConOposicion?: boolean
  valorOrganismoRecaudador?: number | null
  valorVenta?: number | null
}

export interface GarantiaInmuebleInput {
  numeroSolar?: string | null
  numeroManzana?: string | null
  porcion?: string | null
  numeroLibro?: string | null
  numeroFolio?: string | null
  provinciaId?: number | null
  municipioId?: number | null
  propiedadesVivienda?: string | null
  estadoVivienda?: string | null
  extension?: number | null
  parcela?: string | null
  distritoCatastral?: string | null
  limites?: string | null
  valorTerreno?: number | null
  areaTerreno?: number | null
  valorConstruccion?: number | null
  areaConstruccion?: number | null
}

export interface GarantiaInput {
  tipoGarantiaId: number
  grupoGarantiaId: number
  descripcion: string
  valorTasado: number
  fechaTasacion?: string | null
  fechaVencimientoTasacion?: string | null
  ubicacionOMatricula?: string | null

  idAlterno?: string | null
  direccionPropiedad?: string | null
  numeroRegistro?: string | null
  esNueva?: boolean
  fechaRecibida?: string | null
  anioConstruccion?: number | null
  propietario?: string | null
  garanteId?: string | null
  carpetaImagenes?: string | null
  notas?: string | null

  asegurada?: boolean
  aseguradora?: string | null
  numeroPoliza?: string | null
  fechaPoliza?: string | null
  vencePoliza?: string | null

  datosVehiculo?: GarantiaVehiculoInput | null
  datosInmueble?: GarantiaInmuebleInput | null
}

export interface CrearSolicitudInput {
  clienteId: string
  tipoProductoId: number
  destinoCreditoId: number
  clasificacionPrestamoId?: number | null
  notasAdicionales?: string
  condiciones?: CondicionCreditoInput
  relacionados: RelacionadoInput[]
  garantias?: GarantiaInput[]
}

function aCondicion(c: CondicionCreditoApi): CondicionCredito {
  return {
    id: c.id,
    tipo: c.tipo as CondicionCredito['tipo'],
    monto: c.monto,
    plazoMeses: c.plazoMeses,
    tasaAnual: c.tasaAnual,
    tasaMoratoria: c.tasaMoratoria,
    metodoAmortizacion: c.metodoAmortizacion as CondicionCredito['metodoAmortizacion'],
    periodicidad: c.periodicidad as CondicionCredito['periodicidad'],
    montoInicial: c.montoInicial,
    incluyeSeguro: c.incluyeSeguro,
    comisionPorcentaje: c.comisionPorcentaje,
    diasGracia: c.diasGracia,
    diaPago: c.diaPago,
    cuotaCalculada: c.cuotaCalculada,
    fechaInicioPrevista: c.fechaInicioPrevista,
  }
}

function aRelacionado(r: RelacionadoSolicitudApi): RelacionadoSolicitud {
  return {
    id: r.id,
    clienteId: r.clienteId,
    clienteNombreCompleto: r.clienteNombreCompleto,
    tipoRelacionadoId: r.tipoRelacionadoId,
    esTitular: r.esTitular,
    computaIngreso: r.computaIngreso,
    ingresoReconocido: r.ingresoReconocido,
    justificacionIngreso: r.justificacionIngreso,
    orden: r.orden,
  }
}

function aGarantiaVehiculo(v: GarantiaVehiculoApi): GarantiaVehiculo {
  return { ...v }
}

function aGarantiaInmueble(i: GarantiaInmuebleApi): GarantiaInmueble {
  return { ...i }
}

function aGarantia(g: GarantiaApi): Garantia {
  return {
    id: g.id,
    tipoGarantiaId: g.tipoGarantiaId,
    grupoGarantiaId: g.grupoGarantiaId,
    descripcion: g.descripcion,
    valorTasado: g.valorTasado,
    fechaTasacion: g.fechaTasacion,
    fechaVencimientoTasacion: g.fechaVencimientoTasacion,
    ubicacionOMatricula: g.ubicacionOMatricula,
    estado: g.estado as Garantia['estado'],
    idAlterno: g.idAlterno,
    direccionPropiedad: g.direccionPropiedad,
    numeroRegistro: g.numeroRegistro,
    esNueva: g.esNueva,
    fechaRecibida: g.fechaRecibida,
    anioConstruccion: g.anioConstruccion,
    propietario: g.propietario,
    garanteId: g.garanteId,
    garanteNombre: g.garanteNombre,
    carpetaImagenes: g.carpetaImagenes,
    notas: g.notas,
    asegurada: g.asegurada,
    aseguradora: g.aseguradora,
    numeroPoliza: g.numeroPoliza,
    fechaPoliza: g.fechaPoliza,
    vencePoliza: g.vencePoliza,
    datosVehiculo: g.datosVehiculo ? aGarantiaVehiculo(g.datosVehiculo) : null,
    datosInmueble: g.datosInmueble ? aGarantiaInmueble(g.datosInmueble) : null,
  }
}

function aSolicitud(s: SolicitudApi): Solicitud {
  return {
    id: s.id,
    numeroSolicitud: s.numeroSolicitud,
    clienteId: s.clienteId,
    clienteNombreCompleto: s.clienteNombreCompleto,
    tipoProductoId: s.tipoProductoId,
    destinoCreditoId: s.destinoCreditoId,
    clasificacionPrestamoId: s.clasificacionPrestamoId,
    estado: s.estado as EstadoSolicitud,
    fechaSolicitud: s.fechaSolicitud,
    analistaAsignadoId: s.analistaAsignadoId,
    notasAdicionales: s.notasAdicionales,
    razonRechazoId: s.razonRechazoId,
    motivoRechazo: s.motivoRechazo,
    fechaDecision: s.fechaDecision,
    fechaModificacion: s.fechaModificacion,
    condicionesCredito: s.condicionesCredito.map(aCondicion),
    relacionados: s.relacionados.map(aRelacionado),
    garantias: s.garantias.map(aGarantia),
  }
}

function aListItem(s: SolicitudListItemApi): SolicitudListItem {
  return {
    id: s.id,
    numeroSolicitud: s.numeroSolicitud,
    clienteId: s.clienteId,
    clienteNombreCompleto: s.clienteNombreCompleto,
    tipoProductoId: s.tipoProductoId,
    estado: s.estado as EstadoSolicitud,
    fechaSolicitud: s.fechaSolicitud,
    montoSolicitado: s.montoSolicitado,
  }
}

function aRequestBody(datos: CrearSolicitudInput) {
  return {
    clienteId: datos.clienteId,
    tipoProductoId: datos.tipoProductoId,
    destinoCreditoId: datos.destinoCreditoId,
    clasificacionPrestamoId: datos.clasificacionPrestamoId ?? null,
    notasAdicionales: datos.notasAdicionales || null,
    condiciones: datos.condiciones
      ? {
          monto: datos.condiciones.monto,
          plazoMeses: datos.condiciones.plazoMeses,
          tasaAnual: datos.condiciones.tasaAnual,
          tasaMoratoria: datos.condiciones.tasaMoratoria,
          montoInicial: datos.condiciones.montoInicial,
          incluyeSeguro: datos.condiciones.incluyeSeguro,
          comisionPorcentaje: datos.condiciones.comisionPorcentaje,
          diasGracia: datos.condiciones.diasGracia,
        }
      : null,
    relacionados: datos.relacionados.map((r, i) => ({
      clienteId: r.clienteId,
      tipoRelacionadoId: r.tipoRelacionadoId,
      esTitular: r.esTitular,
      computaIngreso: r.computaIngreso,
      orden: i,
    })),
    garantias: (datos.garantias ?? []).map((g) => ({
      tipoGarantiaId: g.tipoGarantiaId,
      grupoGarantiaId: g.grupoGarantiaId,
      descripcion: g.descripcion,
      valorTasado: g.valorTasado,
      fechaTasacion: g.fechaTasacion ?? null,
      fechaVencimientoTasacion: g.fechaVencimientoTasacion ?? null,
      ubicacionOMatricula: g.ubicacionOMatricula || null,
      idAlterno: g.idAlterno || null,
      direccionPropiedad: g.direccionPropiedad || null,
      numeroRegistro: g.numeroRegistro || null,
      esNueva: g.esNueva ?? false,
      fechaRecibida: g.fechaRecibida ?? null,
      anioConstruccion: g.anioConstruccion ?? null,
      propietario: g.propietario || null,
      garanteId: g.garanteId || null,
      carpetaImagenes: g.carpetaImagenes || null,
      notas: g.notas || null,
      asegurada: g.asegurada ?? false,
      aseguradora: g.aseguradora || null,
      numeroPoliza: g.numeroPoliza || null,
      fechaPoliza: g.fechaPoliza ?? null,
      vencePoliza: g.vencePoliza ?? null,
      datosVehiculo: g.datosVehiculo ?? null,
      datosInmueble: g.datosInmueble ?? null,
    })),
  }
}

/** Servicio de Solicitudes — conectado a `SIGEC.API` real (Fase 12). */
export const solicitudesService = {
  async listar(filtro: FiltroSolicitudes = {}): Promise<{
    items: SolicitudListItem[]
    page: number
    pageSize: number
    totalCount: number
    totalPages: number
  }> {
    const { data } = await apiClient.get<PagedResultApi<SolicitudListItemApi>>('/v1/solicitudes', {
      params: {
        page: filtro.page ?? 1,
        pageSize: filtro.pageSize ?? 10,
        estado: filtro.estado,
        clienteId: filtro.clienteId,
        busqueda: filtro.busqueda || undefined,
      },
    })
    return {
      items: data.items.map(aListItem),
      page: data.page,
      pageSize: data.pageSize,
      totalCount: data.totalCount,
      totalPages: data.totalPages,
    }
  },

  async obtenerPorId(id: string): Promise<Solicitud> {
    const { data } = await apiClient.get<SolicitudApi>(`/v1/solicitudes/${id}`)
    return aSolicitud(data)
  },

  async crear(datos: CrearSolicitudInput): Promise<Solicitud> {
    const { data } = await apiClient.post<SolicitudApi>('/v1/solicitudes', aRequestBody(datos))
    return aSolicitud(data)
  },

  async actualizar(id: string, datos: Omit<CrearSolicitudInput, 'clienteId'>): Promise<Solicitud> {
    const { data } = await apiClient.put<SolicitudApi>(`/v1/solicitudes/${id}`, aRequestBody({ ...datos, clienteId: '' }))
    return aSolicitud(data)
  },

  async iniciarProceso(id: string): Promise<void> {
    await apiClient.post(`/v1/solicitudes/${id}/iniciar-proceso`)
  },

  async aceptar(id: string): Promise<Solicitud> {
    const { data } = await apiClient.post<SolicitudApi>(`/v1/solicitudes/${id}/aceptar`)
    return aSolicitud(data)
  },

  async rechazar(id: string, razonRechazoId: number, motivoRechazo: string): Promise<Solicitud> {
    const { data } = await apiClient.post<SolicitudApi>(`/v1/solicitudes/${id}/rechazar`, { razonRechazoId, motivoRechazo })
    return aSolicitud(data)
  },

  /**
   * Ajusta quiénes computan ingreso con la solicitud ya en evaluación (EnProceso/Analisis),
   * sin reabrir el resto de la solicitud. Marca la solicitud como modificada — la capacidad de
   * pago y la evaluación ya calculadas quedan desactualizadas frente a esa fecha.
   */
  async actualizarComputaIngreso(id: string, relacionados: { relacionadoId: string; computaIngreso: boolean }[]): Promise<Solicitud> {
    const { data } = await apiClient.patch<SolicitudApi>(`/v1/solicitudes/${id}/relacionados/computa-ingreso`, { relacionados })
    return aSolicitud(data)
  },
}
