import { Link } from 'react-router-dom'
import { Button } from '@/components/ui/button'
import { FootprintTrail } from '@/components/shared/footprint-trail'

export default function NotFoundPage() {
  return (
    <main className="relative flex min-h-dvh flex-col items-center justify-center overflow-hidden px-6 text-center">
      <FootprintTrail
        className="absolute inset-0 text-leaf/30"
        steps={10}
        curve={[
          [-5, 90],
          [25, 70],
          [40, 55],
          [48, 50],
        ]}
      />
      <p className="relative font-display text-display font-extrabold text-primary">404</p>
      <h1 className="relative mt-4 font-display text-h3 font-bold">Aquí se pierde el rastro</h1>
      <p className="relative mt-2 max-w-sm text-muted-foreground">
        La página que buscas no existe o cambió de dirección.
      </p>
      <div className="relative mt-6 flex gap-3">
        <Button asChild>
          <Link to="/">Ir al inicio</Link>
        </Button>
        <Button asChild variant="outline">
          <Link to="/dashboard">Ir al panel</Link>
        </Button>
      </div>
    </main>
  )
}
