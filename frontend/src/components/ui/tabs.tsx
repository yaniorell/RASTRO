import type { ComponentProps } from 'react'
import { Tabs as TabsPrimitive } from 'radix-ui'
import { cn } from '@/utils/cn'

export const Tabs = TabsPrimitive.Root

/** Pestañas subrayadas; se navegan con las flechas del teclado. */
export function TabsList({ className, ...props }: ComponentProps<typeof TabsPrimitive.List>) {
  return (
    <TabsPrimitive.List
      className={cn(
        'flex gap-1 overflow-x-auto border-b border-border [scrollbar-width:none]',
        className,
      )}
      {...props}
    />
  )
}

export function TabsTrigger({ className, ...props }: ComponentProps<typeof TabsPrimitive.Trigger>) {
  return (
    <TabsPrimitive.Trigger
      className={cn(
        'relative -mb-px inline-flex h-11 shrink-0 items-center gap-2 px-3 font-display text-sm font-semibold text-muted-foreground',
        'transition-colors duration-(--duration-base) hover:text-foreground',
        'after:absolute after:inset-x-3 after:bottom-0 after:h-0.5 after:origin-left after:scale-x-0 after:rounded-full after:bg-primary',
        'after:transition-transform after:duration-(--duration-slow) after:ease-out',
        'data-[state=active]:text-primary data-[state=active]:after:scale-x-100',
        'focus-visible:outline-offset-[-2px]',
        className,
      )}
      {...props}
    />
  )
}

export function TabsContent({ className, ...props }: ComponentProps<typeof TabsPrimitive.Content>) {
  return (
    <TabsPrimitive.Content
      className={cn(
        'pt-5 outline-none data-[state=active]:animate-in data-[state=active]:fade-in-0',
        className,
      )}
      {...props}
    />
  )
}
