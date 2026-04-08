import axios from 'axios'
import { useAuthStore } from '@/stores/authStore'

const apiClient = axios.create({
  baseURL: import.meta.env.VITE_API_URL || 'http://localhost:5000/api',
  headers: {
    'Content-Type': 'application/json',
  },
})

apiClient.interceptors.request.use(
  (config) => {
    const authStore = useAuthStore()
    if (authStore.token) {
      config.headers.Authorization = `Bearer ${authStore.token}`
    }
    return config
  },
  (error) => Promise.reject(error),
)

apiClient.interceptors.response.use(
  (response) => response,
  (error) => {
    if (error.response) {
      switch (error.response.status) {
        case 401: {
          const authStore = useAuthStore()
          authStore.clearAuth()
          console.warn('Non authentifié — session expirée.')
          break
        }
        case 403:
          console.warn('Accès interdit.')
          break
        case 500:
          console.error('Erreur serveur interne.')
          break
      }
    }
    return Promise.reject(error)
  },
)

export default apiClient
