import { apiClient } from '@/services/apiClient'
import type { EstadoRevision, Organizacion, Paginado } from '@/types/domain'
import type { Campana, CanalDonacion, Necesidad, Publicacion } from '../types/organizaciones.types'

/*
 * Servicio del módulo Organizaciones: única puerta hacia la API para este módulo.
 * Los componentes llaman a estas funciones; nunca a fetch ni a apiClient directamente.
 *
 * Las rutas asumen el controlador OrganizacionesController de ASP.NET Core
 * (ajústalas cuando el backend las defina).
 */

export const organizacionesService = {
  listar: (params?: { pagina?: number; estadoRevision?: EstadoRevision; busqueda?: string }) =>
    apiClient.get<Paginado<Organizacion>>('/api/organizaciones', { query: params }),

  obtener: (idOrganizacion: number) =>
    apiClient.get<Organizacion>(`/api/organizaciones/${idOrganizacion}`),

  crear: (datos: Omit<Organizacion, 'idOrganizacion' | 'estadoRevision' | 'fechaRegistro'>) =>
    apiClient.post<Organizacion>('/api/organizaciones', datos),

  actualizar: (idOrganizacion: number, datos: Partial<Organizacion>) =>
    apiClient.put<Organizacion>(`/api/organizaciones/${idOrganizacion}`, datos),

  /** Aprobar o rechazar (solo administrador de plataforma). */
  cambiarEstadoRevision: (idOrganizacion: number, estadoRevision: EstadoRevision) =>
    apiClient.put<void>(`/api/organizaciones/${idOrganizacion}/estado-revision`, { estadoRevision }),

  publicaciones: (idOrganizacion: number) =>
    apiClient.get<Publicacion[]>(`/api/organizaciones/${idOrganizacion}/publicaciones`),

  campanas: (idOrganizacion: number) =>
    apiClient.get<Campana[]>(`/api/organizaciones/${idOrganizacion}/campanas`),

  canalesDonacion: (idOrganizacion: number) =>
    apiClient.get<CanalDonacion[]>(`/api/organizaciones/${idOrganizacion}/canales-donacion`),

  necesidades: (idOrganizacion: number) =>
    apiClient.get<Necesidad[]>(`/api/organizaciones/${idOrganizacion}/necesidades`),
}
