import { apiClient } from '@/services/apiClient'
import type { Paginado } from '@/types/domain'
import type {
  DestinoFinal,
  Liberacion,
  ProcesoRehabilitacion,
  UsuarioPermiso,
} from '../types/rehabilitacion.types'

export const rehabilitacionDemoData: ProcesoRehabilitacion[] = [
  {
    idProceso: 101,
    idAnimal: 12,
    nombreAnimal: 'Kuntur',
    especie: 'Cóndor andino',
    estado: 'Preparación para liberación',
    estadoProceso: 'Activo',
    fechaIngreso: '2026-08-14',
    responsable: 'Dra. Carla Méndez',
    progreso: 88,
    proximaRevision: '2026-12-05',
    observacion: 'Continúa con pruebas de vuelo y autonomía.',
  },
  {
    idProceso: 102,
    idAnimal: 18,
    nombreAnimal: 'Luna',
    especie: 'Puma',
    estado: 'En rehabilitación',
    estadoProceso: 'Activo',
    fechaIngreso: '2026-09-02',
    responsable: 'Dr. Martín Rojas',
    progreso: 64,
    proximaRevision: '2026-12-07',
    observacion: 'Evolución positiva en movilidad y alimentación.',
  },
  {
    idProceso: 103,
    idAnimal: 21,
    nombreAnimal: 'Suri',
    especie: 'Ñandú',
    estado: 'En evaluación',
    estadoProceso: 'Activo',
    fechaIngreso: '2026-11-18',
    responsable: 'Lic. Ana Flores',
    progreso: 28,
    proximaRevision: '2026-12-04',
    observacion: 'Pendiente completar evaluación de comportamiento.',
  },
]

export const destinosDemoData: DestinoFinal[] = [
  {
    idDestino: 1,
    idAnimal: 7,
    nombreAnimal: 'Rayito',
    tipo: 'Liberación',
    fecha: '2026-10-28',
    destino: 'Área protegida - zona norte',
    responsable: 'Dra. Carla Méndez',
    observacion: 'Liberación autorizada después de observación final.',
  },
  {
    idDestino: 2,
    idAnimal: 10,
    nombreAnimal: 'Mara',
    tipo: 'Traslado',
    fecha: '2026-11-12',
    destino: 'Centro especializado Santa Cruz',
    responsable: 'Lic. Ana Flores',
    observacion: 'Traslado por disponibilidad de recinto especializado.',
  },
]

export const usuariosDemoData: UsuarioPermiso[] = [
  {
    idUsuario: 1,
    nombre: 'Carla Méndez',
    correo: 'carla.mendez@rastro.org',
    organizacion: 'Refugio Piloto',
    rol: 'Veterinario',
    activo: true,
  },
  {
    idUsuario: 2,
    nombre: 'Martín Rojas',
    correo: 'martin.rojas@rastro.org',
    organizacion: 'Refugio Piloto',
    rol: 'Cuidador',
    activo: true,
  },
  {
    idUsuario: 3,
    nombre: 'Ana Justiniano',
    correo: 'ana.justiniano@rastro.org',
    organizacion: 'Plataforma RASTRO',
    rol: 'Administrador de plataforma',
    activo: true,
  },
]

/*
 * Servicio del módulo Rehabilitación, seguridad e integración: única puerta hacia la API para este módulo.
 * Rutas provisionales; ajústalas al controlador real de ASP.NET Core.
 */
export const rehabilitacionService = {
  listar: (params?: { pagina?: number; busqueda?: string }) =>
    apiClient.get<Paginado<Liberacion>>('/api/liberaciones', { query: params }),

  obtener: (id: number) => apiClient.get<Liberacion>(`/api/liberaciones/${id}`),

  listarProcesosDemo: () => rehabilitacionDemoData,
  listarDestinosDemo: () => destinosDemoData,
  listarUsuariosDemo: () => usuariosDemoData,
}
