import { apiClient } from '@/services/apiClient'
import type { Paginado } from '@/types/domain'
import type { Liberacion } from '../types/rehabilitacion.types'

/*
 * Servicio del módulo Rehabilitación, seguridad e integración: única puerta hacia la API para este módulo.
 * Rutas provisionales; ajústalas al controlador real de ASP.NET Core.
 */
export const rehabilitacionService = {
  listar: (params?: { pagina?: number; busqueda?: string }) =>
    apiClient.get<Paginado<Liberacion>>('/api/liberaciones', { query: params }),

  obtener: (id: number) => apiClient.get<Liberacion>(`/api/liberaciones/${id}`),
}
