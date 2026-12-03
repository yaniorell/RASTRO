import { useState, type FormEvent } from 'react'
import { Link, Navigate, useLocation, useNavigate } from 'react-router-dom'
import { LogIn } from 'lucide-react'
import { Logo } from '@/components/shared/logo'
import { Button } from '@/components/ui/button'
import { Card, CardContent, CardDescription, CardHeader, CardTitle } from '@/components/ui/card'
import { Field } from '@/components/ui/field'
import { Input } from '@/components/ui/input'
import { ApiError } from '@/services/apiClient'
import { authService } from '@/services/auth/auth.service'
import { getSession } from '@/services/auth/session'

export default function LoginPage() {
  const navigate = useNavigate()
  const location = useLocation()
  const [correo, setCorreo] = useState('')
  const [password, setPassword] = useState('')
  const [idOrganizacion, setIdOrganizacion] = useState('')
  const [error, setError] = useState<string | null>(null)
  const [enviando, setEnviando] = useState(false)

  if (getSession()) return <Navigate to="/dashboard" replace />

  async function handleSubmit(event: FormEvent<HTMLFormElement>) {
    event.preventDefault()
    setError(null)
    setEnviando(true)

    const parsedOrganizationId = idOrganizacion.trim() ? Number(idOrganizacion) : null
    if (
      parsedOrganizationId !== null &&
      (!Number.isSafeInteger(parsedOrganizationId) || parsedOrganizationId < 1)
    ) {
      setError('El ID de organización debe ser un número entero positivo.')
      setEnviando(false)
      return
    }

    try {
      await authService.login({
        correo: correo.trim(),
        password,
        idOrganizacion: parsedOrganizationId,
      })

      const state = location.state as { from?: { pathname?: unknown } } | null
      const returnPath = state?.from?.pathname
      const destination =
        typeof returnPath === 'string' && returnPath.startsWith('/') && !returnPath.startsWith('//')
          ? returnPath
          : '/dashboard'
      navigate(destination, { replace: true })
    } catch (exception) {
      setError(
        exception instanceof ApiError
          ? exception.message
          : exception instanceof Error
            ? exception.message
            : 'No se pudo iniciar sesión. Inténtalo nuevamente.',
      )
    } finally {
      setEnviando(false)
    }
  }

  return (
    <main className="flex min-h-dvh items-center justify-center bg-background px-4 py-10">
      <div className="w-full max-w-md">
        <Link to="/" className="mb-8 inline-flex rounded-sm" aria-label="RASTRO, ir al inicio">
          <Logo />
        </Link>

        <Card>
          <CardHeader>
            <CardTitle>Iniciar sesión</CardTitle>
            <CardDescription>Accede al panel de gestión de RASTRO.</CardDescription>
          </CardHeader>
          <CardContent>
            <form onSubmit={handleSubmit} className="grid gap-5">
              <Field label="Correo electrónico" required>
                <Input
                  type="email"
                  name="correo"
                  autoComplete="email"
                  maxLength={150}
                  value={correo}
                  onChange={(event) => setCorreo(event.target.value)}
                  required
                />
              </Field>
              <Field label="Contraseña" required>
                <Input
                  type="password"
                  name="password"
                  autoComplete="current-password"
                  maxLength={100}
                  value={password}
                  onChange={(event) => setPassword(event.target.value)}
                  required
                />
              </Field>
              <Field
                label="ID de organización (opcional)"
                hint="Si tienes acceso a varias organizaciones, indica cuál activar."
              >
                <Input
                  type="number"
                  name="idOrganizacion"
                  min={1}
                  step={1}
                  inputMode="numeric"
                  value={idOrganizacion}
                  onChange={(event) => setIdOrganizacion(event.target.value)}
                />
              </Field>

              {error && (
                <p className="rounded-md border border-danger/30 bg-danger-soft p-3 text-sm text-danger" role="alert">
                  {error}
                </p>
              )}

              <Button type="submit" loading={enviando}>
                <LogIn aria-hidden="true" />
                Entrar
              </Button>
              <p className="text-center text-sm text-muted-foreground">
                ¿Aún no tienes cuenta?{' '}
                <Link to="/register" className="font-medium text-primary underline-offset-4 hover:underline">
                  Regístrate
                </Link>
              </p>
            </form>
          </CardContent>
        </Card>
      </div>
    </main>
  )
}
