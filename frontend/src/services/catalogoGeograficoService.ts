import { apiClient } from './apiClient'

export interface ProvinciaApi {
  id: number
  codigo: string
  nombre: string
  activo: boolean
}

export interface MunicipioApi {
  id: number
  codigo: string
  nombre: string
  activo: boolean
  provinciaId: number
}

export interface SectorApi {
  id: number
  codigo: string
  nombre: string
  activo: boolean
  municipioId: number
}

interface CatalogoGeografico {
  provincias: ProvinciaApi[]
  municipios: MunicipioApi[]
  sectores: SectorApi[]
}

let cache: CatalogoGeografico | null = null
let cargaEnCurso: Promise<CatalogoGeografico> | null = null

/**
 * Catálogo Provincia→Municipio→Sector (`/api/v1/catalogos/*`). Se cachea en memoria del
 * proceso del navegador: son datos de referencia que no cambian durante una sesión, y
 * `clientesService` los necesita en cada alta/edición para resolver `SectorId`.
 */
async function obtenerCatalogo(): Promise<CatalogoGeografico> {
  if (cache) return cache
  if (!cargaEnCurso) {
    cargaEnCurso = Promise.all([
      apiClient.get<ProvinciaApi[]>('/v1/catalogos/provincias'),
      apiClient.get<MunicipioApi[]>('/v1/catalogos/municipios'),
      apiClient.get<SectorApi[]>('/v1/catalogos/sectores'),
    ]).then(([provincias, municipios, sectores]) => {
      cache = { provincias: provincias.data, municipios: municipios.data, sectores: sectores.data }
      return cache
    })
  }
  return cargaEnCurso
}

function normaliza(texto: string): string {
  return texto
    .trim()
    .toLowerCase()
    .normalize('NFD')
    .replace(new RegExp('[̀-ͯ]', 'g'), '') // quita acentos para comparar
}

/**
 * Resuelve el trío de texto libre que captura el formulario (provincia de un `<select>`
 * fijo, municipio y sector de texto libre — ver `clienteSchema.ts`) al `SectorId` real que
 * exige el backend. La provincia siempre encuentra catálogo (las 32 están sembradas,
 * Fase 12); municipio y sector caen al primero del padre si el texto no calza exacto — el
 * dato específico que el usuario escribió no se pierde, se conserva en `Direccion` (ver
 * `clientesService.crear/actualizar`). No es un catastro completo del país: es el mínimo
 * para que la cascada nunca se quede sin destino.
 */
export async function resolverSectorId(
  provincia: string,
  municipio: string,
  sector: string | null | undefined,
): Promise<{ sectorId: number; coincidenciaExacta: boolean }> {
  const catalogo = await obtenerCatalogo()

  const provinciaEncontrada =
    catalogo.provincias.find((p) => normaliza(p.nombre) === normaliza(provincia)) ??
    catalogo.provincias[0]

  const municipiosDeProvincia = catalogo.municipios.filter(
    (m) => m.provinciaId === provinciaEncontrada.id,
  )
  const municipioEncontrado =
    municipiosDeProvincia.find((m) => normaliza(m.nombre) === normaliza(municipio)) ??
    municipiosDeProvincia[0]

  const sectoresDeMunicipio = catalogo.sectores.filter(
    (s) => s.municipioId === municipioEncontrado.id,
  )
  const sectorEncontrado = sector
    ? (sectoresDeMunicipio.find((s) => normaliza(s.nombre) === normaliza(sector)) ??
      sectoresDeMunicipio[0])
    : sectoresDeMunicipio[0]

  const coincidenciaExacta =
    normaliza(provinciaEncontrada.nombre) === normaliza(provincia) &&
    normaliza(municipioEncontrado.nombre) === normaliza(municipio) &&
    (!sector || normaliza(sectorEncontrado.nombre) === normaliza(sector))

  return { sectorId: sectorEncontrado.id, coincidenciaExacta }
}

/** Inverso: de un `SectorId` real a los tres nombres, para mostrar en la UI (que sigue en texto libre). */
export async function resolverNombresPorSectorId(
  sectorId: number,
): Promise<{ provincia: string; municipio: string; sector: string }> {
  const catalogo = await obtenerCatalogo()
  const sectorEnc = catalogo.sectores.find((s) => s.id === sectorId)
  const municipioEnc = catalogo.municipios.find((m) => m.id === sectorEnc?.municipioId)
  const provinciaEnc = catalogo.provincias.find((p) => p.id === municipioEnc?.provinciaId)
  return {
    provincia: provinciaEnc?.nombre ?? '',
    municipio: municipioEnc?.nombre ?? '',
    sector: sectorEnc?.nombre ?? '',
  }
}
