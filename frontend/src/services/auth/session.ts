import { ROL_LABEL, type EstadoRevision, type Rol } from '@/types/domain'
import type { LoginResponse, OrganizacionSesion, Sesion, UsuarioSesion } from '@/types/auth'

const SESSION_STORAGE_KEY = 'rastro:session'

function isRecord(value: unknown): value is Record<string, unknown> {
  return typeof value === 'object' && value !== null
}

function isRole(value: unknown): value is Rol {
  return typeof value === 'string' && Object.prototype.hasOwnProperty.call(ROL_LABEL, value)
}

function isReviewStatus(value: unknown): value is EstadoRevision {
  return value === 'pendiente' || value === 'aprobada' || value === 'rechazada'
}

function isOrganization(value: unknown): value is OrganizacionSesion {
  return (
    isRecord(value) &&
    typeof value.idOrganizacion === 'number' &&
    Number.isInteger(value.idOrganizacion) &&
    value.idOrganizacion > 0 &&
    typeof value.nombre === 'string' &&
    isReviewStatus(value.estadoRevision) &&
    isRole(value.rol)
  )
}

function isUser(value: unknown): value is UsuarioSesion {
  return (
    isRecord(value) &&
    typeof value.idUsuario === 'number' &&
    Number.isInteger(value.idUsuario) &&
    typeof value.nombre === 'string' &&
    typeof value.correo === 'string' &&
    (typeof value.fotoUrl === 'string' || value.fotoUrl === null) &&
    isRole(value.rol) &&
    (value.idOrganizacion === null ||
      (typeof value.idOrganizacion === 'number' &&
        Number.isInteger(value.idOrganizacion) &&
        value.idOrganizacion > 0)) &&
    Array.isArray(value.rolesGlobales) &&
    value.rolesGlobales.every(isRole) &&
    Array.isArray(value.organizaciones) &&
    value.organizaciones.every(isOrganization)
  )
}

function isSession(value: unknown): value is Sesion {
  if (
    !isRecord(value) ||
    typeof value.accessToken !== 'string' ||
    value.accessToken.length === 0 ||
    typeof value.expiresAtUtc !== 'string' ||
    !isUser(value.usuario)
  ) {
    return false
  }

  const expiresAt = Date.parse(value.expiresAtUtc)
  return Number.isFinite(expiresAt) && expiresAt > Date.now()
}

export function getSession(): Sesion | null {
  const stored = window.localStorage.getItem(SESSION_STORAGE_KEY)
  if (!stored) return null

  let parsed: unknown
  try {
    parsed = JSON.parse(stored)
  } catch {
    clearSession()
    return null
  }

  if (!isSession(parsed)) {
    clearSession()
    return null
  }

  return parsed
}

export function saveSession(response: LoginResponse): Sesion {
  const session: Sesion = {
    accessToken: response.accessToken,
    expiresAtUtc: response.expiresAtUtc,
    usuario: response.usuario,
  }

  if (!isSession(session)) {
    throw new Error('La API devolvió una sesión incompleta o vencida.')
  }

  window.localStorage.setItem(SESSION_STORAGE_KEY, JSON.stringify(session))
  return session
}

export function clearSession(): void {
  window.localStorage.removeItem(SESSION_STORAGE_KEY)
}

export function updateActiveOrganization(session: Sesion, organizationId: number): Sesion {
  const organization = session.usuario.organizaciones.find(
    (item) => item.idOrganizacion === organizationId,
  )
  if (!organization) {
    throw new Error('La organización seleccionada no pertenece a esta sesión.')
  }

  const isPlatformAdmin = session.usuario.rolesGlobales.includes('administradorPlataforma')
  const updated: Sesion = {
    ...session,
    usuario: {
      ...session.usuario,
      idOrganizacion: organizationId,
      rol: isPlatformAdmin ? 'administradorPlataforma' : organization.rol,
    },
  }

  window.localStorage.setItem(SESSION_STORAGE_KEY, JSON.stringify(updated))
  return updated
}
