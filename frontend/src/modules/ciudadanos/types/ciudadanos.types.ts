export interface PerfilCiudadano {
  idUsuario: number
  nombre: string
  correo: string
  fotoUrl?: string
  telefono?: string
  departamento?: string
  municipio?: string
  zonaReferencia?: string
  habilidades?: string
  disponibilidad?: string
  aceptaPoliticaPrivacidad: boolean
  perfilCompleto: boolean
  fechaActualizacionUtc?: string
}

export interface EvidenciaReporte {
  idEvidencia: number
  idReporte: number
  nombreOriginal: string
  tipoContenido: string
  tamanoBytes: number
  descripcion?: string
  fechaCargaUtc: string
}

export interface HistorialReporte {
  idHistorial: number
  estadoAnterior?: string
  estadoNuevo: string
  idOrganizacionDestino?: number
  nombreOrganizacionDestino?: string
  comentarioPublico?: string
  fechaCambioUtc: string
}

export interface ReporteCiudadanoResumen {
  idReporte: number
  codigoSeguimiento: string
  idOrganizacionAsignada?: number
  nombreOrganizacionAsignada?: string
  tipoIncidente: string
  especieObservada?: string
  cantidadEstimada: number
  departamento: string
  municipio: string
  zonaGeneral: string
  estado: string
  cantidadEvidencias: number
  fechaObservacionUtc: string
  fechaReporteUtc: string
  fechaRevisionUtc?: string
}

export interface ReporteCiudadanoDetalle extends ReporteCiudadanoResumen {
  descripcion: string
  referenciaExacta?: string
  latitud?: number
  longitud?: number
  telefonoContacto?: string
  resumenResolucionPublica?: string
  fechaCierreUtc?: string
  evidencias: EvidenciaReporte[]
  historial: HistorialReporte[]
}

export interface SolicitudParticipacion {
  idSolicitud: number
  idCiudadano: number
  nombreCiudadano?: string
  idOrganizacion: number
  nombreOrganizacion: string
  tipoReferencia: string
  idReferencia?: number
  tituloReferencia?: string
  areaInteres: string
  mensaje: string
  disponibilidad?: string
  estado: string
  respuestaOrganizacion?: string
  fechaCreacionUtc: string
  fechaRevisionUtc?: string
}
