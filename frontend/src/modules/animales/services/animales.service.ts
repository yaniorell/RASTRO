import { apiClient } from '@/services/apiClient'
import type { Paginado } from '@/types/domain'
import type { Animal } from '../types/animales.types'

/*
 * Servicio del módulo Gestión de animales: única puerta hacia la API para este módulo.
 * Rutas provisionales; ajústalas al controlador real de ASP.NET Core.
 */
export const animalesService = {
  listar: (params?: { pagina?: number; busqueda?: string }) =>
    apiClient.get<Paginado<Animal>>('/api/animales', { query: params }),

  obtener: (id: number) => apiClient.get<Animal>(`/api/animales/${id}`),
}
