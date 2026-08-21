import { create } from 'zustand'

/**
 * Store de ejemplo con Zustand. Sirve como plantilla del patrón a seguir
 * para los stores reales del dominio (créditos, clientes, etc.).
 */
interface UiState {
  isSidebarOpen: boolean
  toggleSidebar: () => void
}

export const useUiStore = create<UiState>((set) => ({
  isSidebarOpen: false,
  toggleSidebar: () =>
    set((state) => ({ isSidebarOpen: !state.isSidebarOpen })),
}))
