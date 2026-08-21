import { create } from 'zustand'
import { persist } from 'zustand/middleware'
import type { SesionAuth, UsuarioAutenticado } from '../types/auth'

interface AuthState {
  token: string | null
  expiraEn: string | null
  usuario: UsuarioAutenticado | null
  iniciarSesion: (sesion: SesionAuth) => void
  cerrarSesion: () => void
  /** Sesión vigente: hay token y no venció (comparado en el momento de la llamada, no reactivo). */
  sesionVigente: () => boolean
}

export const useAuthStore = create<AuthState>()(
  persist(
    (set, get) => ({
      token: null,
      expiraEn: null,
      usuario: null,

      iniciarSesion: (sesion) =>
        set({ token: sesion.token, expiraEn: sesion.expiraEn, usuario: sesion.usuario }),

      cerrarSesion: () => set({ token: null, expiraEn: null, usuario: null }),

      sesionVigente: () => {
        const { token, expiraEn } = get()
        if (!token || !expiraEn) return false
        return new Date(expiraEn).getTime() > Date.now()
      },
    }),
    { name: 'sigec-auth-v1' },
  ),
)
