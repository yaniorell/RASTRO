/*
 * Tipos del módulo Ciudadanos y participación.
 * ⚠ PROVISIONALES: el integrante del módulo los completa según sus tablas de SQL Server
 * (convención: clave id<Tabla>, columnas camelCase, idOrganizacion en tablas internas).
 */

export interface ReporteCiudadano {
  idReporte: number
  idOrganizacion: number
  idUsuario: number
  descripcion: string
  /** Solo zona general: la ubicación exacta es privada. */
  zonaGeneral: string
  estado: 'recibido' | 'en revision' | 'atendido' | 'descartado'
  fechaReporte: string
}
