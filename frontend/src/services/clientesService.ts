import { apiClient } from './apiClient'
import { resolverNombresPorSectorId, resolverSectorId } from './catalogoGeograficoService'
import type { ClienteFormValues } from '../schemas/clienteSchema'
import type {
  ActividadEconomica,
  Cliente,
  ClienteListItem,
  EstadoCliente,
  PagedResult,
} from '../types/cliente'
import { SituacionLaboral, TipoPersona } from '../types/cliente'
import type {
  ActividadEconomicaApi,
  ClienteApi,
  ClienteListItemApi,
  HistorialCambioApi,
  PagedResultApi,
} from './clientesApiTypes'
import type { HistorialCambio } from '../types/cliente'

export interface ObtenerClientesParams {
  page?: number
  pageSize?: number
  busqueda?: string
  estado?: EstadoCliente
}

/**
 * Servicio de Clientes — conectado a `SIGEC.API` real (Fase 12). El backend ya coincidía en
 * casi todo (`ClientesController` se construyó para este propósito); dos mapeos necesitaban
 * traducción explícita, no sólo nombres de campo:
 *
 * 1. `provincia`/`municipio`/`sector` son texto libre en el formulario, pero el backend exige
 *    `SectorId` (FK real, cascada Provincia→Municipio→Sector). Se resuelve contra el catálogo
 *    real vía `catalogoGeograficoService` — ver ahí el criterio de coincidencia y fallback.
 * 2. `situacionLaboral` del formulario (5 valores por TIPO de empleo) ya coincide 1:1 con el
 *    enum `SIGEC.Domain.Enums.SituacionLaboral` del backend — se envía tal cual como
 *    `tipoSituacionLaboral`; el servidor deriva el catálogo de 3 bandas que usa el motor de
 *    scoring (ver `ClasificadorSituacionLaboral` en el backend, Fase 12).
 */

function aActividadEconomicaApi(ae: ClienteFormValues['actividadEconomica']): ActividadEconomicaApi {
  const esEmpleado = ae.situacionLaboral === SituacionLaboral.Empleado
  const esIndependiente = ae.situacionLaboral === SituacionLaboral.Independiente

  const meses = esEmpleado ? ae.tiempoLaborandoMeses : esIndependiente ? ae.tiempoNegocioMeses : undefined
  const fechaIngreso =
    meses != null
      ? (() => {
          const fecha = new Date()
          fecha.setMonth(fecha.getMonth() - meses)
          return fecha.toISOString().slice(0, 10)
        })()
      : null

  return {
    tipoSituacionLaboral: ae.situacionLaboral,
    situacionLaboralId: 0, // lo calcula el servidor a partir de tipoSituacionLaboral
    ocupacion: esEmpleado ? (ae.cargoOcupacion ?? null) : esIndependiente ? (ae.tipoNegocio ?? null) : null,
    nombreEmpleador: esEmpleado
      ? (ae.nombreEmpresaEmpleador ?? null)
      : esIndependiente
        ? (ae.nombreNegocioPropio ?? null)
        : null,
    fechaIngresoEmpleo: fechaIngreso,
    ingresoMensual: ae.ingresoMensual,
    otrosIngresos: ae.otrosIngresosMensuales,
    remesas: ae.recibeRemesas ? (ae.montoRemesasMensual ?? 0) : 0,
    gastosMensuales: ae.gastosMensualesEstimados,
    ahorros: ae.tieneAhorros ? (ae.montoAhorros ?? 0) : 0,
    cantidadDependientes: ae.cantidadDependientes,
    activoEfectivo: ae.activoEfectivo,
    activoMueble: ae.activoMueble,
    activoInmueble: ae.activoInmueble,
    pasivoObligatorio: ae.pasivoObligatorio,
    pasivoHipotecario: ae.pasivoHipotecario,
    pasivoOtro: ae.pasivoOtro,
    gastoVivienda: ae.gastoVivienda,
    tipoViviendaId: ae.tipoViviendaId ?? null,
  }
}

