import type { ComponentProps } from 'react'
import { cn } from '@/utils/cn'
import { fieldControlClasses } from './styles'

export function Textarea({ className, rows = 4, ...props }: ComponentProps<'textarea'>) {
  return (
    <textarea
      rows={rows}
      data-slot="textarea"
      className={cn(fieldControlClasses, 'min-h-24 resize-y py-2.5 leading-relaxed', className)}
      {...props}
    />
  )
}
