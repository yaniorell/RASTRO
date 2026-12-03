import type { EstadoRevision, Rol } from './domain'

export interface OrganizacionSesion {
  idOrganizacion: number
  nombre: string
  estadoRevision: EstadoRevision
  rol: Rol
}

export interface UsuarioSesion {
  idUsuario: number
  nombre: string
  correo: string
  fotoUrl: string | null
  rol: Rol
  idOrganizacion: number | null
  rolesGlobales: Rol[]
  organizaciones: OrganizacionSesion[]
}

export interface Sesion {
  accessToken: string
  expiresAtUtc: string
  usuario: UsuarioSesion
}

export interface LoginRequest {
  correo: string
  password: string
  idOrganizacion: number | null
}

export interface RegisterRequest {
  nombre: string
  correo: string
  password: string
}

export interface LoginResponse extends Sesion {
  tokenType: string
}
