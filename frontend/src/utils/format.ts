/**
 * Formato dominicano, centralizado.
 *
 * La norma de interfaz (ver docs/TAREA4-Diseno-Prototipo.md §3.3) exige que
 * moneda, porcentajes y fechas se vean igual en todo el sistema. Tenerlo en un
 * solo módulo es lo que garantiza que "RD$ 292,985.00" no aparezca en otra
 * pantalla como "RD$292985".
 */

/** Moneda dominicana con separador de miles y 2 decimales siempre. */
export function formatearMoneda(valor: number, conSimbolo = true): string {
  const numero = valor.toLocaleString('es-DO', {
    minimumFractionDigits: 2,
    maximumFractionDigits: 2,
  })
  return conSimbolo ? `RD$ ${numero}` : numero
}

/** Porcentaje con 2 decimales. `4.06` → "4.06%". */
export function formatearPorcentaje(valor: number, decimales = 2): string {
  return `${valor.toFixed(decimales)}%`
}

/** Fecha corta dominicana: 08/08/2026. */
export function formatearFecha(iso: string): string {
  return new Date(iso).toLocaleDateString('es-DO', {
    day: '2-digit',
    month: '2-digit',
    year: 'numeric',
  })
}

/** Fecha con hora, para sellos de auditoría: 08/08/2026 09:14. */
export function formatearFechaHora(iso: string): string {
  const fecha = new Date(iso)
  return `${formatearFecha(iso)} ${fecha.toLocaleTimeString('es-DO', {
    hour: '2-digit',
    minute: '2-digit',
    hour12: false,
  })}`
}

/** Cédula dominicana con guiones: 00112345678 → 001-1234567-8. */
export function formatearCedula(numero: string): string {
  const limpio = numero.replace(/\D/g, '')
  if (limpio.length !== 11) return numero
  return `${limpio.slice(0, 3)}-${limpio.slice(3, 10)}-${limpio.slice(10)}`
}
