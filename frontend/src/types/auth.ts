export interface UsuarioAutenticado {
  id: string
  nombreUsuario: string
  nombres: string
  apellidos: string
  email: string
  roles: string[]
}

export interface SesionAuth {
  token: string
  expiraEn: string
  usuario: UsuarioAutenticado
}
