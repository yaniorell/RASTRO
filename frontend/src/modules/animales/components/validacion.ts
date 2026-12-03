import type {
  AnimalInput,
  CambiarEstadoAnimalInput,
  EspecieInput,
  EstadoGeneralAnimal,
} from '../types/animales.types'

/** Fecha actual en formato YYYY-MM-DD según la hora local del navegador. */
export function fechaHoyIso(): string {
  const ahora = new Date()
  const y = ahora.getFullYear()
  const m = String(ahora.getMonth() + 1).padStart(2, '0')
  const d = String(ahora.getDate()).padStart(2, '0')
  return `${y}-${m}-${d}`
}

export function limpiar(
  errores: Record<string, string | undefined>,
): Record<string, string> {
  return Object.fromEntries(
    Object.entries(errores).filter((e): e is [string, string] => Boolean(e[1])),
  )
}

function validarOpcionalMax(
  valor: string | null | undefined,
  nombre: string,
  max: number,
): string | undefined {
  const v = (valor ?? '').trim()
  if (v.length > max) return `${nombre} no puede superar los ${max} caracteres.`
  return undefined
}

export function validarAnimalInput(valor: AnimalInput): Record<string, string> {
  const fecha = (valor.fechaIngreso ?? '').trim()
  let errorFecha: string | undefined
  if (!fecha) {
    errorFecha = 'La fecha de ingreso es obligatoria.'
  } else if (!/^\d{4}-\d{2}-\d{2}$/.test(fecha)) {
    errorFecha = 'Ingresa una fecha válida.'
  } else if (fecha > fechaHoyIso()) {
    errorFecha = 'La fecha de ingreso no puede ser futura.'
  }

  return limpiar({
    codigoInterno: validarOpcionalMax(valor.codigoInterno, 'El código interno', 50),
    nombre: validarOpcionalMax(valor.nombre, 'El nombre', 100),
    sexo: valor.sexo ? undefined : 'El sexo es obligatorio.',
    edadAproximada: validarOpcionalMax(valor.edadAproximada, 'La edad aproximada', 50),
    fechaIngreso: errorFecha,
    origenIngreso: validarOpcionalMax(valor.origenIngreso, 'La procedencia del ingreso', 200),
    descripcionRescate: validarOpcionalMax(
      valor.descripcionRescate,
      'La descripción del rescate',
      4000,
    ),
  })
}

export function validarMotivoAnulacion(motivo: string): Record<string, string> {
  const v = motivo.trim()
  if (!v) return { motivo: 'El motivo de anulación es obligatorio.' }
  if (v.length < 5 || v.length > 500) {
    return { motivo: 'El motivo debe tener entre 5 y 500 caracteres.' }
  }
  return {}
}

export function validarDescripcionHistorial(descripcion: string): string | undefined {
  const v = descripcion.trim()
  if (!v) return 'La descripción es obligatoria.'
  if (v.length < 3 || v.length > 1000) {
    return 'La descripción debe tener entre 3 y 1000 caracteres.'
  }
  return undefined
}

export function validarEventoGeneral(descripcion: string): Record<string, string> {
  return limpiar({
    descripcion: validarDescripcionHistorial(descripcion),
  })
}

export function validarCambioEstado(
  valor: Partial<CambiarEstadoAnimalInput>,
  estadoActual: EstadoGeneralAnimal,
): Record<string, string> {
  let errorEstado: string | undefined
  if (!valor.estadoNuevo) {
    errorEstado = 'Selecciona el nuevo estado.'
  } else if (valor.estadoNuevo === estadoActual) {
    errorEstado = 'El nuevo estado debe ser diferente al estado actual.'
  }

  return limpiar({
    estadoNuevo: errorEstado,
    descripcion: validarDescripcionHistorial(valor.descripcion ?? ''),
  })
}

export function validarEspecieInput(valor: EspecieInput): Record<string, string> {
  const comun = valor.nombreComun.trim()
  let errorComun: string | undefined
  if (!comun) {
    errorComun = 'El nombre común es obligatorio.'
  } else if (comun.length < 2 || comun.length > 150) {
    errorComun = 'El nombre común debe tener entre 2 y 150 caracteres.'
  }

  return limpiar({
    nombreComun: errorComun,
    nombreCientifico: validarOpcionalMax(
      valor.nombreCientifico,
      'El nombre científico',
      200,
    ),
  })
}
