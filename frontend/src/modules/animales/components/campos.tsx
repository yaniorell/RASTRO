import { Field } from '@/components/ui/field'
import {
  Select,
  SelectContent,
  SelectItem,
  SelectTrigger,
  SelectValue,
} from '@/components/ui/select'

interface CampoSelectProps<K extends string> {
  label: string
  value: K | undefined
  onChange: (value: K) => void
  opciones: { value: K; label: string }[]
  error?: string
  hint?: string
  required?: boolean
  placeholder?: string
  disabled?: boolean
}

/** Select dentro de Field siguiendo las reglas de accesibilidad de DESIGN_SYSTEM.md. */
export function CampoSelect<K extends string>({
  label,
  value,
  onChange,
  opciones,
  error,
  hint,
  required,
  placeholder = 'Elige una opción',
  disabled,
}: CampoSelectProps<K>) {
  return (
    <Field label={label} error={error} hint={hint} required={required}>
      {(control) => (
        <Select value={value} onValueChange={(v) => onChange(v as K)} disabled={disabled}>
          <SelectTrigger {...control}>
            <SelectValue placeholder={placeholder} />
          </SelectTrigger>
          <SelectContent>
            {opciones.map((o) => (
              <SelectItem key={o.value} value={o.value}>
                {o.label}
              </SelectItem>
            ))}
          </SelectContent>
        </Select>
      )}
    </Field>
  )
}
