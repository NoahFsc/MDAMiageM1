import { reactive } from 'vue'

export interface ToastItem {
  id: number
  title: string
  description: string
  type: 'success' | 'error'
  duration: number
}

const toasts = reactive<ToastItem[]>([])
let nextId = 0
const MAX_TOASTS = 5

export function addToast(toast: Omit<ToastItem, 'id'>) {
  const id = nextId++

  if (toasts.length >= MAX_TOASTS) {
    toasts.splice(0, 1)
  }

  toasts.push({ ...toast, id })

  setTimeout(() => {
    removeToast(id)
  }, toast.duration)
}

export function removeToast(id: number) {
  const index = toasts.findIndex((t) => t.id === id)
  if (index !== -1) {
    toasts.splice(index, 1)
  }
}

export function useToastStore() {
  return { toasts }
}