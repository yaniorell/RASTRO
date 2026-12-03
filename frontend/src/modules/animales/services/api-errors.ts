import { ApiError } from '@/services/apiClient'

interface ProblemDetailsBody {
  title?: string
  detail?: string
  errors?: Record<string, string[]>
}

/** Mensaje para mostrar al usuario a partir de un error de API o red. */
export function mensajeDeError(error: unknown): string {
  if (error instanceof ApiError) return error.message
  if (error instanceof TypeError) {
    return 'No se pudo conectar con la API. Revisa que el backend esté en marcha y la URL de VITE_API_URL.'
  }
  return 'Ocurrió un error inesperado. Vuelve a intentarlo.'
}

/**
 * Errores por campo de un 400 de validación (ProblemDetails.errors).
 * Normaliza claves como "FechaIngreso" o "$.fechaIngreso" a camelCase.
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

export function esErrorDeAcceso(error: unknown): boolean {
  return error instanceof ApiError && (error.status === 401 || error.status === 403)
}

export function esNoAutorizado(error: unknown): boolean {
  return error instanceof ApiError && error.status === 401
}

export function esCancelacion(error: unknown): boolean {
  return error instanceof DOMException && error.name === 'AbortError'
}
