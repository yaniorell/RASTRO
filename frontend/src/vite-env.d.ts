/// <reference types="vite/client" />

/** Variables de entorno disponibles en el frontend (deben empezar con VITE_). */
interface ImportMetaEnv {
  /** URL base de la API de ASP.NET Core, p. ej. http://localhost:5000 */
  readonly VITE_API_URL?: string
}

interface ImportMeta {
  readonly env: ImportMetaEnv
}
