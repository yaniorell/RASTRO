import { TooltipProvider } from '@/components/ui/tooltip'
import { Toaster } from '@/components/ui/notification'
import { AppRouter } from '@/routes/AppRouter'

/**
 * Raíz de la app: solo proveedores globales + router.
 * No agregues lógica de módulos aquí; usa module.config.tsx (ver CONTRIBUTING.md).
 */
export default function App() {
  return (
    <TooltipProvider delayDuration={300}>
      <AppRouter />
      <Toaster />
    </TooltipProvider>
  )
}
