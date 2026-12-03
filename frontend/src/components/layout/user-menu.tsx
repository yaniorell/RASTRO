import { Link } from 'react-router-dom'
import { ChevronDown, Globe, LogOut, Settings, UserRound } from 'lucide-react'
import { Avatar } from '@/components/ui/avatar'
import { Badge } from '@/components/ui/badge'
import {
  DropdownMenu,
  DropdownMenuContent,
  DropdownMenuItem,
  DropdownMenuLabel,
  DropdownMenuSeparator,
  DropdownMenuTrigger,
} from '@/components/ui/dropdown-menu'
import { ROL_LABEL } from '@/types/domain'
import type { UsuarioSesion } from '@/types/auth'

function Soon() {
  return (
    <Badge size="sm" tone="outline" className="ml-auto">
      Próximamente
    </Badge>
  )
}

export function UserMenu({ user, onLogout }: { user: UsuarioSesion; onLogout: () => void }) {
  return (
    <DropdownMenu>
      <DropdownMenuTrigger
        className="inline-flex h-10 items-center gap-2 rounded-sm pr-1.5 pl-1 transition-colors hover:bg-muted data-[state=open]:bg-muted"
        aria-label={`Menú de usuario: ${user.nombre}`}
      >
        <Avatar name={user.nombre} src={user.fotoUrl ?? undefined} size="sm" />
        <span className="hidden max-w-36 truncate text-sm font-medium xl:inline">{user.nombre}</span>
        <ChevronDown className="hidden size-4 text-muted-foreground xl:inline" aria-hidden="true" />
      </DropdownMenuTrigger>
      <DropdownMenuContent className="w-64">
        <DropdownMenuLabel className="flex items-center gap-3 px-2.5 py-2">
          <Avatar name={user.nombre} src={user.fotoUrl ?? undefined} />
          <span className="flex min-w-0 flex-col">
            <span className="truncate text-sm font-semibold text-foreground">{user.nombre}</span>
            <span className="truncate text-xs">{ROL_LABEL[user.rol]}</span>
          </span>
        </DropdownMenuLabel>
        <DropdownMenuSeparator />
        <DropdownMenuItem disabled>
          <UserRound aria-hidden="true" />
          Mi perfil
          <Soon />
        </DropdownMenuItem>
        <DropdownMenuItem disabled>
          <Settings aria-hidden="true" />
          Preferencias
          <Soon />
        </DropdownMenuItem>
        <DropdownMenuItem asChild>
          <Link to="/">
            <Globe aria-hidden="true" />
            Ver sitio público
          </Link>
        </DropdownMenuItem>
        <DropdownMenuSeparator />
        <DropdownMenuItem onSelect={onLogout} tone="danger">
          <LogOut aria-hidden="true" />
          Cerrar sesión
        </DropdownMenuItem>
      </DropdownMenuContent>
    </DropdownMenu>
  )
}
