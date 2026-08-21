import { useState } from 'react'
import { useQuery } from '@tanstack/react-query'
import { Modal, Button, Input } from '../../components/ui'
import { getApiErrorMessage } from '../../services/apiError'
import { useDestinoCreditoMutations } from '../../hooks/useDestinosCredito'
import { politicaCreditoService, type PoliticaCredito } from '../../services/politicaCreditoService'
import type { DestinoCreditoApi, DestinoCreditoPayload } from '../../services/destinosCreditoService'

interface DestinoCreditoModalProps {
  destino: DestinoCreditoApi | null
  onClose: () => void
}

/** Mismo formulón booleano→factor de docs/DICCIONARIO-DATOS.md § DestinosCredito, reproducido
 * aquí sólo para la vista previa — la fórmula real y autoritativa vive en el backend
 * (CalculadoraFactorCapacidadDestino), que la vuelve a calcular al guardar sin importar lo que
 * se muestre acá. Los montos (base, ajustes, tope) salen de la política vigente — configurables
 * desde Administración › Política de crédito, no son constantes del código. */
function previsualizarFactor(
  datos: {
    bienSeAprecia: boolean
    bienSeConsume: boolean
    sirveComoGarantia: boolean
    generaGastosRecurrentes: boolean
    esProductivo: boolean
    esDiscrecional: boolean
  },
  politica: PoliticaCredito,
) {
  let factor = politica.factorCapacidadBase
  if (datos.bienSeAprecia && datos.sirveComoGarantia) factor += politica.ajusteFactorAprecioGarantia
  if (datos.esProductivo) factor += politica.ajusteFactorProductivo
  if (datos.generaGastosRecurrentes) factor += politica.ajusteFactorGastosRecurrentes
  if (datos.bienSeConsume) factor += politica.ajusteFactorConsume
  if (datos.esDiscrecional) factor += politica.ajusteFactorDiscrecional
  return Math.min(politica.factorDestinoMaximo, Math.max(politica.factorDestinoMinimo, factor))
}

const fmtAjuste = (n: number) => (n >= 0 ? `+${n.toFixed(2)}` : n.toFixed(2))

/**
 * Alta y edición de Destino de crédito / finalidad del préstamo (Fase 22). Los seis atributos
 * booleanos alimentan el `FactorCapacidad` que calcula el backend — acá sólo se muestra una
 * previsualización para que el administrador entienda el porqué del número antes de guardar.
 * `puntajeScoring` es el puntaje real del indicador FINALIDAD (ver docs/PLAN-DESARROLLO.md
 * Fase 22): puntúa desde la próxima evaluación en cuanto se guarda.
 */
