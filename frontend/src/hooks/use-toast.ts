import { useSyncExternalStore } from 'react'

export type ToastTone = 'success' | 'info' | 'warning' | 'danger'

export interface ToastData {
  id: number
  title: string
  description?: string
  tone: ToastTone
}

/*
 * Store mínimo fuera de React: cualquier archivo puede llamar a toast(...)
 * y el <Toaster/> (montado una vez en App) se entera mediante useSyncExternalStore.
 */
let toasts: ToastData[] = []
let nextId = 1
const listeners = new Set<() => void>()

function emit() {
  listeners.forEach((l) => l())
}

export function toast(input: Omit<ToastData, 'id' | 'tone'> & { tone?: ToastTone }) {
  toasts = [...toasts, { id: nextId++, tone: 'info', ...input }]
  emit()
}

export function dismissToast(id: number) {
  toasts = toasts.filter((t) => t.id !== id)
  emit()
}

function subscribe(listener: () => void) {
  listeners.add(listener)
  return () => listeners.delete(listener)
}

export function useToasts() {
  return useSyncExternalStore(subscribe, () => toasts)
}
