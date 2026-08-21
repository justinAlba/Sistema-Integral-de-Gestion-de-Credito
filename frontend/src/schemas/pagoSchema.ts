import { z } from 'zod'
import { MetodoPago } from '../services/prestamosService'

export const registrarPagoSchema = z.object({
  monto: z.coerce.number().positive('El monto debe ser mayor a cero'),
  metodoPago: z.coerce.number().pipe(z.nativeEnum(MetodoPago)),
  referencia: z
    .string()
    .max(50)
    .optional()
    .transform((value) => (value ? value : null)),
})

export type RegistrarPagoInput = z.input<typeof registrarPagoSchema>
export type RegistrarPagoValues = z.output<typeof registrarPagoSchema>
