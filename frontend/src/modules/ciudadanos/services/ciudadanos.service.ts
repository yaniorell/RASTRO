import { apiClient } from '@/services/apiClient'
import type { Paginado } from '@/types/domain'
import type { ReporteCiudadano } from '../types/ciudadanos.types'

/*
 * Servicio del módulo Ciudadanos y participación: única puerta hacia la API para este módulo.
 * Rutas provisionales; ajústalas al controlador real de ASP.NET Core.
 */
export const ciudadanosService = {
  listar: (params?: { pagina?: number; busqueda?: string }) =>
    apiClient.get<Paginado<ReporteCiudadano>>('/api/reportes', { query: params }),

  obtener: (id: number) => apiClient.get<ReporteCiudadano>(`/api/reportes/${id}`),
}
