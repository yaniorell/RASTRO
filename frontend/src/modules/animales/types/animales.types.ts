/*
 * Tipos del módulo Gestión de animales.
 * ⚠ PROVISIONALES: el integrante del módulo los completa según sus tablas de SQL Server
 * (convención: clave id<Tabla>, columnas camelCase, idOrganizacion en tablas internas).
 */

export interface Animal {
  idAnimal: number
  idOrganizacion: number
  idEspecie: number
  nombre?: string
  fechaIngreso: string
  estado: string
}
