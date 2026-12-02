/*
 * Validaciones del navegador que copian las reglas de los *Request.cs del backend.
 * Son solo para dar respuesta rápida: la API valida de nuevo y sus mensajes
 * (ProblemDetails) se muestran igual si algo se escapa.
 */

interface ReglaTexto {
  /** Con artículo: «El título», «La descripción». */
  nombre: string
  femenino?: boolean
  min: number
  max: number
}

/** Texto obligatorio con largo entre min y max (StringLength del backend). */
export function validarTexto(
  valor: string | null | undefined,
  { nombre, femenino, min, max }: ReglaTexto,
): string | undefined {
  const v = (valor ?? '').trim()
  if (!v) return `${nombre} es ${femenino ? 'obligatoria' : 'obligatorio'}.`
  if (v.length < min || v.length > max) return `${nombre} debe tener entre ${min} y ${max} caracteres.`
  return undefined
}

/** Quita las claves sin error para saber si el formulario es válido. */
export function limpiar(errores: Record<string, string | undefined>): Record<string, string> {
  return Object.fromEntries(
    Object.entries(errores).filter((e): e is [string, string] => Boolean(e[1])),
  )
}
