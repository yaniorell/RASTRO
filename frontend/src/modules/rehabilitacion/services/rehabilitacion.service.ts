import { apiClient } from '@/services/apiClient'
import { getSession } from '@/services/auth/session'
import type { Paginado } from '@/types/domain'
import type {
  DestinoFinal,
  NuevoDestinoFinal,
  NuevoProcesoRehabilitacion,
  ProcesoRehabilitacion,
} from '../types/rehabilitacion.types'

function getOrganizationPath() {
  const organizationId = getSession()?.usuario.idOrganizacion
  if (organizationId === null || organizationId === undefined) {
    throw new Error('Selecciona una organización activa para consultar Rehabilitación.')
  }

  return `/api/v1/organizations/${organizationId}/rehabilitation`
}

export const rehabilitacionService = {
  listarProcesos: (params?: { pagina?: number; busqueda?: string }) => {
    const path = getOrganizationPath()
    return apiClient.get<Paginado<ProcesoRehabilitacion>>(`${path}/processes`, {
      query: { pagina: params?.pagina, search: params?.busqueda },
    })
  },

  crearProceso: (datos: NuevoProcesoRehabilitacion) =>
    apiClient.post<ProcesoRehabilitacion>(`${getOrganizationPath()}/processes`, datos),

  listarDestinos: (params?: { pagina?: number }) => {
    const path = getOrganizationPath()
    return apiClient.get<Paginado<DestinoFinal>>(`${path}/destinations`, {
      query: { pagina: params?.pagina },
    })
  },

  crearDestino: (datos: NuevoDestinoFinal) =>
    apiClient.post<DestinoFinal>(`${getOrganizationPath()}/destinations`, datos),
}
