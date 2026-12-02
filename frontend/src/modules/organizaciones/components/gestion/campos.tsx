import { Field } from '@/components/ui/field'
import { Select, SelectContent, SelectItem, SelectTrigger, SelectValue } from '@/components/ui/select'

interface CampoSelectProps<K extends string> {
  label: string
  value: K | undefined
  onChange: (value: K) => void
  opciones: { value: K; label: string }[]
  error?: string
  hint?: string
  required?: boolean
  placeholder?: string
}

/** Select dentro de Field (forma de función, como pide DESIGN_SYSTEM.md). */
export function CampoSelect<K extends string>({
  label,
  value,
  onChange,
  opciones,
  error,
  hint,
  required,
  placeholder = 'Elige una opción',
}: CampoSelectProps<K>) {
  return (
    <Field label={label} error={error} hint={hint} required={required}>
      {(control) => (
        <Select value={value} onValueChange={(v) => onChange(v as K)}>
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
