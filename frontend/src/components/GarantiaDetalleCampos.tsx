import { Car, Home } from 'lucide-react'
import { Input, Select } from './ui'
import { ClienteSelector, type ClienteSeleccionado } from './ClienteSelector'
import { useQuery } from '@tanstack/react-query'
import { catalogosService } from '../services/catalogosService'
import type { Garantia, GarantiaInmueble, GarantiaVehiculo } from '../types/solicitud'
import type { GarantiaInmuebleInput, GarantiaInput, GarantiaVehiculoInput } from '../services/solicitudesService'

/** Ids del seed `SeedData.GruposGarantia()` (backend) — deciden qué sub-formulario mostrar,
 * igual convención que el resto de la UI hardcodea ids de catálogo conocidos (ver
 * `tipoRelacionadoId: 1` en SolicitudFormModal). */
export const GRUPO_GARANTIA_BIENES_RAICES = 1
export const GRUPO_GARANTIA_VEHICULOS = 3

interface VehiculoValue {
  tipo: string
  marca: string
  modelo: string
  color: string
  anio: string
  chasis: string
  numeroMotor: string
  numeroSerie: string
  emisionMatricula: string
  placa: string
  puertas: string
  pasajeros: string
  cilindros: string
  duenoMatricula: string
  cedulaDuenoMatricula: string
  esPropio: boolean
  nombreVendedor: string
  direccionVendedor: string
  cedulaVendedor: string
  rncPersonaFisicaVendedor: boolean
  financiadoPor: string
  telefonoVendedor: string
  compradoACredito: boolean
  matriculaConOposicion: boolean
  valorOrganismoRecaudador: string
  valorVenta: string
}

interface InmuebleValue {
  numeroSolar: string
  numeroManzana: string
  porcion: string
  numeroLibro: string
  numeroFolio: string
  provinciaId: number | ''
  municipioId: number | ''
  propiedadesVivienda: string
  estadoVivienda: string
  extension: string
  parcela: string
  distritoCatastral: string
  limites: string
  valorTerreno: string
  areaTerreno: string
  valorConstruccion: string
  areaConstruccion: string
}

export interface GarantiaDetalleValue {
  idAlterno: string
  direccionPropiedad: string
  numeroRegistro: string
  esNueva: boolean
  fechaRecibida: string
  anioConstruccion: string
  propietario: string
  garante: ClienteSeleccionado | null
  carpetaImagenes: string
  notas: string
  asegurada: boolean
  aseguradora: string
  numeroPoliza: string
  fechaPoliza: string
  vencePoliza: string
  vehiculo: VehiculoValue
  inmueble: InmuebleValue
}

export function garantiaDetalleVacia(): GarantiaDetalleValue {
  return {
    idAlterno: '',
    direccionPropiedad: '',
    numeroRegistro: '',
    esNueva: false,
    fechaRecibida: '',
    anioConstruccion: '',
    propietario: '',
    garante: null,
    carpetaImagenes: '',
    notas: '',
    asegurada: false,
    aseguradora: '',
    numeroPoliza: '',
    fechaPoliza: '',
    vencePoliza: '',
    vehiculo: {
      tipo: '',
      marca: '',
      modelo: '',
      color: '',
      anio: '',
      chasis: '',
      numeroMotor: '',
      numeroSerie: '',
      emisionMatricula: '',
      placa: '',
      puertas: '',
      pasajeros: '',
      cilindros: '',
      duenoMatricula: '',
      cedulaDuenoMatricula: '',
      esPropio: false,
      nombreVendedor: '',
      direccionVendedor: '',
      cedulaVendedor: '',
      rncPersonaFisicaVendedor: false,
      financiadoPor: '',
      telefonoVendedor: '',
      compradoACredito: false,
      matriculaConOposicion: false,
      valorOrganismoRecaudador: '',
      valorVenta: '',
    },
    inmueble: {
      numeroSolar: '',
      numeroManzana: '',
      porcion: '',
      numeroLibro: '',
      numeroFolio: '',
      provinciaId: '',
      municipioId: '',
      propiedadesVivienda: '',
      estadoVivienda: '',
      extension: '',
      parcela: '',
      distritoCatastral: '',
      limites: '',
      valorTerreno: '',
      areaTerreno: '',
      valorConstruccion: '',
      areaConstruccion: '',
    },
  }
}