function aActividadEconomicaFrontend(ae: ActividadEconomicaApi | null): ActividadEconomica | null {
  if (!ae) return null

  const esEmpleado = ae.tipoSituacionLaboral === SituacionLaboral.Empleado
  const esIndependiente = ae.tipoSituacionLaboral === SituacionLaboral.Independiente
  const meses = ae.fechaIngresoEmpleo
    ? Math.max(
        0,
        Math.round(
          (Date.now() - new Date(ae.fechaIngresoEmpleo).getTime()) / (1000 * 60 * 60 * 24 * 30),
        ),
      )
    : null

  return {
    id: 'actividad-economica', // 1:1 con el cliente en el backend, no tiene Id propio
    situacionLaboral: ae.tipoSituacionLaboral as SituacionLaboral,
    nombreEmpresaEmpleador: esEmpleado ? ae.nombreEmpleador : null,
    cargoOcupacion: esEmpleado ? ae.ocupacion : null,
    tiempoLaborandoMeses: esEmpleado ? meses : null,
    telefonoEmpleador: null,
    nombreNegocioPropio: esIndependiente ? ae.nombreEmpleador : null,
    tipoNegocio: esIndependiente ? ae.ocupacion : null,
    tiempoNegocioMeses: esIndependiente ? meses : null,
    ingresoMensual: ae.ingresoMensual,
    otrosIngresosMensuales: ae.otrosIngresos,
    gastosMensualesEstimados: ae.gastosMensuales,
    tieneAhorros: ae.ahorros > 0,
    montoAhorros: ae.ahorros > 0 ? ae.ahorros : null,
    recibeRemesas: ae.remesas > 0,
    montoRemesasMensual: ae.remesas > 0 ? ae.remesas : null,
    cantidadDependientes: ae.cantidadDependientes,
    activoEfectivo: ae.activoEfectivo,
    activoMueble: ae.activoMueble,
    activoInmueble: ae.activoInmueble,
    pasivoObligatorio: ae.pasivoObligatorio,
    pasivoHipotecario: ae.pasivoHipotecario,
    pasivoOtro: ae.pasivoOtro,
    gastoVivienda: ae.gastoVivienda,
    tipoViviendaId: ae.tipoViviendaId,
  }
}

async function aClienteApi(payload: ClienteFormValues): Promise<Record<string, unknown>> {
  const { sectorId } = await resolverSectorId(payload.provincia, payload.municipio, payload.sector)
  const requiereConyuge = payload.conyugeNombres != null

  const esFisica = payload.tipoPersona === TipoPersona.Fisica

  return {
    tipoPersona: payload.tipoPersona,
    tipoDocumento: payload.tipoDocumento,
    numeroDocumento: payload.numeroDocumento,
    nombres: payload.nombres,
    apellidos: esFisica ? payload.apellidos : null,
    fechaNacimiento: esFisica ? payload.fechaNacimiento : null,
    sexo: esFisica ? payload.sexo : null,
    nacionalidad: payload.nacionalidad,
    estadoCivil: esFisica ? payload.estadoCivil : null,
    telefono: payload.telefono,
    telefonoAlterno: payload.telefonoAlterno ?? null,
    email: payload.email ?? null,
    sectorId,
    direccion: payload.direccion,
    estado: payload.estado,
    rnc: payload.rnc ?? null,
    esPep: payload.esPep,
    tipoPep: payload.esPep ? (payload.tipoPep ?? null) : null,
    administraFondosPublicos: payload.administraFondosPublicos,
    fechaInicioExposicionPep: payload.esPep ? (payload.fechaInicioExposicionPep ?? null) : null,
    fechaFinExposicionPep: payload.esPep ? (payload.fechaFinExposicionPep ?? null) : null,
    esGubernamental: payload.esGubernamental,
    categoriaRiesgoId: payload.categoriaRiesgoId ?? null,
    limiteCredito: payload.limiteCredito ?? null,
    conyuge: requiereConyuge
      ? {
          conyugeClienteId: null,
          nombres: payload.conyugeNombres,
          apellidos: payload.conyugeApellidos ?? '',
          numeroDocumento: payload.conyugeDocumento ?? null,
          telefono: payload.conyugeTelefono ?? null,
          ocupacion: payload.conyugeOcupacion ?? null,
          ingresoMensual: null,
        }
      : null,
    actividadEconomica: aActividadEconomicaApi(payload.actividadEconomica),
    empresasParticipacion: payload.empresasParticipacion.map((e) => ({
      nombreEmpresa: e.nombreEmpresa,
      rnc: e.rnc ?? null,
      tipoRelacion: e.tipoRelacion,
      porcentajeParticipacion: e.porcentajeParticipacion ?? null,
    })),
  }
}

