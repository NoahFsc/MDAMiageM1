import { defineStore } from 'pinia'
import { ref, computed } from 'vue'
import { useUserStore } from './userStore'
import { useListingStore } from './listingStore'
import { useConversationStore } from './conversationStore'

const TOKEN_KEY = 'auth_token'
const EXPIRATION_KEY = 'auth_expiration'

export const useAuthStore = defineStore('auth', () => {
  const token = ref<string | null>(localStorage.getItem(TOKEN_KEY))
  const expiration = ref<string | null>(localStorage.getItem(EXPIRATION_KEY))
  const user = ref<UserInfo | null>(token.value ? decodeToken(token.value) : null)

  const isAuthenticated = computed(() => {
    if (!token.value || !expiration.value) return false
    return new Date(expiration.value) > new Date()
  })

  const setAuth = (authToken: string, authExpiration: string) => {
    token.value = authToken
    expiration.value = authExpiration
    localStorage.setItem(TOKEN_KEY, authToken)
    localStorage.setItem(EXPIRATION_KEY, authExpiration)
    user.value = decodeToken(authToken)
  }

  const clearAuth = () => {
    token.value = null
    expiration.value = null
    localStorage.removeItem(TOKEN_KEY)
    localStorage.removeItem(EXPIRATION_KEY)
    user.value = null

    const userStore = useUserStore()
    userStore.clearUser()

    const listingStore = useListingStore()
    listingStore.clearListings()

    const conversationStore = useConversationStore()
    conversationStore.clearConversations()
  }

  return {
    token,
    expiration,
    isAuthenticated,
    user,
    setAuth,
    clearAuth,
  }
})

interface UserInfo {
  userId: string
  username: string
  email: string
  isAdmin: boolean
}

// Fonction pour décoder le JWT token
function decodeToken(token: string): UserInfo | null {
  try {
    const parts = token.split('.')
    if (parts.length !== 3 || !parts[1]) return null

    const payload = parts[1]
    const decoded = JSON.parse(atob(payload))
    return {
      userId: decoded.userId || decoded.sub,
      username: decoded.name || decoded.unique_name,
      email: decoded.email,
      isAdmin: decoded.isAdmin === 'true' || decoded.isAdmin === true,
    }
  } catch (error) {
    console.error('Erreur lors du décodage du token:', error)
    return null
  }
}
