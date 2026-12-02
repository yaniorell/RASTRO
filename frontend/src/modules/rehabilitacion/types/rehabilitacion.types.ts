/*
 * Tipos del módulo Rehabilitación, seguridad e integración.
 * ⚠ PROVISIONALES: el integrante del módulo los completa según sus tablas de SQL Server
 * (convención: clave id<Tabla>, columnas camelCase, idOrganizacion en tablas internas).
 */

export interface Liberacion {
  idLiberacion: number
  idOrganizacion: number
  idAnimal: number
  fecha: string
  /** Zona general; las coordenadas exactas son privadas. */
  zonaGeneral: string
}
