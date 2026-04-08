import { defineStore } from 'pinia'
import { ref, computed } from 'vue'
import { userDAO } from '@/api/UserDAOImpl'
import { useAuthStore } from '@/stores/authStore'
import type { User, PublicUser } from '@/domain/entities/User'
import type { UpdateUserPayload } from '@/domain/daos/IUserDAO'

export const useUserStore = defineStore('user', () => {
  const user = ref<User | null>(null)
  const loading = ref(false)
  const error = ref<string | null>(null)

  const fullName = computed(() => {
    if (!user.value) return ''
    return `${user.value.firstName} ${user.value.lastName}`
  })

  const fetchMe = async () => {
    loading.value = true
    error.value = null
    try {
      user.value = await userDAO.get(0)
    } catch (e: unknown) {
      error.value = e instanceof Error ? e.message : 'Erreur lors de la récupération du profil'
      user.value = null
    } finally {
      loading.value = false
    }
  }

  const updateMe = async (payload: UpdateUserPayload) => {
    loading.value = true
    error.value = null
    try {
      const updated = await userDAO.update(0, payload)
      user.value = { ...user.value!, ...updated }
    } catch (e: unknown) {
      error.value = e instanceof Error ? e.message : 'Erreur lors de la mise à jour du profil'
      throw e
    } finally {
      loading.value = false
    }
  }

  const deleteMe = async (password: string) => {
    loading.value = true
    error.value = null
    try {
      await userDAO.delete(0, password)
      user.value = null
      const authStore = useAuthStore()
      authStore.clearAuth()
    } catch (e: unknown) {
      error.value = e instanceof Error ? e.message : 'Erreur lors de la suppression du compte'
      throw e
    } finally {
      loading.value = false
    }
  }

  const getByIdUser = async (userId: number): Promise<PublicUser | null> => {
    try {
      return await userDAO.getById(userId)
    } catch {
      return null
    }
  }

  const clearUser = () => {
    user.value = null
    error.value = null
  }

  return {
    user,
    loading,
    error,
    fullName,
    fetchMe,
    updateMe,
    deleteMe,
    getByIdUser,
    clearUser,
  }
})