const num = (v: number | null | undefined) => (v == null ? '' : String(v))
const vTexto = (v: string | null | undefined) => v ?? ''

function vehiculoDesdeExistente(v: GarantiaVehiculo | null): VehiculoValue {
  const vacio = garantiaDetalleVacia().vehiculo
  if (!v) return vacio
  return {
    tipo: vTexto(v.tipo),
    marca: vTexto(v.marca),
    modelo: vTexto(v.modelo),
    color: vTexto(v.color),
    anio: num(v.anio),
    chasis: vTexto(v.chasis),
    numeroMotor: vTexto(v.numeroMotor),
    numeroSerie: vTexto(v.numeroSerie),
    emisionMatricula: vTexto(v.emisionMatricula),
    placa: vTexto(v.placa),
    puertas: num(v.puertas),
    pasajeros: num(v.pasajeros),
    cilindros: num(v.cilindros),
    duenoMatricula: vTexto(v.duenoMatricula),
    cedulaDuenoMatricula: vTexto(v.cedulaDuenoMatricula),
    esPropio: v.esPropio,
    nombreVendedor: vTexto(v.nombreVendedor),
    direccionVendedor: vTexto(v.direccionVendedor),
    cedulaVendedor: vTexto(v.cedulaVendedor),
    rncPersonaFisicaVendedor: v.rncPersonaFisicaVendedor,
    financiadoPor: vTexto(v.financiadoPor),
    telefonoVendedor: vTexto(v.telefonoVendedor),
    compradoACredito: v.compradoACredito,
    matriculaConOposicion: v.matriculaConOposicion,
    valorOrganismoRecaudador: num(v.valorOrganismoRecaudador),
    valorVenta: num(v.valorVenta),
  }
}

function inmuebleDesdeExistente(i: GarantiaInmueble | null): InmuebleValue {
  const vacio = garantiaDetalleVacia().inmueble
  if (!i) return vacio
  return {
    numeroSolar: vTexto(i.numeroSolar),
    numeroManzana: vTexto(i.numeroManzana),
    porcion: vTexto(i.porcion),
    numeroLibro: vTexto(i.numeroLibro),
    numeroFolio: vTexto(i.numeroFolio),
    provinciaId: i.provinciaId ?? '',
    municipioId: i.municipioId ?? '',
    propiedadesVivienda: vTexto(i.propiedadesVivienda),
    estadoVivienda: vTexto(i.estadoVivienda),
    extension: num(i.extension),
    parcela: vTexto(i.parcela),
    distritoCatastral: vTexto(i.distritoCatastral),
    limites: vTexto(i.limites),
    valorTerreno: num(i.valorTerreno),
    areaTerreno: num(i.areaTerreno),
    valorConstruccion: num(i.valorConstruccion),
    areaConstruccion: num(i.areaConstruccion),
  }
}

/** Prefill para editar una garantía ya existente (viene de `GET /solicitudes/{id}`). */
export function garantiaDetalleDesdeExistente(g: Garantia): GarantiaDetalleValue {
  return {
    idAlterno: vTexto(g.idAlterno),
    direccionPropiedad: vTexto(g.direccionPropiedad),
    numeroRegistro: vTexto(g.numeroRegistro),
    esNueva: g.esNueva,
    fechaRecibida: vTexto(g.fechaRecibida),
    anioConstruccion: num(g.anioConstruccion),
    propietario: vTexto(g.propietario),
    garante: g.garanteId ? { clienteId: g.garanteId, clienteNombre: g.garanteNombre ?? '', clienteDocumento: '' } : null,
    carpetaImagenes: vTexto(g.carpetaImagenes),
    notas: vTexto(g.notas),
    asegurada: g.asegurada,
    aseguradora: vTexto(g.aseguradora),
    numeroPoliza: vTexto(g.numeroPoliza),
    fechaPoliza: vTexto(g.fechaPoliza),
    vencePoliza: vTexto(g.vencePoliza),
    vehiculo: vehiculoDesdeExistente(g.datosVehiculo),
    inmueble: inmuebleDesdeExistente(g.datosInmueble),
  }
}

