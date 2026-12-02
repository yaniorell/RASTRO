/*
 * Tipos del módulo Rehabilitación, seguridad e integración.
 * ⚠ PROVISIONALES: el integrante del módulo los completa según sus tablas de SQL Server
 * (convención: clave id<Tabla>, columnas camelCase, idOrganizacion en tablas internas).
 */

export type EstadoRehabilitacion =
  | 'En evaluación'
  | 'En rehabilitación'
  | 'Preparación para liberación'
  | 'En observación'

export type EstadoProceso = 'Activo' | 'Completado' | 'Trasladado'

export type TipoDestino = 'Liberación' | 'Traslado' | 'Cuidado permanente'

export interface Liberacion {
  idLiberacion: number
  idOrganizacion: number
  idAnimal: number
  fecha: string
  /** Zona general; las coordenadas exactas son privadas. */
  zonaGeneral: string
}

export interface ProcesoRehabilitacion {
  idProceso: number
  idAnimal: number
  nombreAnimal: string
  especie: string
  estado: EstadoRehabilitacion
  estadoProceso: EstadoProceso
  fechaIngreso: string
  responsable: string
  progreso: number
  proximaRevision: string
  observacion: string
}

export type NuevoProcesoRehabilitacion = Omit<ProcesoRehabilitacion, 'idProceso'>

export interface DestinoFinal {
  idDestino: number
  idAnimal: number
  nombreAnimal: string
  tipo: TipoDestino
  fecha: string
  destino: string
  responsable: string
  observacion: string
}

export type NuevoDestinoFinal = Omit<DestinoFinal, 'idDestino'>

export interface UsuarioPermiso {
  idUsuario: number
  nombre: string
  correo: string
  organizacion: string
  rol: 'Administrador de plataforma' | 'Administrador de organización' | 'Veterinario' | 'Cuidador'
  activo: boolean
}

export type NuevoUsuarioPermiso = Omit<UsuarioPermiso, 'idUsuario'>
