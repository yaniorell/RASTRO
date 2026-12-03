import { useState, type FormEvent } from 'react'
import { Link, Navigate, useNavigate } from 'react-router-dom'
import { UserPlus } from 'lucide-react'
import { Logo } from '@/components/shared/logo'
import { Button } from '@/components/ui/button'
import { Card, CardContent, CardDescription, CardHeader, CardTitle } from '@/components/ui/card'
import { Field } from '@/components/ui/field'
import { Input } from '@/components/ui/input'
import { ApiError } from '@/services/apiClient'
import { authService } from '@/services/auth/auth.service'
import { getSession } from '@/services/auth/session'

export default function RegisterPage() {
  const navigate = useNavigate()
  const [nombre, setNombre] = useState('')
  const [correo, setCorreo] = useState('')
  const [password, setPassword] = useState('')
  const [confirmacion, setConfirmacion] = useState('')
  const [error, setError] = useState<string | null>(null)
  const [enviando, setEnviando] = useState(false)

  if (getSession()) return <Navigate to="/dashboard" replace />

  async function handleSubmit(event: FormEvent<HTMLFormElement>) {
    event.preventDefault()
    setError(null)

    if (password !== confirmacion) {
      setError('Las contraseñas no coinciden.')
      return
    }

    setEnviando(true)
    try {
      await authService.register({ nombre: nombre.trim(), correo: correo.trim(), password })
      navigate('/dashboard', { replace: true })
    } catch (exception) {
      setError(
        exception instanceof ApiError
          ? exception.message
          : exception instanceof Error
            ? exception.message
            : 'No se pudo crear la cuenta. Inténtalo nuevamente.',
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
            <CardTitle>Crear cuenta</CardTitle>
            <CardDescription>
              Regístrate para crear una cuenta ciudadana de RASTRO.
            </CardDescription>
          </CardHeader>
          <CardContent>
            <form onSubmit={handleSubmit} className="grid gap-5">
              <Field label="Nombre completo" required>
                <Input
                  name="nombre"
                  autoComplete="name"
                  minLength={2}
                  maxLength={150}
                  value={nombre}
                  onChange={(event) => setNombre(event.target.value)}
                  required
                />
              </Field>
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
              <Field label="Contraseña" hint="Debe tener al menos 8 caracteres." required>
                <Input
                  type="password"
                  name="password"
                  autoComplete="new-password"
                  minLength={8}
                  maxLength={100}
                  value={password}
                  onChange={(event) => setPassword(event.target.value)}
                  required
                />
              </Field>
              <Field label="Confirmar contraseña" required>
                <Input
                  type="password"
                  name="confirmacion"
                  autoComplete="new-password"
                  minLength={8}
                  maxLength={100}
                  value={confirmacion}
                  onChange={(event) => setConfirmacion(event.target.value)}
                  required
                />
              </Field>

              {error && (
                <p className="rounded-md border border-danger/30 bg-danger-soft p-3 text-sm text-danger" role="alert">
                  {error}
                </p>
              )}

              <Button type="submit" loading={enviando}>
                <UserPlus aria-hidden="true" />
                Crear cuenta ciudadana
              </Button>
              <p className="text-center text-sm text-muted-foreground">
                ¿Ya tienes cuenta?{' '}
                <Link to="/login" className="font-medium text-primary underline-offset-4 hover:underline">
                  Inicia sesión
                </Link>
              </p>
            </form>
          </CardContent>
        </Card>
      </div>
    </main>
  )
}
