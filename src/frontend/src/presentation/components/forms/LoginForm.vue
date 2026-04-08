<script setup lang="ts">
import { ref, computed } from 'vue'
import { useRouter } from 'vue-router'
import { useAppToast } from '@/composables/useAppToast'
import InputText from '@/presentation/components/forms/InputText.vue'
import Button from '@/presentation/components/commons/Button.vue'
import { useAuthStore } from '@/stores/authStore'
import { authDAO } from '@/api/AuthDAOImpl'

const router = useRouter()
const authStore = useAuthStore()
const toast = useAppToast()

const email = ref('')
const password = ref('')
const showPassword = ref(false)
const isLoading = ref(false)
const emailError = ref('')
const passwordError = ref('')

const isFormValid = computed(() => email.value.trim() !== '' && password.value.trim() !== '')

const validateForm = (): boolean => {
  emailError.value = ''
  passwordError.value = ''
  let valid = true

  if (!email.value.trim()) {
    emailError.value = "L'adresse e-mail est requise."
    valid = false
  } else if (!/^[^\s@]+@[^\s@]+\.[^\s@]+$/.test(email.value)) {
    emailError.value = 'Veuillez saisir une adresse e-mail valide.'
    valid = false
  }
  if (!password.value.trim()) {
    passwordError.value = 'Le mot de passe est requis.'
    valid = false
  }
  return valid
}

const handleSubmit = async () => {
  if (!validateForm()) return
  isLoading.value = true
  try {
    const response = await authDAO.login({ email: email.value, password: password.value })
    authStore.setAuth(response.token, response.expiration)
    router.push({ name: 'home' })
  } catch {
    toast.error('Connexion échouée', 'Identifiants incorrects. Veuillez réessayer.')
  } finally {
    isLoading.value = false
  }
}
</script>

<template>
  <form class="flex flex-col gap-5" @submit.prevent="handleSubmit">
    <InputText
      v-model="email"
      label="Adresse e-mail"
      type="email"
      placeholder="Entrez votre adresse e-mail"
      :required="true"
      :disabled="isLoading"
      :error="emailError"
    />
    <InputText
      v-model="password"
      label="Mot de passe"
      :type="showPassword ? 'text' : 'password'"
      placeholder="Entrez votre mot de passe"
      :required="true"
      :disabled="isLoading"
      :error="passwordError"
      :icon-end="showPassword ? 'fas fa-eye-slash' : 'fas fa-eye'"
      @icon-end-click="showPassword = !showPassword"
    />
    <div class="flex -mt-2">
      <RouterLink
        to="/forgot-password"
        class="text-accent-600 underline underline-offset-2 hover:text-accent-500 transition-colors"
      >
        Mot de passe oublié ?
      </RouterLink>
    </div>
    <Button
      variant="fill"
      shade="accent"
      class="mt-2 h-10"
      :disabled="isLoading || !isFormValid"
      @click="handleSubmit"
    >
      <span v-if="isLoading" class="inline-flex items-center gap-2">
        <i class="fas fa-spinner fa-spin" />
        Connexion en cours…
      </span>
      <span v-else>Se connecter</span>
    </Button>
  </form>
</template>
