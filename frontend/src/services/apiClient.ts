/*
 * Cliente HTTP único para la API de ASP.NET Core.
 *
 * Reglas:
 * - Los componentes NUNCA llaman a fetch directamente: usan las funciones del
 *   servicio de su módulo (modules/<modulo>/services/), que a su vez usan este cliente.
 * - La URL base sale de VITE_API_URL (archivo .env.local, ver .env.example).
 */

import { clearSession, getSession } from '@/services/auth/session'

const BASE_URL = (import.meta.env.VITE_API_URL ?? 'http://localhost:5000').replace(/\/$/, '')

/** Error de la API con el código HTTP y el cuerpo devuelto (ProblemDetails de ASP.NET). */
export class ApiError extends Error {
  readonly status: number
  readonly body: unknown

  constructor(status: number, message: string, body: unknown) {
    super(message)
    this.name = 'ApiError'
    this.status = status
    this.body = body
  }
}

type Query = Record<string, string | number | boolean | undefined | null>

interface RequestOptions {
  query?: Query
  body?: unknown
  signal?: AbortSignal
  skipAuth?: boolean
}

function buildUrl(path: string, query?: Query) {
  const url = new URL(`${BASE_URL}${path.startsWith('/') ? path : `/${path}`}`)
  if (query) {
    for (const [k, v] of Object.entries(query)) {
      if (v !== undefined && v !== null && v !== '') url.searchParams.set(k, String(v))
    }
  }
  return url
}

function getAuthToken(session = getSession()): string | null {
  return session?.accessToken ?? null
}

function handleUnauthorized() {
  clearSession()
  if (window.location.pathname !== '/login') {
    window.location.assign('/login')
  }
}

async function request<T>(
  method: string,
  path: string,
  { query, body, signal, skipAuth }: RequestOptions = {},
): Promise<T> {
  const headers: Record<string, string> = { Accept: 'application/json' }
  if (body !== undefined) headers['Content-Type'] = 'application/json'
  const session = skipAuth ? null : getSession()
  const token = getAuthToken(session)
  if (token) headers.Authorization = `Bearer ${token}`
  if (session?.usuario.idOrganizacion) {
    headers['X-Organization-Id'] = String(session.usuario.idOrganizacion)
  }

  const res = await fetch(buildUrl(path, query), {
    method,
    headers,
    body: body !== undefined ? JSON.stringify(body) : undefined,
    signal,
  })

  const text = await res.text()
  let data: unknown
  if (text) {
    try {
      data = JSON.parse(text)
    } catch {
      data = text
    }
  }

  if (!res.ok) {
    if (res.status === 401) handleUnauthorized()
    const detail =
      (data as { title?: string; detail?: string } | undefined)?.detail ??
      (data as { title?: string } | undefined)?.title ??
      `La API respondió ${res.status}`
    throw new ApiError(res.status, detail, data)
  }
  return data as T
}

export const apiClient = {
  get: <T>(path: string, options?: Omit<RequestOptions, 'body'>) => request<T>('GET', path, options),
  post: <T>(path: string, body?: unknown, options?: RequestOptions) =>
    request<T>('POST', path, { ...options, body }),
  put: <T>(path: string, body?: unknown, options?: RequestOptions) =>
    request<T>('PUT', path, { ...options, body }),
  delete: <T = void>(path: string, options?: Omit<RequestOptions, 'body'>) =>
    request<T>('DELETE', path, options),
}
