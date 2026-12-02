import { ApiError } from '@/services/apiClient'

/*
 * Lectura de los errores de la API (ProblemDetails, RFC 7807).
 *
 * apiClient ya lanza un ApiError cuyo `message` es el `detail` (o el `title`)
 * del ProblemDetails. Los errores de validación traen además un diccionario
 * `errors` { campo: [mensajes] } que aquí convertimos a { campo: mensaje }.
 */

interface ProblemDetailsBody {
  title?: string
  detail?: string
  errors?: Record<string, string[]>
}

/** Mensaje para mostrar al usuario a partir de cualquier error. */
export function mensajeDeError(error: unknown): string {
  if (error instanceof ApiError) return error.message
  // fetch lanza TypeError cuando no llega a conectar (API apagada, CORS…).
  if (error instanceof TypeError) {
    return 'No se pudo conectar con la API. Revisa que el backend esté en marcha y la URL de VITE_API_URL.'
  }
  return 'Ocurrió un error inesperado. Vuelve a intentarlo.'
}

/**
 * Errores por campo de un 400 de validación. Las claves llegan como
 * "Titulo", "titulo" o "$.fechaInicio"; se normalizan a camelCase ("fechaInicio").
 */
export function erroresDeCampo(error: unknown): Record<string, string> {
  if (!(error instanceof ApiError) || error.status !== 400) return {}
  const errors = (error.body as ProblemDetailsBody | undefined)?.errors
  if (!errors) return {}

  const resultado: Record<string, string> = {}
  for (const [clave, mensajes] of Object.entries(errors)) {
    const campo = clave.replace(/^\$\./, '')
    const normalizado = campo.charAt(0).toLowerCase() + campo.slice(1)
    if (mensajes[0]) resultado[normalizado] = mensajes[0]
  }
  return resultado
}

/** true si la API rechazó la llamada por falta de sesión o de permisos. */
export function esErrorDeAcceso(error: unknown): boolean {
  return error instanceof ApiError && (error.status === 401 || error.status === 403)
}

/** true solo si la API respondió 401: no hay sesión (o el token no es válido). */
export function esNoAutorizado(error: unknown): boolean {
  return error instanceof ApiError && error.status === 401
}

/** true si el error viene de cancelar la petición (al salir de la página). */
export function esCancelacion(error: unknown): boolean {
  return error instanceof DOMException && error.name === 'AbortError'
}