export function DestinoCreditoModal({ destino, onClose }: DestinoCreditoModalProps) {
  const esEdicion = destino !== null
  const { crear, actualizar } = useDestinoCreditoMutations()
  const { data: politica } = useQuery({
    queryKey: ['politica-credito', 'vigente'],
    queryFn: () => politicaCreditoService.obtenerVigente(),
  })

  const [codigo, setCodigo] = useState(destino?.codigo ?? '')
  const [nombre, setNombre] = useState(destino?.nombre ?? '')
  const [bienSeAprecia, setBienSeAprecia] = useState(destino?.bienSeAprecia ?? false)
  const [bienSeConsume, setBienSeConsume] = useState(destino?.bienSeConsume ?? false)
  const [sirveComoGarantia, setSirveComoGarantia] = useState(destino?.sirveComoGarantia ?? false)
  const [generaGastosRecurrentes, setGeneraGastosRecurrentes] = useState(destino?.generaGastosRecurrentes ?? false)
  const [esProductivo, setEsProductivo] = useState(destino?.esProductivo ?? false)
  const [esDiscrecional, setEsDiscrecional] = useState(destino?.esDiscrecional ?? false)
  const [riesgoDeterioro, setRiesgoDeterioro] = useState(destino?.riesgoDeterioro ?? false)
  const [permiteReintegro, setPermiteReintegro] = useState(destino?.permiteReintegro ?? false)
  const [requiereGarantia, setRequiereGarantia] = useState(destino?.requiereGarantia ?? false)
  const [requiereSeguro, setRequiereSeguro] = useState(destino?.requiereSeguro ?? false)
  const [requiereEvidenciaUso, setRequiereEvidenciaUso] = useState(destino?.requiereEvidenciaUso ?? false)
  const [puntajeScoring, setPuntajeScoring] = useState(destino?.puntajeScoring.toString() ?? '0')
  const [error, setError] = useState<string | null>(null)

  const puedeConfirmar = codigo.trim() && nombre.trim() && puntajeScoring.trim() !== '' && !Number.isNaN(Number(puntajeScoring))
  const guardando = crear.isPending || actualizar.isPending

  const factorPrevisualizado = politica
    ? previsualizarFactor(
        { bienSeAprecia, bienSeConsume, sirveComoGarantia, generaGastosRecurrentes, esProductivo, esDiscrecional },
        politica,
      )
    : null

  const confirmar = () => {
    setError(null)
    const payload: DestinoCreditoPayload = {
      codigo: codigo.trim(),
      nombre: nombre.trim(),
      bienSeAprecia,
      bienSeConsume,
      sirveComoGarantia,
      generaGastosRecurrentes,
      esProductivo,
      esDiscrecional,
      riesgoDeterioro,
      permiteReintegro,
      requiereGarantia,
      requiereSeguro,
      requiereEvidenciaUso,
      puntajeScoring: Number(puntajeScoring),
    }

    if (esEdicion) {
      actualizar.mutate(
        { id: destino.id, payload },
        { onSuccess: onClose, onError: (e) => setError(getApiErrorMessage(e, 'No se pudo actualizar el destino de crédito.')) },
      )
    } else {
      crear.mutate(payload, {
        onSuccess: onClose,
        onError: (e) => setError(getApiErrorMessage(e, 'No se pudo crear el destino de crédito.')),
      })
    }
  }

  return (
    <Modal title={esEdicion ? 'Editar destino de crédito' : 'Nuevo destino de crédito'} onClose={onClose} size="lg">
      <div className="flex flex-col gap-4">
        {error && (
          <div className="rounded-md bg-red-50 px-3 py-2 text-sm text-red-700 dark:bg-red-900/30 dark:text-red-400">
            {error}
          </div>
        )}

        <div className="grid grid-cols-2 gap-3">
          <Input label="Código" value={codigo} onChange={(e) => setCodigo(e.target.value)} placeholder="p. ej. SOLAR" />
          <Input label="Nombre" value={nombre} onChange={(e) => setNombre(e.target.value)} placeholder="Adquisición de solar / terreno" />
        </div>

        <div>
          <p className="mb-2 text-xs font-semibold uppercase tracking-wide text-navy-500 dark:text-gray-400">
            Naturaleza del bien/uso — deriva el factor de capacidad
          </p>
          <div className="flex flex-wrap gap-x-6 gap-y-2 rounded-md border border-navy-100 p-3 dark:border-gray-700">
            <label className="flex items-center gap-2 text-sm text-navy-800 dark:text-gray-200">
              <input type="checkbox" checked={bienSeAprecia} onChange={(e) => setBienSeAprecia(e.target.checked)} />
              El bien se aprecia
            </label>
            <label className="flex items-center gap-2 text-sm text-navy-800 dark:text-gray-200">
              <input type="checkbox" checked={sirveComoGarantia} onChange={(e) => setSirveComoGarantia(e.target.checked)} />
              Sirve de garantía
            </label>
            <label className="flex items-center gap-2 text-sm text-navy-800 dark:text-gray-200">
              <input type="checkbox" checked={esProductivo} onChange={(e) => setEsProductivo(e.target.checked)} />
              Es productivo
            </label>
            <label className="flex items-center gap-2 text-sm text-navy-800 dark:text-gray-200">
              <input type="checkbox" checked={bienSeConsume} onChange={(e) => setBienSeConsume(e.target.checked)} />
              El bien se consume
            </label>
            <label className="flex items-center gap-2 text-sm text-navy-800 dark:text-gray-200">
              <input
                type="checkbox"
                checked={generaGastosRecurrentes}
                onChange={(e) => setGeneraGastosRecurrentes(e.target.checked)}
              />
              Genera gastos recurrentes
            </label>
            <label className="flex items-center gap-2 text-sm text-navy-800 dark:text-gray-200">
              <input type="checkbox" checked={esDiscrecional} onChange={(e) => setEsDiscrecional(e.target.checked)} />
              Es discrecional
            </label>
          </div>
          <p className="mt-2 text-xs text-navy-500 dark:text-gray-400">
            Factor de capacidad resultante:{' '}
            <span className="font-semibold text-navy-800 dark:text-gray-200">
              {factorPrevisualizado !== null ? factorPrevisualizado.toFixed(2) : '…'}
            </span>{' '}
            {politica && (
              <>
                — base {politica.factorCapacidadBase.toFixed(2)}; {fmtAjuste(politica.ajusteFactorAprecioGarantia)}{' '}
                si se aprecia y sirve de garantía; {fmtAjuste(politica.ajusteFactorProductivo)} si es productivo;{' '}
                {fmtAjuste(politica.ajusteFactorGastosRecurrentes)} si genera gastos recurrentes;{' '}
                {fmtAjuste(politica.ajusteFactorConsume)} si se consume; {fmtAjuste(politica.ajusteFactorDiscrecional)}{' '}
                si es discrecional. Acotado a [{politica.factorDestinoMinimo.toFixed(2)},{' '}
                {politica.factorDestinoMaximo.toFixed(2)}]. Estos montos se editan en Administración › Política de
                crédito. Lo calcula el servidor al guardar, esto es sólo la previsualización.
              </>
            )}
          </p>
        </div>

        <div>
          <p className="mb-2 text-xs font-semibold uppercase tracking-wide text-navy-500 dark:text-gray-400">
            Requisitos y otros atributos
          </p>
          <div className="flex flex-wrap gap-x-6 gap-y-2 rounded-md border border-navy-100 p-3 dark:border-gray-700">
            <label className="flex items-center gap-2 text-sm text-navy-800 dark:text-gray-200">
              <input type="checkbox" checked={riesgoDeterioro} onChange={(e) => setRiesgoDeterioro(e.target.checked)} />
              Riesgo de deterioro
            </label>
            <label className="flex items-center gap-2 text-sm text-navy-800 dark:text-gray-200">
              <input type="checkbox" checked={permiteReintegro} onChange={(e) => setPermiteReintegro(e.target.checked)} />
              Permite reintegro (consolidación)
            </label>
            <label className="flex items-center gap-2 text-sm text-navy-800 dark:text-gray-200">
              <input type="checkbox" checked={requiereGarantia} onChange={(e) => setRequiereGarantia(e.target.checked)} />
              Requiere garantía
            </label>
            <label className="flex items-center gap-2 text-sm text-navy-800 dark:text-gray-200">
              <input type="checkbox" checked={requiereSeguro} onChange={(e) => setRequiereSeguro(e.target.checked)} />
              Requiere seguro
            </label>
            <label className="flex items-center gap-2 text-sm text-navy-800 dark:text-gray-200">
              <input
                type="checkbox"
                checked={requiereEvidenciaUso}
                onChange={(e) => setRequiereEvidenciaUso(e.target.checked)}
              />
              Requiere evidencia de uso
            </label>
          </div>
        </div>

        <Input
          label="Puntos del indicador Finalidad"
          type="number" step="0.01" min="0"
          value={puntajeScoring}
          onChange={(e) => setPuntajeScoring(e.target.value)}
          className="w-full max-w-64"
          helperText="El puntaje real que usa el motor de scoring al evaluar una solicitud con este destino."
        />

        <div className="flex justify-end gap-2 border-t border-navy-100 pt-4 dark:border-gray-700">
          <Button variant="secondary" onClick={onClose}>
            Cancelar
          </Button>
          <Button onClick={confirmar} disabled={!puedeConfirmar || guardando}>
            {guardando ? 'Guardando…' : esEdicion ? 'Guardar cambios' : 'Crear destino'}
          </Button>
        </div>
      </div>
    </Modal>
  )
}
