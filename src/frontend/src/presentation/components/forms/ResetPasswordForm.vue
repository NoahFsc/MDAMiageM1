<script setup lang="ts">
import { ref, computed } from 'vue'
import { useAppToast } from '@/composables/useAppToast'
import InputText from '@/presentation/components/forms/InputText.vue'
import Button from '@/presentation/components/commons/Button.vue'
import { authDAO } from '@/api/AuthDAOImpl'

const toast = useAppToast()

const password = ref('')
const confirmPassword = ref('')
const showPassword = ref(false)
const isLoading = ref(false)
const passwordError = ref('')
const confirmPasswordError = ref('')

const isFormValid = computed(() => password.value.trim() !== '' && confirmPassword.value.trim() !== '')

const validateForm = (): boolean => {
  passwordError.value = ''
  confirmPasswordError.value = ''
  let valid = true

  if (!password.value.trim()) {
    passwordError.value = 'Le mot de passe est requis.'
    valid = false
  }
  if (!confirmPassword.value.trim()) {
    confirmPasswordError.value = 'La confirmation du mot de passe est requise.'
    valid = false
  } else if (password.value !== confirmPassword.value) {
    confirmPasswordError.value = 'Les mots de passe ne correspondent pas.'
    valid = false
  }
  return valid
}

const handleSubmit = async () => {
  if (!validateForm()) return
  isLoading.value = true
  try {
    await authDAO.resetPassword({
      confirmPassword: confirmPassword.value,
      newPassword: password.value,
      token: new URLSearchParams(window.location.search).get('token') || '',
      email: new URLSearchParams(window.location.search).get('email') || '',
    })
    toast.success('Mot de passe réinitialisé', 'Votre mot de passe a été réinitialisé avec succès. Vous pouvez maintenant vous connecter avec votre nouveau mot de passe.')
    window.location.href = '/login'
  } catch {
    toast.error('Une erreur est survenue', 'Une erreur est survenue lors de la réinitialisation du mot de passe.')
  } finally {
    isLoading.value = false
  }
}
</script>

<template>
  <form class="flex flex-col gap-5" @submit.prevent="handleSubmit">
    <InputText
      v-model="password"
      label="Nouveau mot de passe"
      :type="showPassword ? 'text' : 'password'"
      placeholder="Entrez votre mot de passe"
      :required="true"
      :disabled="isLoading"
      :error="passwordError"
      :icon-end="showPassword ? 'fas fa-eye-slash' : 'fas fa-eye'"
      @icon-end-click="showPassword = !showPassword"
    />
    <InputText
      v-model="confirmPassword"
      label="Confirmer le mot de passe"
      :type="showPassword ? 'text' : 'password'"
      placeholder="Confirmez votre mot de passe"
      :required="true"
      :disabled="isLoading"
      :error="confirmPasswordError"
      :icon-end="showPassword ? 'fas fa-eye-slash' : 'fas fa-eye'"
      @icon-end-click="showPassword = !showPassword"
    />
    <div class="flex flex-col gap-1">
      <Button variant="fill" shade="accent" class="mt-2 h-10" :disabled="isLoading || !isFormValid" @click="handleSubmit">
        <span v-if="isLoading" class="inline-flex items-center gap-2">
          <i class="fas fa-spinner fa-spin" />
          Réinitialisation...
        </span>
        <span v-else>Réinitialiser le mot de passe</span>
      </Button>
    </div>
  </form>
</template>
