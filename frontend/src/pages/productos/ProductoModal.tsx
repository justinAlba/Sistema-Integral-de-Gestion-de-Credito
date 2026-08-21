import { useState } from 'react'
import { Modal, Button, Input } from '../../components/ui'
import { getApiErrorMessage } from '../../services/apiError'
import { useProductoMutations } from '../../hooks/useProductos'
import type { ProductoApi, ProductoPayload } from '../../services/productosService'

interface ProductoModalProps {
  producto: ProductoApi | null
  onClose: () => void
}

/**
 * Alta y edición de Producto de crédito (ver docs/PLAN-Productos-Cargos-Roles.md). La
 * predefinición de cargos/seguros se administra aparte (ProductoCargosSegurosModal) — este modal
 * es sólo los datos propios del producto: límites, tasa por defecto y mora por defecto.
 */
export function ProductoModal({ producto, onClose }: ProductoModalProps) {
  const esEdicion = producto !== null
  const { crear, actualizar } = useProductoMutations()

  const [codigo, setCodigo] = useState(producto?.codigo ?? '')
  const [nombre, setNombre] = useState(producto?.nombre ?? '')
  const [montoMinimo, setMontoMinimo] = useState(producto?.montoMinimo.toString() ?? '')
  const [montoMaximo, setMontoMaximo] = useState(producto?.montoMaximo.toString() ?? '')
  const [plazoMinimoMeses, setPlazoMinimoMeses] = useState(producto?.plazoMinimoMeses.toString() ?? '')
  const [plazoMaximoMeses, setPlazoMaximoMeses] = useState(producto?.plazoMaximoMeses.toString() ?? '')
  const [tasaAnualDefecto, setTasaAnualDefecto] = useState(producto?.tasaAnualDefecto.toString() ?? '')
  const [tasaMoratoriaDefecto, setTasaMoratoriaDefecto] = useState(producto?.tasaMoratoriaDefecto.toString() ?? '')
  const [exigeGarantia, setExigeGarantia] = useState(producto?.exigeGarantia ?? false)
  const [admiteInicial, setAdmiteInicial] = useState(producto?.admiteInicial ?? false)
  const [puntajeScoring, setPuntajeScoring] = useState(producto?.puntajeScoring.toString() ?? '4')
  const [error, setError] = useState<string | null>(null)

  const numeros = [montoMinimo, montoMaximo, plazoMinimoMeses, plazoMaximoMeses, tasaAnualDefecto, tasaMoratoriaDefecto, puntajeScoring]
  const puedeConfirmar =
    codigo.trim() && nombre.trim() && numeros.every((n) => n.trim() !== '' && !Number.isNaN(Number(n)))

  const guardando = crear.isPending || actualizar.isPending

  const confirmar = () => {
    setError(null)
    const payload: ProductoPayload = {
      codigo: codigo.trim(),
      nombre: nombre.trim(),
      montoMinimo: Number(montoMinimo),
      montoMaximo: Number(montoMaximo),
      plazoMinimoMeses: Number(plazoMinimoMeses),
      plazoMaximoMeses: Number(plazoMaximoMeses),
      tasaAnualDefecto: Number(tasaAnualDefecto),
      tasaMoratoriaDefecto: Number(tasaMoratoriaDefecto),
      exigeGarantia,
      admiteInicial,
      puntajeScoring: Number(puntajeScoring),
    }

    if (esEdicion) {
      actualizar.mutate(
        { id: producto.id, payload },
        { onSuccess: onClose, onError: (e) => setError(getApiErrorMessage(e, 'No se pudo actualizar el producto.')) },
      )
    } else {
      crear.mutate(payload, {
        onSuccess: onClose,
        onError: (e) => setError(getApiErrorMessage(e, 'No se pudo crear el producto.')),
      })
    }
  }

  return (
    <Modal title={esEdicion ? 'Editar producto de crédito' : 'Nuevo producto de crédito'} onClose={onClose} size="lg">
      <div className="flex flex-col gap-4">
        {error && (
          <div className="rounded-md bg-red-50 px-3 py-2 text-sm text-red-700 dark:bg-red-900/30 dark:text-red-400">
            {error}
          </div>
        )}

        <div className="grid grid-cols-2 gap-3">
          <Input label="Código" value={codigo} onChange={(e) => setCodigo(e.target.value)} placeholder="p. ej. CONSUMO" />
          <Input label="Nombre" value={nombre} onChange={(e) => setNombre(e.target.value)} placeholder="Préstamo de consumo" />
        </div>

        <div className="grid grid-cols-2 gap-3">
          <Input label="Monto mínimo (RD$)" type="number" min="0" value={montoMinimo} onChange={(e) => setMontoMinimo(e.target.value)} />
          <Input label="Monto máximo (RD$)" type="number" min="0" value={montoMaximo} onChange={(e) => setMontoMaximo(e.target.value)} />
        </div>

        <div className="grid grid-cols-2 gap-3">
          <Input label="Plazo mínimo (meses)" type="number" min="1" value={plazoMinimoMeses} onChange={(e) => setPlazoMinimoMeses(e.target.value)} />
          <Input label="Plazo máximo (meses)" type="number" min="1" value={plazoMaximoMeses} onChange={(e) => setPlazoMaximoMeses(e.target.value)} />
        </div>

        <div className="grid grid-cols-2 gap-3">
          <Input
            label="Tasa de interés anual por defecto (%)"
            type="number" step="0.01" min="0" max="100"
            value={tasaAnualDefecto}
            onChange={(e) => setTasaAnualDefecto(e.target.value)}
          />
          <Input
            label="Tasa moratoria anual por defecto (%)"
            type="number" step="0.01" min="0" max="100"
            value={tasaMoratoriaDefecto}
            onChange={(e) => setTasaMoratoriaDefecto(e.target.value)}
            helperText="Precarga la mora al armar una condición sobre este producto."
          />
        </div>

        <Input
          label="Puntos del indicador de scoring (Tipo de producto)"
          type="number" step="0.01" min="0"
          value={puntajeScoring}
          onChange={(e) => setPuntajeScoring(e.target.value)}
          className="w-full max-w-64"
        />

        <div className="flex flex-wrap gap-6 rounded-md border border-navy-100 p-3 dark:border-gray-700">
          <label className="flex items-center gap-2 text-sm text-navy-800 dark:text-gray-200">
            <input type="checkbox" checked={exigeGarantia} onChange={(e) => setExigeGarantia(e.target.checked)} />
            Exige garantía
          </label>
          <label className="flex items-center gap-2 text-sm text-navy-800 dark:text-gray-200">
            <input type="checkbox" checked={admiteInicial} onChange={(e) => setAdmiteInicial(e.target.checked)} />
            Admite inicial
          </label>
        </div>

        <div className="flex justify-end gap-2 border-t border-navy-100 pt-4 dark:border-gray-700">
          <Button variant="secondary" onClick={onClose}>
            Cancelar
          </Button>
          <Button onClick={confirmar} disabled={!puedeConfirmar || guardando}>
            {guardando ? 'Guardando…' : esEdicion ? 'Guardar cambios' : 'Crear producto'}
          </Button>
        </div>
      </div>
    </Modal>
  )
}
