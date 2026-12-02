import { apiClient } from '@/services/apiClient'
import type { Paginado } from '@/types/domain'
import type { RegistroVeterinario } from '../types/atencion-animal.types'

/*
 * Servicio del módulo Atención y cuidado animal: única puerta hacia la API para este módulo.
 * Rutas provisionales; ajústalas al controlador real de ASP.NET Core.
 */
export const atencionAnimalService = {
  listar: (params?: { pagina?: number; busqueda?: string }) =>
    apiClient.get<Paginado<RegistroVeterinario>>('/api/registros-veterinarios', { query: params }),

  obtener: (id: number) => apiClient.get<RegistroVeterinario>(`/api/registros-veterinarios/${id}`),
}
