/*
 * Tipos del módulo Organizaciones. Reflejan los DTOs del backend
 * (backend/src/Rastro.API/Modules/Organizations/DTOs/), que son la fuente de verdad.
 * Los valores de estados y tipos van en español (ver ContractValues.cs).
 * `Organizacion` y `Paginado<T>` son compartidos y viven en src/types/domain.ts.
 */

/* ------------------------------------------------------------------------ */
/* Valores del contrato (ContractValues.cs)                                 */
/* ------------------------------------------------------------------------ */

export type EstadoPublicacion = 'borrador' | 'publicada'
export type TipoCampana = 'concientizacion' | 'recoleccion'
export type EstadoCampana = 'borrador' | 'activa' | 'finalizada'
export type TipoCanalDonacion = 'cuenta' | 'enlace' | 'qr'
export type Prioridad = 'alta' | 'media' | 'baja'
export type EstadoNecesidad = 'abierta' | 'cubierta'

/* ------------------------------------------------------------------------ */
/* Respuestas (…Dto)                                                        */
/* ------------------------------------------------------------------------ */

/** PublicacionDto */
export interface Publicacion {
  idPublicacion: number
  idOrganizacion: number
  idUsuario: number
  titulo: string
  contenido: string
  /** Texto libre (máx. 30 caracteres), p. ej. «noticia», «rescate». */
  tipo: string
  imagen: string | null
  /** ISO 8601. Un borrador no tiene fecha: llega null. */
  fechaPublicacion: string | null
  estado: EstadoPublicacion
}

/** CampanaDto. Las fechas son DateOnly: llegan como 'YYYY-MM-DD'. */
export interface Campana {
  idCampana: number
  idOrganizacion: number
  titulo: string
  descripcion: string
  tipo: TipoCampana
  fechaInicio: string
  fechaFin: string | null
  estado: EstadoCampana
}

/** CanalDonacionDto */
export interface CanalDonacion {
  idCanal: number
  idOrganizacion: number
  tipo: TipoCanalDonacion
  detalle: string
  activo: boolean
}

/** NecesidadDto */
export interface Necesidad {
  idNecesidad: number
  idOrganizacion: number
  descripcion: string
  prioridad: Prioridad
  estado: EstadoNecesidad
}

/* ------------------------------------------------------------------------ */
/* Cuerpos de POST / PUT (…Request.cs)                                      */
/* Los campos opcionales, si no se envían, toman el valor por defecto al     */
/* crear y se conservan al editar.                                          */
/* ------------------------------------------------------------------------ */

/** PublicacionRequest */
export interface PublicacionInput {
  titulo: string
  contenido: string
  tipo: string
  imagen?: string | null
  estado?: EstadoPublicacion
}

/** CampanaRequest */
export interface CampanaInput {
  titulo: string
  descripcion: string
  tipo: TipoCampana
  fechaInicio: string
  fechaFin?: string | null
  estado?: EstadoCampana
}

/** CanalDonacionRequest */
export interface CanalDonacionInput {
  tipo: TipoCanalDonacion
  detalle: string
  activo?: boolean
}

/** NecesidadRequest. `estado` solo se usa al editar (al crear siempre queda abierta). */
export interface NecesidadInput {
  descripcion: string
  prioridad: Prioridad
  estado?: EstadoNecesidad
}

/* ------------------------------------------------------------------------ */
/* Consultas                                                                */
/* ------------------------------------------------------------------------ */

/** Query de GET /api/v1/organizations (PaginationQuery del backend). */
export interface ListarOrganizacionesParams {
  search?: string
  pagina?: number
  tamanoPagina?: number
}