const aNumero = (v: string) => (v.trim() === '' ? null : Number(v))
const aTexto = (v: string) => (v.trim() === '' ? null : v)

function vehiculoTieneDatos(v: VehiculoValue): boolean {
  return Object.entries(v).some(([clave, valor]) =>
    typeof valor === 'boolean' ? (clave === 'esPropio' ? false : valor) : valor.trim() !== '',
  )
}

function inmuebleTieneDatos(i: InmuebleValue): boolean {
  return Object.values(i).some((valor) => valor !== '')
}

function vehiculoARequest(v: VehiculoValue): GarantiaVehiculoInput {
  return {
    tipo: aTexto(v.tipo),
    marca: aTexto(v.marca),
    modelo: aTexto(v.modelo),
    color: aTexto(v.color),
    anio: aNumero(v.anio),
    chasis: aTexto(v.chasis),
    numeroMotor: aTexto(v.numeroMotor),
    numeroSerie: aTexto(v.numeroSerie),
    emisionMatricula: aTexto(v.emisionMatricula),
    placa: aTexto(v.placa),
    puertas: aNumero(v.puertas),
    pasajeros: aNumero(v.pasajeros),
    cilindros: aNumero(v.cilindros),
    duenoMatricula: aTexto(v.duenoMatricula),
    cedulaDuenoMatricula: aTexto(v.cedulaDuenoMatricula),
    esPropio: v.esPropio,
    nombreVendedor: aTexto(v.nombreVendedor),
    direccionVendedor: aTexto(v.direccionVendedor),
    cedulaVendedor: aTexto(v.cedulaVendedor),
    rncPersonaFisicaVendedor: v.rncPersonaFisicaVendedor,
    financiadoPor: aTexto(v.financiadoPor),
    telefonoVendedor: aTexto(v.telefonoVendedor),
    compradoACredito: v.compradoACredito,
    matriculaConOposicion: v.matriculaConOposicion,
    valorOrganismoRecaudador: aNumero(v.valorOrganismoRecaudador),
    valorVenta: aNumero(v.valorVenta),
  }
}

function inmuebleARequest(i: InmuebleValue): GarantiaInmuebleInput {
  return {
    numeroSolar: aTexto(i.numeroSolar),
    numeroManzana: aTexto(i.numeroManzana),
    porcion: aTexto(i.porcion),
    numeroLibro: aTexto(i.numeroLibro),
    numeroFolio: aTexto(i.numeroFolio),
    provinciaId: i.provinciaId === '' ? null : i.provinciaId,
    municipioId: i.municipioId === '' ? null : i.municipioId,
    propiedadesVivienda: aTexto(i.propiedadesVivienda),
    estadoVivienda: aTexto(i.estadoVivienda),
    extension: aNumero(i.extension),
    parcela: aTexto(i.parcela),
    distritoCatastral: aTexto(i.distritoCatastral),
    limites: aTexto(i.limites),
    valorTerreno: aNumero(i.valorTerreno),
    areaTerreno: aNumero(i.areaTerreno),
    valorConstruccion: aNumero(i.valorConstruccion),
    areaConstruccion: aNumero(i.areaConstruccion),
  }
}

/** Recorta el detalle capturado a la forma que espera el backend (`CrearGarantiaRequest`/
 * `GarantiaRequest`) — sólo manda `datosVehiculo`/`datosInmueble` cuando el grupo elegido
 * corresponde y hay al menos un campo lleno, para no crear filas hijas vacías. */
