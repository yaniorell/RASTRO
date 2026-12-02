import { Building2, Check, ChevronsUpDown, Plus } from 'lucide-react'
import { Badge } from '@/components/ui/badge'
import {
  DropdownMenu,
  DropdownMenuContent,
  DropdownMenuItem,
  DropdownMenuLabel,
  DropdownMenuSeparator,
  DropdownMenuTrigger,
} from '@/components/ui/dropdown-menu'
import type { OrganizacionSesion } from '@/types/auth'

interface OrgSwitcherProps {
  organizations: OrganizacionSesion[]
  activeId: number
  onChange: (id: number) => void
}

/** Selector de organización activa (multi-organización preparada; hoy hay una piloto). */
export function OrgSwitcher({ organizations, activeId, onChange }: OrgSwitcherProps) {
  const active = organizations.find((o) => o.idOrganizacion === activeId)
  return (
    <DropdownMenu>
      <DropdownMenuTrigger
        className="inline-flex h-10 max-w-72 items-center gap-2.5 rounded-sm border border-border bg-surface pr-2.5 pl-2 text-left text-sm transition-colors hover:border-border-strong data-[state=open]:border-primary"
        aria-label={`Organización activa: ${active?.nombre ?? 'ninguna'}. Cambiar organización`}
      >
        <span className="inline-flex size-7 shrink-0 items-center justify-center rounded-[10px_3px_10px_3px] bg-accent-soft text-accent-text">
          <Building2 className="size-4" aria-hidden="true" />
        </span>
        <span className="min-w-0 flex-1 truncate font-medium">{active?.nombre}</span>
        <ChevronsUpDown className="size-4 shrink-0 text-muted-foreground" aria-hidden="true" />
      </DropdownMenuTrigger>
      <DropdownMenuContent align="start" className="w-72">
        <DropdownMenuLabel>Tus organizaciones</DropdownMenuLabel>
        {organizations.map((o) => (
          <DropdownMenuItem key={o.idOrganizacion} onSelect={() => onChange(o.idOrganizacion)}>
            <Building2 aria-hidden="true" />
            <span className="flex-1 truncate">{o.nombre}</span>
            {o.idOrganizacion === activeId && (
              <Check className="text-primary!" aria-label="Activa" />
            )}
          </DropdownMenuItem>
        ))}
        <DropdownMenuSeparator />
        <DropdownMenuItem disabled>
          <Plus aria-hidden="true" />
          <span className="flex-1">Registrar organización</span>
          <Badge size="sm" tone="outline">
            Próximamente
          </Badge>
        </DropdownMenuItem>
      </DropdownMenuContent>
    </DropdownMenu>
  )
}
