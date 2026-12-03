import { apiClient } from '@/services/apiClient'
import { getSession } from '@/services/auth/session'
import type { Paginado } from '@/types/domain'
import type {
  EvidenciaReporte,
  PerfilCiudadano,
  ReporteCiudadanoDetalle,
  ReporteCiudadanoResumen,
  SolicitudParticipacion,
} from '../types/ciudadanos.types'

const base = '/api/v1/citizens/me'

export const ciudadanosService = {
  obtenerPerfil: () => apiClient.get<PerfilCiudadano>(`${base}/profile`),

  actualizarPerfil: (body: Partial<PerfilCiudadano>) =>
    apiClient.put<PerfilCiudadano>(`${base}/profile`, body),

  listarReportes: (params?: { pagina?: number; tamanoPagina?: number; estado?: string; busqueda?: string }) =>
    apiClient.get<Paginado<ReporteCiudadanoResumen>>(`${base}/reports`, { query: params }),

  obtenerReporte: (idReporte: number) =>
    apiClient.get<ReporteCiudadanoDetalle>(`${base}/reports/${idReporte}`),

  crearReporte: (body: Record<string, unknown>) =>
    apiClient.post<ReporteCiudadanoDetalle>(`${base}/reports`, body),

  subirEvidencia: async (idReporte: number, file: File, caption?: string) => {
    const session = getSession()
    const form = new FormData()
    form.append('file', file)
    if (caption) form.append('caption', caption)

    const baseUrl = (import.meta.env.VITE_API_URL ?? 'http://localhost:5000').replace(/\/$/, '')
    const response = await fetch(`${baseUrl}${base}/reports/${idReporte}/evidences`, {
      method: 'POST',
      headers: session?.accessToken ? { Authorization: `Bearer ${session.accessToken}` } : {},
      body: form,
    })

    if (!response.ok) throw new Error(await response.text())
    return (await response.json()) as EvidenciaReporte
  },

  listarParticipaciones: (params?: { pagina?: number; tamanoPagina?: number; estado?: string }) =>
    apiClient.get<Paginado<SolicitudParticipacion>>(`${base}/participations`, { query: params }),

  crearParticipacion: (body: Record<string, unknown>) =>
    apiClient.post<SolicitudParticipacion>(`${base}/participations`, body),
}