export function garantiaDetalleARequest(
  v: GarantiaDetalleValue,
  grupoGarantiaId: number | '',
): Omit<GarantiaInput, 'tipoGarantiaId' | 'grupoGarantiaId' | 'descripcion' | 'valorTasado'> {
  return {
    idAlterno: aTexto(v.idAlterno),
    direccionPropiedad: aTexto(v.direccionPropiedad),
    numeroRegistro: aTexto(v.numeroRegistro),
    esNueva: v.esNueva,
    fechaRecibida: aTexto(v.fechaRecibida),
    anioConstruccion: aNumero(v.anioConstruccion),
    propietario: aTexto(v.propietario),
    garanteId: v.garante?.clienteId ? v.garante.clienteId : null,
    carpetaImagenes: aTexto(v.carpetaImagenes),
    notas: aTexto(v.notas),
    asegurada: v.asegurada,
    aseguradora: aTexto(v.aseguradora),
    numeroPoliza: aTexto(v.numeroPoliza),
    fechaPoliza: aTexto(v.fechaPoliza),
    vencePoliza: aTexto(v.vencePoliza),
    datosVehiculo:
      grupoGarantiaId === GRUPO_GARANTIA_VEHICULOS && vehiculoTieneDatos(v.vehiculo)
        ? vehiculoARequest(v.vehiculo)
        : null,
    datosInmueble:
      grupoGarantiaId === GRUPO_GARANTIA_BIENES_RAICES && inmuebleTieneDatos(v.inmueble)
        ? inmuebleARequest(v.inmueble)
        : null,
  }
}

interface GarantiaDetalleCamposProps {
  value: GarantiaDetalleValue
  onChange: (value: GarantiaDetalleValue) => void
  /** Decide si se muestra el sub-formulario de Vehículo o el de Solar/Inmueble. */
  grupoGarantiaId: number | ''
}

/**
 * Campos adicionales de una garantía, validados contra la pantalla real "Registro de
 * garantías" de Advansys (pestañas Generales · Garantía de Vehículo · Sobre el Solar) — ver
 * docs/PLAN-MEJORA-SIGEC-desde-Advansys.md §10. Se usa tanto en el alta/edición de solicitud
 * (`SolicitudFormModal`) como en el registro definitivo de garantía previo a desembolso
 * (`SolicitudDetallePage`).
 */
