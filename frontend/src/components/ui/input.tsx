import type { ComponentProps } from 'react'
import { cn } from '@/utils/cn'
import { fieldControlClasses } from './styles'

export function Input({ className, type = 'text', ...props }: ComponentProps<'input'>) {
  return (
    <input
      type={type}
      data-slot="input"
      className={cn(fieldControlClasses, 'h-10', className)}
      {...props}
    />
  )
}
