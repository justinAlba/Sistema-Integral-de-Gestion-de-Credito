/** Formas devueltas por SIGEC.API — ver ConsultaExternaBuroDto / ValidacionCedulaDto en el backend. */

export interface ComportamientoExternoApi {
  anioMes: number
  codigo: number | null
}

export interface CuentaExternaBuroApi {
  id: string
  acreedorId: number
  acreedorNombre: string | null
  tipoProducto: number
  numeroCuenta: string | null
  monedaId: number
  limiteCredito: number | null
  balanceActual: number
  balanceEnMora: number
  cuotaMinima: number
  fechaApertura: string | null
  fechaCierre: string | null
  estatus: number
  montoMaximoAprobado: number | null
  estaSaldada: boolean
  comportamientos: ComportamientoExternoApi[]
}

export interface ConsultaExternaBuroApi {
  id: string
  numeroCedula: string
  clienteId: string | null
  proveedor: string
  score: number
  cantidadCuentas: number
  fechaConsulta: string
  reutilizada: boolean
  cuentas: CuentaExternaBuroApi[]
}

export interface ValidacionCedulaApi {
  id: string
  numeroCedula: string
  digitoVerificadorValido: boolean
  consultaJceRealizada: boolean
  vigenteEnJce: boolean | null
  proveedor: string
  fechaConsulta: string
}
