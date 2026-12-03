import { apiClient } from '@/services/apiClient'
import type { Paginado } from '@/types/domain'
import type {
  Animal,
  AnimalInput,
  AnularAnimalInput,
  CambiarEstadoAnimalInput,
  Especie,
  EspecieActivaInput,
  EspecieInput,
  EventoGeneralInput,
  HistorialAnimal,
  ListarAnimalesParams,
  ListarEspeciesParams,
} from '../types/animales.types'

/*
 * Servicios API del módulo Gestión de animales: única puerta hacia la API.
 * Rutas reales del backend:
 * - Especies: /api/v1/species[/{id}[/status]]
 * - Animales: /api/v1/organizations/{organizationId}/animals[/{animalId}[/void|/history|/status]]
 */

const SPECIES_BASE = '/api/v1/species'
const animalsBase = (idOrganizacion: number) => `/api/v1/organizations/${idOrganizacion}/animals`

type Opciones = { signal?: AbortSignal }

export const especiesService = {
  listar: (params?: ListarEspeciesParams, opciones?: Opciones) =>
    apiClient.get<Paginado<Especie>>(SPECIES_BASE, { query: { ...params }, ...opciones }),

  obtener: (idEspecie: number, opciones?: Opciones) =>
    apiClient.get<Especie>(`${SPECIES_BASE}/${idEspecie}`, opciones),

  crear: (datos: EspecieInput) => apiClient.post<Especie>(SPECIES_BASE, datos),

  actualizar: (idEspecie: number, datos: EspecieInput) =>
    apiClient.put<Especie>(`${SPECIES_BASE}/${idEspecie}`, datos),

  cambiarEstado: (idEspecie: number, datos: EspecieActivaInput) =>
    apiClient.post<Especie>(`${SPECIES_BASE}/${idEspecie}/status`, datos),
}

export const animalesService = {
  listar: (idOrganizacion: number, params?: ListarAnimalesParams, opciones?: Opciones) =>
    apiClient.get<Paginado<Animal>>(animalsBase(idOrganizacion), {
      query: { ...params },
      ...opciones,
    }),

  obtener: (idOrganizacion: number, idAnimal: number, opciones?: Opciones) =>
    apiClient.get<Animal>(`${animalsBase(idOrganizacion)}/${idAnimal}`, opciones),

  registrar: (idOrganizacion: number, datos: AnimalInput) =>
    apiClient.post<Animal>(animalsBase(idOrganizacion), datos),

  actualizar: (idOrganizacion: number, idAnimal: number, datos: AnimalInput) =>
    apiClient.put<Animal>(`${animalsBase(idOrganizacion)}/${idAnimal}`, datos),

  anular: (idOrganizacion: number, idAnimal: number, datos: AnularAnimalInput) =>
    apiClient.post<Animal>(`${animalsBase(idOrganizacion)}/${idAnimal}/void`, datos),

  historial: (idOrganizacion: number, idAnimal: number, opciones?: Opciones) =>
    apiClient.get<HistorialAnimal[]>(`${animalsBase(idOrganizacion)}/${idAnimal}/history`, opciones),

  registrarEvento: (idOrganizacion: number, idAnimal: number, datos: EventoGeneralInput) =>
    apiClient.post<HistorialAnimal>(
      `${animalsBase(idOrganizacion)}/${idAnimal}/history`,
      datos,
    ),

  cambiarEstado: (idOrganizacion: number, idAnimal: number, datos: CambiarEstadoAnimalInput) =>
    apiClient.post<Animal>(`${animalsBase(idOrganizacion)}/${idAnimal}/status`, datos),
}
