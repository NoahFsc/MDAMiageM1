import { addToast } from '@/stores/toastStore'

export function useAppToast() {
  const success = (title: string, description: string, duration = 3000) => {
    addToast({ title, description, type: 'success', duration })
  }

  const error = (title: string, description: string, duration = 3000) => {
    addToast({ title, description, type: 'error', duration })
  }

  return { success, error }
}