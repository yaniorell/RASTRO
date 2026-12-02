import { apiClient } from '@/services/apiClient'
import type { Organizacion, Paginado } from '@/types/domain'
import type {
  Campana,
  CampanaInput,
  CanalDonacion,
  CanalDonacionInput,
  ListarOrganizacionesParams,
  Necesidad,
  NecesidadInput,
  Publicacion,
  PublicacionInput,
} from '../types/organizaciones.types'

/*
 * Servicio del módulo Organizaciones: única puerta hacia la API para este módulo.
 * Las páginas y componentes llaman a estas funciones; nunca a fetch ni a apiClient.
 *
 * Rutas reales del backend (Modules/Organizations/Controllers):
 * - Públicas (sin token):  /api/v1/organizations[/{id}[/publications|campaigns|donation-channels|needs]]
 * - Gestión (Bearer token, rol administradorOrganizacion):
 *   /api/v1/organizations/{organizationId}/manage/{needs|publications|campaigns|donation-channels}[/{id}]
 */

const BASE = '/api/v1/organizations'

type Opciones = { signal?: AbortSignal }

/**
 * Genera las 4 operaciones de gestión (listar, crear, actualizar, eliminar)
 * para un recurso. Los 4 controladores de gestión siguen la misma forma.
 */
function recursoDeGestion<T, TInput>(segmento: string) {
  const ruta = (idOrganizacion: number) => `${BASE}/${idOrganizacion}/manage/${segmento}`
  return {
    listar: (idOrganizacion: number, opciones?: Opciones) =>
      apiClient.get<T[]>(ruta(idOrganizacion), opciones),
    crear: (idOrganizacion: number, datos: TInput) =>
      apiClient.post<T>(ruta(idOrganizacion), datos),
    actualizar: (idOrganizacion: number, id: number, datos: TInput) =>
      apiClient.put<T>(`${ruta(idOrganizacion)}/${id}`, datos),
    eliminar: (idOrganizacion: number, id: number) =>
      apiClient.delete(`${ruta(idOrganizacion)}/${id}`),
  }
}

export type RecursoDeGestion<T, TInput> = ReturnType<typeof recursoDeGestion<T, TInput>>

export const organizacionesService = {
  /* ---------------- Público ---------------- */

  /** Organizaciones aprobadas, con búsqueda y paginación en el servidor. */
  listar: (params?: ListarOrganizacionesParams, opciones?: Opciones) =>
    apiClient.get<Paginado<Organizacion>>(BASE, { query: { ...params }, ...opciones }),

  obtener: (idOrganizacion: number, opciones?: Opciones) =>
    apiClient.get<Organizacion>(`${BASE}/${idOrganizacion}`, opciones),

  /** Solo publicaciones con estado «publicada». */
  publicaciones: (idOrganizacion: number, opciones?: Opciones) =>
    apiClient.get<Publicacion[]>(`${BASE}/${idOrganizacion}/publications`, opciones),

  /** Solo campañas activas. */
  campanas: (idOrganizacion: number, opciones?: Opciones) =>
    apiClient.get<Campana[]>(`${BASE}/${idOrganizacion}/campaigns`, opciones),

  /** Solo canales activos. */
  canalesDonacion: (idOrganizacion: number, opciones?: Opciones) =>
    apiClient.get<CanalDonacion[]>(`${BASE}/${idOrganizacion}/donation-channels`, opciones),

  /** Solo necesidades abiertas. */
  necesidades: (idOrganizacion: number, opciones?: Opciones) =>
    apiClient.get<Necesidad[]>(`${BASE}/${idOrganizacion}/needs`, opciones),

  /* ---------------- Gestión (administrador de organización) ---------------- */

  gestion: {
    necesidades: recursoDeGestion<Necesidad, NecesidadInput>('needs'),
    publicaciones: recursoDeGestion<Publicacion, PublicacionInput>('publications'),
    campanas: recursoDeGestion<Campana, CampanaInput>('campaigns'),
    canalesDonacion: recursoDeGestion<CanalDonacion, CanalDonacionInput>('donation-channels'),
  },
}