async function aClienteFrontend(c: ClienteApi): Promise<Cliente> {
  const { provincia, municipio, sector } = await resolverNombresPorSectorId(c.sectorId)
  return {
    id: c.id,
    tipoPersona: c.tipoPersona as Cliente['tipoPersona'],
    tipoDocumento: c.tipoDocumento as Cliente['tipoDocumento'],
    numeroDocumento: c.numeroDocumento,
    nombres: c.nombres,
    apellidos: c.apellidos,
    fechaNacimiento: c.fechaNacimiento,
    sexo: c.sexo as Cliente['sexo'],
    nacionalidad: c.nacionalidad,
    estadoCivil: c.estadoCivil as Cliente['estadoCivil'],
    telefono: c.telefono,
    telefonoAlterno: c.telefonoAlterno,
    email: c.email,
    provincia,
    municipio,
    sector: sector || null,
    direccion: c.direccion,
    rnc: c.rnc,
    esPep: c.esPep,
    tipoPep: c.tipoPep as Cliente['tipoPep'],
    administraFondosPublicos: c.administraFondosPublicos,
    fechaInicioExposicionPep: c.fechaInicioExposicionPep,
    fechaFinExposicionPep: c.fechaFinExposicionPep,
    esGubernamental: c.esGubernamental,
    categoriaRiesgoId: c.categoriaRiesgoId,
    limiteCredito: c.limiteCredito,
    enListaSospechosos: c.enListaSospechosos,
    conyugeNombres: c.conyuge?.nombres ?? null,
    conyugeApellidos: c.conyuge?.apellidos ?? null,
    conyugeDocumento: c.conyuge?.numeroDocumento ?? null,
    conyugeTelefono: c.conyuge?.telefono ?? null,
    conyugeOcupacion: c.conyuge?.ocupacion ?? null,
    estado: c.estado as EstadoCliente,
    fechaRegistro: c.fechaRegistro,
    actividadEconomica: aActividadEconomicaFrontend(c.actividadEconomica),
    empresasParticipacion: c.empresasParticipacion.map((e) => ({
      id: e.id,
      nombreEmpresa: e.nombreEmpresa,
      rnc: e.rnc,
      tipoRelacion: e.tipoRelacion as Cliente['empresasParticipacion'][number]['tipoRelacion'],
      porcentajeParticipacion: e.porcentajeParticipacion,
      actividadEmpresa: null,
    })),
  }
}

async function aListItemFrontend(c: ClienteListItemApi): Promise<ClienteListItem> {
  // El listado sólo trae SectorId — se resuelve contra el catálogo geográfico, que
  // `catalogoGeograficoService` cachea en memoria tras la primera llamada (una sola carga
  // por sesión, no N por fila).
  const { provincia } = await resolverNombresPorSectorId(c.sectorId)
  return {
    id: c.id,
    tipoPersona: c.tipoPersona as ClienteListItem['tipoPersona'],
    numeroDocumento: c.numeroDocumento,
    nombreCompleto: c.nombreCompleto,
    telefono: c.telefono,
    provincia,
    estado: c.estado as EstadoCliente,
    fechaRegistro: c.fechaRegistro,
  }
}

export const clientesService = {
  async listar(params: ObtenerClientesParams = {}): Promise<PagedResult<ClienteListItem>> {
    const { data } = await apiClient.get<PagedResultApi<ClienteListItemApi>>('/Clientes', {
      params: {
        page: params.page,
        pageSize: params.pageSize,
        busqueda: params.busqueda || undefined,
        estado: params.estado,
      },
    })
    return {
      items: await Promise.all(data.items.map(aListItemFrontend)),
      page: data.page,
      pageSize: data.pageSize,
      totalCount: data.totalCount,
      totalPages: data.totalPages,
    }
  },

  async obtenerPorId(id: string): Promise<Cliente> {
    const { data } = await apiClient.get<ClienteApi>(`/Clientes/${id}`)
    return aClienteFrontend(data)
  },

  async crear(payload: ClienteFormValues): Promise<Cliente> {
    const body = await aClienteApi(payload)
    const { data } = await apiClient.post<ClienteApi>('/Clientes', body)
    return aClienteFrontend(data)
  },

  async actualizar(id: string, payload: ClienteFormValues): Promise<Cliente> {
    const body = await aClienteApi(payload)
    const { data } = await apiClient.put<ClienteApi>(`/Clientes/${id}`, body)
    return aClienteFrontend(data)
  },

  /** Marca/desmarca AML — endpoint dedicado, requiere el permiso `Cliente.MarcarSospechoso`. */
  async marcarSospechoso(id: string, enListaSospechosos: boolean, nota?: string): Promise<Cliente> {
    const { data } = await apiClient.put<ClienteApi>(`/Clientes/${id}/sospechoso`, {
      enListaSospechosos,
      nota: nota || null,
    })
    return aClienteFrontend(data)
  },

  async historial(id: string): Promise<HistorialCambio[]> {
    const { data } = await apiClient.get<HistorialCambioApi[]>(`/Clientes/${id}/historial`)
    return data.map((h) => ({
      id: h.id,
      campo: h.campo,
      valorAnterior: h.valorAnterior,
      valorNuevo: h.valorNuevo,
      fecha: h.fecha,
      usuarioId: h.usuarioId,
      motivo: h.motivo,
    }))
  },
}
