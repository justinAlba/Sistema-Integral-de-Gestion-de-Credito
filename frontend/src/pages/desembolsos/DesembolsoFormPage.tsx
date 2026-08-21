import { useEffect } from 'react'
import { useNavigate, useParams } from 'react-router'

/**
 * El desembolso ya no es un formulario aparte (Fase 12): las etapas 8-9 del flujo real
 * (garantía y desembolso) viven en el detalle de la solicitud. Esta ruta sólo redirige —
 * se conserva para no romper enlaces existentes hacia `/desembolsos/:id`.
 */
export function DesembolsoFormPage() {
  const { id } = useParams<{ id: string }>()
  const navigate = useNavigate()

  useEffect(() => {
    if (id) navigate(`/solicitudes/${id}`, { replace: true })
  }, [id, navigate])

  return null
}
