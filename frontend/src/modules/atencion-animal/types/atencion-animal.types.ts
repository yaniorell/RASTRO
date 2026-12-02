/*
 * Tipos del módulo Atención y cuidado animal.
 * ⚠ PROVISIONALES: el integrante del módulo los completa según sus tablas de SQL Server
 * (convención: clave id<Tabla>, columnas camelCase, idOrganizacion en tablas internas).
 */

export interface RegistroVeterinario {
  idRegistro: number
  idOrganizacion: number
  idAnimal: number
  idUsuario: number
  diagnostico: string
  fecha: string
}
