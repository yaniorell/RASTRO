import type { ModuleDefinition } from '@/types/module'

/*
 * Descubrimiento automático de módulos.
 * Vite busca en tiempo de compilación todos los archivos que cumplan el patrón
 * y los importa. Para registrar un módulo basta con crear
 * src/modules/<modulo>/module.config.tsx con un `export default` del tipo
 * ModuleDefinition. No se edita este archivo.
 */
const found = import.meta.glob<{ default: ModuleDefinition }>('../modules/*/module.config.tsx', {
  eager: true,
})

export const modules: ModuleDefinition[] = Object.values(found)
  .map((m) => m.default)
  .sort((a, b) => a.order - b.order)

export function findModuleByPath(pathname: string): ModuleDefinition | undefined {
  return modules.find((m) => pathname === m.basePath || pathname.startsWith(`${m.basePath}/`))
}
