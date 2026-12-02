/*
 * Tipos de dominio compartidos entre módulos.
 * Reflejan las tablas de SQL Server (BD PlataformaFauna). Nombres en camelCase,
 * igual que las columnas, para que el JSON de la API encaje sin mapeos.
 * Cada módulo define SUS tipos propios en modules/<modulo>/types/.
 */

/** Rol del usuario (tabla compartida Usuario). */
export type Rol =
  | 'administradorPlataforma'
  | 'administradorOrganizacion'
  | 'veterinario'
  | 'cuidador'
  | 'ciudadano'

export const ROL_LABEL: Record<Rol, string> = {
  administradorPlataforma: 'Administrador de plataforma',
  administradorOrganizacion: 'Administrador de organización',
  veterinario: 'Veterinario',
  cuidador: 'Cuidador',
  ciudadano: 'Ciudadano',
}

export type EstadoRevision = 'pendiente' | 'aprobada' | 'rechazada'

export interface Organizacion {
  idOrganizacion: number
  nombre: string
  descripcion?: string
  direccion?: string
  telefono?: string
  correo: string
  logoUrl?: string
  estadoRevision: EstadoRevision
  fechaRegistro: string // ISO 8601
}

export interface Usuario {
  idUsuario: number
  nombre: string
  correo: string
  rol: Rol
  idOrganizacion?: number
  fotoUrl?: string
}

/** Respuesta paginada estándar de la API. */
export interface Paginado<T> {
  items: T[]
  total: number
  pagina: number
  tamanoPagina: number
}