export function GarantiaDetalleCampos({ value, onChange, grupoGarantiaId }: GarantiaDetalleCamposProps) {
  const { data: provincias } = useQuery({ queryKey: ['catalogos', 'provincias'], queryFn: () => catalogosService.provincias() })
  const { data: municipios } = useQuery({ queryKey: ['catalogos', 'municipios'], queryFn: () => catalogosService.municipios() })
  const municipiosDeProvincia = municipios?.filter((m) => m.provinciaId === value.inmueble.provinciaId) ?? []

  function set(cambios: Partial<GarantiaDetalleValue>) {
    onChange({ ...value, ...cambios })
  }
  function setVehiculo(cambios: Partial<VehiculoValue>) {
    onChange({ ...value, vehiculo: { ...value.vehiculo, ...cambios } })
  }
  function setInmueble(cambios: Partial<InmuebleValue>) {
    onChange({ ...value, inmueble: { ...value.inmueble, ...cambios } })
  }

  return (
    <div className="flex flex-col gap-4">
      <div className="grid grid-cols-1 gap-3 sm:grid-cols-3">
        <Input label="Id. alterno" value={value.idAlterno} onChange={(e) => set({ idAlterno: e.target.value })} />
        <Input label="No. de registro" value={value.numeroRegistro} onChange={(e) => set({ numeroRegistro: e.target.value })} />
        <Input
          label="Fecha recibida"
          type="date"
          value={value.fechaRecibida}
          onChange={(e) => set({ fechaRecibida: e.target.value })}
        />
        <Input
          label="Dirección de la propiedad"
          className="sm:col-span-2"
          value={value.direccionPropiedad}
          onChange={(e) => set({ direccionPropiedad: e.target.value })}
        />
        <Input
          label="Año construcción"
          type="number"
          value={value.anioConstruccion}
          onChange={(e) => set({ anioConstruccion: e.target.value })}
        />
        <Input label="Propietario" value={value.propietario} onChange={(e) => set({ propietario: e.target.value })} />
        <Input
          label="Carpeta de imágenes"
          value={value.carpetaImagenes}
          onChange={(e) => set({ carpetaImagenes: e.target.value })}
        />
        <label className="flex items-center gap-2 self-end pb-2 text-sm text-navy-900 dark:text-gray-200">
          <input
            type="checkbox"
            checked={value.esNueva}
            onChange={(e) => set({ esNueva: e.target.checked })}
            className="h-4 w-4 rounded border-navy-300"
          />
          Garantía es nueva
        </label>
      </div>

      <div>
        <ClienteSelector value={value.garante} onChange={(garante) => set({ garante })} />
        <p className="mt-1 text-xs text-navy-500 dark:text-gray-400">
          Garante/aval sobre esta garantía puntual, opcional — un socio con expediente propio.
        </p>
      </div>

      <Input label="Notas" value={value.notas} onChange={(e) => set({ notas: e.target.value })} />

      <div className="border-t border-navy-100 pt-4 dark:border-gray-700">
        <label className="mb-3 flex items-center gap-2 text-sm font-medium text-navy-900 dark:text-gray-200">
          <input
            type="checkbox"
            checked={value.asegurada}
            onChange={(e) => set({ asegurada: e.target.checked })}
            className="h-4 w-4 rounded border-navy-300"
          />
          El bien en garantía está asegurado
        </label>
        {value.asegurada && (
          <div className="grid grid-cols-1 gap-3 sm:grid-cols-4">
            <Input
              label="Aseguradora"
              className="sm:col-span-2"
              value={value.aseguradora}
              onChange={(e) => set({ aseguradora: e.target.value })}
            />
            <Input label="No. póliza" value={value.numeroPoliza} onChange={(e) => set({ numeroPoliza: e.target.value })} />
            <Input
              label="Fecha póliza"
              type="date"
              value={value.fechaPoliza}
              onChange={(e) => set({ fechaPoliza: e.target.value })}
            />
            <Input
              label="Vence póliza"
              type="date"
              value={value.vencePoliza}
              onChange={(e) => set({ vencePoliza: e.target.value })}
            />
          </div>
        )}
      </div>

      {grupoGarantiaId === GRUPO_GARANTIA_VEHICULOS && (
        <div className="border-t border-navy-100 pt-4 dark:border-gray-700">
          <p className="mb-3 flex items-center gap-2 text-xs font-semibold uppercase tracking-wide text-navy-500 dark:text-gray-400">
            <Car size={14} /> Garantía de vehículo
          </p>
          <div className="grid grid-cols-1 gap-3 sm:grid-cols-4">
            <Input label="Tipo" value={value.vehiculo.tipo} onChange={(e) => setVehiculo({ tipo: e.target.value })} />
            <Input label="Marca" value={value.vehiculo.marca} onChange={(e) => setVehiculo({ marca: e.target.value })} />
            <Input label="Modelo" value={value.vehiculo.modelo} onChange={(e) => setVehiculo({ modelo: e.target.value })} />
            <Input label="Color" value={value.vehiculo.color} onChange={(e) => setVehiculo({ color: e.target.value })} />
            <Input label="Año" type="number" value={value.vehiculo.anio} onChange={(e) => setVehiculo({ anio: e.target.value })} />
            <Input label="Chasis" value={value.vehiculo.chasis} onChange={(e) => setVehiculo({ chasis: e.target.value })} />
            <Input label="Número de motor" value={value.vehiculo.numeroMotor} onChange={(e) => setVehiculo({ numeroMotor: e.target.value })} />
            <Input label="Número de serie" value={value.vehiculo.numeroSerie} onChange={(e) => setVehiculo({ numeroSerie: e.target.value })} />
            <Input
              label="Emisión matrícula"
              type="date"
              value={value.vehiculo.emisionMatricula}
              onChange={(e) => setVehiculo({ emisionMatricula: e.target.value })}
            />
            <Input label="Placa" value={value.vehiculo.placa} onChange={(e) => setVehiculo({ placa: e.target.value })} />
            <Input label="Puertas" type="number" value={value.vehiculo.puertas} onChange={(e) => setVehiculo({ puertas: e.target.value })} />
            <Input label="Pasajeros" type="number" value={value.vehiculo.pasajeros} onChange={(e) => setVehiculo({ pasajeros: e.target.value })} />
            <Input label="Cilindros" type="number" value={value.vehiculo.cilindros} onChange={(e) => setVehiculo({ cilindros: e.target.value })} />
            <Input
              label="Dueño de matrícula"
              value={value.vehiculo.duenoMatricula}
              onChange={(e) => setVehiculo({ duenoMatricula: e.target.value })}
            />
            <Input
              label="Cédula dueño matrícula"
              value={value.vehiculo.cedulaDuenoMatricula}
              onChange={(e) => setVehiculo({ cedulaDuenoMatricula: e.target.value })}
            />
            <label className="flex items-center gap-2 self-end pb-2 text-sm text-navy-900 dark:text-gray-200">
              <input
                type="checkbox"
                checked={value.vehiculo.esPropio}
                onChange={(e) => setVehiculo({ esPropio: e.target.checked })}
                className="h-4 w-4 rounded border-navy-300"
              />
              Propio
            </label>
          </div>

          <p className="mb-2 mt-4 text-xs font-medium text-navy-500 dark:text-gray-400">Vendedor</p>
          <div className="grid grid-cols-1 gap-3 sm:grid-cols-4">
            <Input
              label="Nombre del vendedor"
              className="sm:col-span-2"
              value={value.vehiculo.nombreVendedor}
              onChange={(e) => setVehiculo({ nombreVendedor: e.target.value })}
            />
            <Input
              label="Dirección del vendedor"
              className="sm:col-span-2"
              value={value.vehiculo.direccionVendedor}
              onChange={(e) => setVehiculo({ direccionVendedor: e.target.value })}
            />
            <Input
              label="Cédula de vendedor"
              value={value.vehiculo.cedulaVendedor}
              onChange={(e) => setVehiculo({ cedulaVendedor: e.target.value })}
            />
            <label className="flex items-center gap-2 self-end pb-2 text-sm text-navy-900 dark:text-gray-200">
              <input
                type="checkbox"
                checked={value.vehiculo.rncPersonaFisicaVendedor}
                onChange={(e) => setVehiculo({ rncPersonaFisicaVendedor: e.target.checked })}
                className="h-4 w-4 rounded border-navy-300"
              />
              RNC pers. física
            </label>
            <Input
              label="Financiado por"
              value={value.vehiculo.financiadoPor}
              onChange={(e) => setVehiculo({ financiadoPor: e.target.value })}
            />
            <Input
              label="Teléfono vendedor"
              value={value.vehiculo.telefonoVendedor}
              onChange={(e) => setVehiculo({ telefonoVendedor: e.target.value })}
            />
            <label className="flex items-center gap-2 self-end pb-2 text-sm text-navy-900 dark:text-gray-200">
              <input
                type="checkbox"
                checked={value.vehiculo.compradoACredito}
                onChange={(e) => setVehiculo({ compradoACredito: e.target.checked })}
                className="h-4 w-4 rounded border-navy-300"
              />
              Comprado a crédito
            </label>
            <label className="flex items-center gap-2 self-end pb-2 text-sm text-navy-900 dark:text-gray-200">
              <input
                type="checkbox"
                checked={value.vehiculo.matriculaConOposicion}
                onChange={(e) => setVehiculo({ matriculaConOposicion: e.target.checked })}
                className="h-4 w-4 rounded border-navy-300"
              />
              Matrícula con oposición
            </label>
            <Input
              label="Valor organismo recaudador"
              type="number"
              value={value.vehiculo.valorOrganismoRecaudador}
              onChange={(e) => setVehiculo({ valorOrganismoRecaudador: e.target.value })}
            />
            <Input
              label="Valor de venta"
              type="number"
              value={value.vehiculo.valorVenta}
              onChange={(e) => setVehiculo({ valorVenta: e.target.value })}
            />
          </div>
        </div>
      )}

      {grupoGarantiaId === GRUPO_GARANTIA_BIENES_RAICES && (
        <div className="border-t border-navy-100 pt-4 dark:border-gray-700">
          <p className="mb-3 flex items-center gap-2 text-xs font-semibold uppercase tracking-wide text-navy-500 dark:text-gray-400">
            <Home size={14} /> Sobre el solar
          </p>
          <div className="grid grid-cols-1 gap-3 sm:grid-cols-4">
            <Input label="No. solar" value={value.inmueble.numeroSolar} onChange={(e) => setInmueble({ numeroSolar: e.target.value })} />
            <Input label="No. manzana" value={value.inmueble.numeroManzana} onChange={(e) => setInmueble({ numeroManzana: e.target.value })} />
            <Input label="Porción" value={value.inmueble.porcion} onChange={(e) => setInmueble({ porcion: e.target.value })} />
            <Input label="No. libro" value={value.inmueble.numeroLibro} onChange={(e) => setInmueble({ numeroLibro: e.target.value })} />
            <Input label="No. folio" value={value.inmueble.numeroFolio} onChange={(e) => setInmueble({ numeroFolio: e.target.value })} />
            <Select
              label="Provincia"
              value={value.inmueble.provinciaId}
              onChange={(e) =>
                setInmueble({ provinciaId: e.target.value ? Number(e.target.value) : '', municipioId: '' })
              }
            >
              <option value="">Selecciona…</option>
              {provincias?.map((p) => (
                <option key={p.id} value={p.id}>
                  {p.nombre}
                </option>
              ))}
            </Select>
            <Select
              label="Municipio"
              value={value.inmueble.municipioId}
              onChange={(e) => setInmueble({ municipioId: e.target.value ? Number(e.target.value) : '' })}
              disabled={!value.inmueble.provinciaId}
            >
              <option value="">Selecciona…</option>
              {municipiosDeProvincia.map((m) => (
                <option key={m.id} value={m.id}>
                  {m.nombre}
                </option>
              ))}
            </Select>
            <Input label="Extensión" type="number" value={value.inmueble.extension} onChange={(e) => setInmueble({ extension: e.target.value })} />
            <Input label="Parcela" value={value.inmueble.parcela} onChange={(e) => setInmueble({ parcela: e.target.value })} />
            <Input
              label="Distrito catastral"
              value={value.inmueble.distritoCatastral}
              onChange={(e) => setInmueble({ distritoCatastral: e.target.value })}
            />
            <Input
              label="Propiedades vivienda"
              value={value.inmueble.propiedadesVivienda}
              onChange={(e) => setInmueble({ propiedadesVivienda: e.target.value })}
            />
            <Input
              label="Estado de la vivienda"
              value={value.inmueble.estadoVivienda}
              onChange={(e) => setInmueble({ estadoVivienda: e.target.value })}
            />
            <Input
              label="Límites"
              className="sm:col-span-2"
              value={value.inmueble.limites}
              onChange={(e) => setInmueble({ limites: e.target.value })}
            />
            <Input
              label="Valor terreno"
              type="number"
              value={value.inmueble.valorTerreno}
              onChange={(e) => setInmueble({ valorTerreno: e.target.value })}
            />
            <Input
              label="Área de terreno"
              type="number"
              value={value.inmueble.areaTerreno}
              onChange={(e) => setInmueble({ areaTerreno: e.target.value })}
            />
            <Input
              label="Valor construcción"
              type="number"
              value={value.inmueble.valorConstruccion}
              onChange={(e) => setInmueble({ valorConstruccion: e.target.value })}
            />
            <Input
              label="Área de construcción"
              type="number"
              value={value.inmueble.areaConstruccion}
              onChange={(e) => setInmueble({ areaConstruccion: e.target.value })}
            />
          </div>
        </div>
      )}
    </div>
  )
}
