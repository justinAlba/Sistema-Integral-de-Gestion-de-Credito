import { apiClient } from './apiClient'

export interface ValidacionCedulaApi {
  id: string
  numeroCedula: string
  digitoVerificadorValido: boolean
  consultaJceRealizada: boolean
  vigenteEnJce: boolean | null
  proveedor: string
  fechaConsulta: string
}

/**
 * Validación de identidad en el alta/edición de Cliente (Etapa 0 del flujo, bloqueante según
 * docs/FLUJO-Solicitud-Credito.md) — dígito verificador local (módulo 10) + consulta JCE (stub).
 * Conectado a `IdentidadController` (backend real, Fase 10). Distinto de
 * `consultasExternasService.consultarJce`, que es la pantalla standalone de Consultas Externas.
 */
export const identidadService = {
  async validarCedula(numeroCedula: string, clienteId: string | null): Promise<ValidacionCedulaApi> {
    const { data } = await apiClient.post<ValidacionCedulaApi>('/v1/identidad/validar-cedula', {
      numeroCedula,
      clienteId,
    })
    return data
  },
}
