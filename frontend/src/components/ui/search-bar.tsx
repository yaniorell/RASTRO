import { useId, type ComponentProps } from 'react'
import { Search, X } from 'lucide-react'
import { cn } from '@/utils/cn'
import { fieldControlClasses } from './styles'

interface SearchBarProps extends Omit<ComponentProps<'input'>, 'onChange' | 'value'> {
  value: string
  onChange: (value: string) => void
  /** Etiqueta accesible (no visible). */
  label?: string
  /** Atajo de teclado que se muestra como pista, p. ej. "/". */
  shortcutHint?: string
}

export function SearchBar({
  value,
  onChange,
  label = 'Buscar',
  placeholder = 'Buscar…',
  shortcutHint,
  className,
  ...props
}: SearchBarProps) {
  const id = useId()
  return (
    <div role="search" className={cn('relative w-full', className)}>
      <label htmlFor={id} className="sr-only">
        {label}
      </label>
      <Search
        className="pointer-events-none absolute top-1/2 left-3 size-4 -translate-y-1/2 text-muted-foreground"
        aria-hidden="true"
      />
      <input
        id={id}
        type="search"
        value={value}
        onChange={(e) => onChange(e.target.value)}
        placeholder={placeholder}
        className={cn(
          fieldControlClasses,
          'h-10 pr-10 pl-9 [&::-webkit-search-cancel-button]:hidden',
        )}
        {...props}
      />
      {value ? (
        <button
          type="button"
          onClick={() => onChange('')}
          className="absolute top-1/2 right-2 inline-flex size-6 -translate-y-1/2 items-center justify-center rounded-xs text-muted-foreground hover:bg-muted hover:text-foreground"
          aria-label="Limpiar búsqueda"
        >
          <X className="size-3.5" aria-hidden="true" />
        </button>
      ) : (
        shortcutHint && (
          <kbd className="pointer-events-none absolute top-1/2 right-2.5 -translate-y-1/2 rounded-xs border border-border bg-muted px-1.5 py-0.5 font-sans text-[0.6875rem] text-muted-foreground">
            {shortcutHint}
          </kbd>
        )
      )}
    </div>
  )
}
