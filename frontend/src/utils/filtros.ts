/** Arma el `Record` vacío inicial de `valores` de `FiltrosAvanzados` a partir de los códigos de
 * campo — evita repetir el objeto a mano en cada página que usa ese componente. Vive fuera de
 * `components/ui/FiltrosAvanzados.tsx` para que ese archivo sólo exporte el componente (fast
 * refresh de Vite lo exige). */
export function valoresFiltrosVacios(camposIds: string[]): Record<string, string> {
  return Object.fromEntries(camposIds.map((c) => [c, '']))
}
