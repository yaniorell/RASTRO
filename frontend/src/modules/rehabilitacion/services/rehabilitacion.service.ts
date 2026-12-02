import { apiClient } from '@/services/apiClient'
import type { Paginado } from '@/types/domain'
import type {
  DestinoFinal,
  NuevoDestinoFinal,
  NuevoProcesoRehabilitacion,
  NuevoUsuarioPermiso,
  ProcesoRehabilitacion,
  UsuarioPermiso,
} from '../types/rehabilitacion.types'

export const rehabilitacionService = {
  listarProcesos: (params?: { pagina?: number; busqueda?: string }) =>
    apiClient.get<Paginado<ProcesoRehabilitacion>>(
      '/api/rehabilitacion/procesos',
      { query: params },
    ),

  crearProceso: (datos: NuevoProcesoRehabilitacion) =>
    apiClient.post<ProcesoRehabilitacion>(
      '/api/rehabilitacion/procesos',
      datos,
    ),

  listarDestinos: (params?: { pagina?: number }) =>
    apiClient.get<Paginado<DestinoFinal>>(
      '/api/rehabilitacion/destinos',
      { query: params },
    ),

  crearDestino: (datos: NuevoDestinoFinal) =>
    apiClient.post<DestinoFinal>(
      '/api/rehabilitacion/destinos',
      datos,
    ),

  listarUsuarios: (params?: { pagina?: number; busqueda?: string }) =>
    apiClient.get<Paginado<UsuarioPermiso>>(
      '/api/rehabilitacion/usuarios',
      { query: params },
    ),

  crearUsuario: (datos: NuevoUsuarioPermiso) =>
    apiClient.post<UsuarioPermiso>(
      '/api/rehabilitacion/usuarios',
      datos,
    ),
}
