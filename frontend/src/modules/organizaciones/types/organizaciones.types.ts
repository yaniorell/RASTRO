/*
 * Tipos del módulo Organizaciones. Reflejan las tablas de SQL Server
 * (columnas en camelCase, igual que el JSON que devuelve la API).
 * `Organizacion` es compartida por varios módulos y vive en src/types/domain.ts.
 */

export type EstadoPublicacion = 'borrador' | 'publicada'

export interface Publicacion {
  idPublicacion: number
  idOrganizacion: number
  idUsuario: number
  titulo: string
  contenido: string
  tipo: string
  imagen?: string
  fechaPublicacion: string // ISO 8601
  estado: EstadoPublicacion
}

export type TipoCampana = 'concientizacion' | 'recoleccion'

export interface Campana {
  idCampana: number
  idOrganizacion: number
  titulo: string
  descripcion: string
  tipo: TipoCampana
  fechaInicio: string
  fechaFin?: string
  estado: string
}

export type TipoCanalDonacion = 'cuenta' | 'enlace' | 'qr'

export interface CanalDonacion {
  idCanal: number
  idOrganizacion: number
  tipo: TipoCanalDonacion
  detalle: string
  activo: boolean
}

export type Prioridad = 'alta' | 'media' | 'baja'

export interface Necesidad {
  idNecesidad: number
  idOrganizacion: number
  descripcion: string
  prioridad: Prioridad
  estado: string
}
