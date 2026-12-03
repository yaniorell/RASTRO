/*
 * Contratos TypeScript del módulo Gestión de animales.
 * Reflejan exactamente las respuestas JSON (camelCase español) del backend Animals.
 */

export type SexoAnimal = 'macho' | 'hembra' | 'desconocido'

export type EstadoGeneralAnimal =
  | 'bajo_gestion'
  | 'en_rehabilitacion'
  | 'liberado'
  | 'trasladado'
  | 'permanente'
  | 'fallecido'

export type TipoEventoAnimal = 'status_change' | 'general_event'

/* ---------------- Especies ---------------- */

export interface Especie {
  idEspecie: number
  nombreComun: string
  nombreCientifico: string | null
  activo: boolean
  fechaCreacion: string
  fechaActualizacion: string | null
}

export interface EspecieInput {
  nombreComun: string
  nombreCientifico?: string | null
}

export interface EspecieActivaInput {
  activo: boolean
}

export interface ListarEspeciesParams {
  search?: string
  activo?: boolean
  pagina?: number
  tamanoPagina?: number
}

/* ---------------- Animales ---------------- */

export interface Animal {
  idAnimal: number
  idOrganizacion: number
  idEspecie: number | null
  nombreEspecie: string | null
  nombreCientifico: string | null
  codigoInterno: string | null
  nombre: string | null
  sexo: SexoAnimal
  edadAproximada: string | null
  /** DateOnly en formato YYYY-MM-DD */
  fechaIngreso: string
  origenIngreso: string | null
  descripcionRescate: string | null
  estadoGeneral: EstadoGeneralAnimal
  anulado: boolean
  motivoAnulacion: string | null
  fechaAnulacion: string | null
  idUsuarioAnulacion: number | null
  nombreUsuarioAnulacion: string | null
  fechaCreacion: string
  fechaActualizacion: string | null
}

export interface AnimalInput {
  idEspecie?: number | null
  codigoInterno?: string | null
  nombre?: string | null
  sexo: SexoAnimal
  edadAproximada?: string | null
  /** DateOnly en formato YYYY-MM-DD */
  fechaIngreso: string
  origenIngreso?: string | null
  descripcionRescate?: string | null
}

export interface AnularAnimalInput {
  motivo: string
}

export interface ListarAnimalesParams {
  search?: string
  idEspecie?: number
  estadoGeneral?: EstadoGeneralAnimal
  incluirAnulados?: boolean
  pagina?: number
  tamanoPagina?: number
}

/* ---------------- Historial y estado ---------------- */

export interface HistorialAnimal {
  idHistorial: number
  idAnimal: number
  tipoEvento: TipoEventoAnimal
  estadoAnterior: EstadoGeneralAnimal | null
  estadoNuevo: EstadoGeneralAnimal | null
  descripcion: string
  fechaEvento: string
  idUsuario: number
  nombreUsuario: string | null
  fechaCreacion: string
}

export interface EventoGeneralInput {
  descripcion: string
}

export interface CambiarEstadoAnimalInput {
  estadoNuevo: EstadoGeneralAnimal
  descripcion: string
}
