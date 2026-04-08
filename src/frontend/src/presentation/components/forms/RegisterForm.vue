<script setup lang="ts">
import { ref, computed } from 'vue'
import { useRouter } from 'vue-router'
import { useAppToast } from '@/composables/useAppToast'
import InputText from '@/presentation/components/forms/InputText.vue'
import Checkbox from '@/presentation/components/forms/Checkbox.vue'
import Button from '@/presentation/components/commons/Button.vue'
import { authDAO } from '@/api/AuthDAOImpl'
import { useAuthStore } from '@/stores/authStore'
import { useUserStore } from '@/stores/userStore'

const router = useRouter()
const toast = useAppToast()
const authStore = useAuthStore()
const userStore = useUserStore()

const firstName = ref('')
const lastName = ref('')
const username = ref('')
const email = ref('')
const password = ref('')
const confirmPassword = ref('')
const showPassword = ref(false)
const showConfirmPassword = ref(false)
const isLoading = ref(false)
const acceptCgu = ref(false)

const firstNameError = ref('')
const lastNameError = ref('')
const usernameError = ref('')
const emailError = ref('')
const passwordError = ref('')
const confirmPasswordError = ref('')
const cguError = ref('')

const isFormValid = computed(() =>
  firstName.value.trim() !== '' &&
  lastName.value.trim() !== '' &&
  username.value.trim() !== '' &&
  email.value.trim() !== '' &&
  password.value.trim() !== '' &&
  confirmPassword.value.trim() !== '' &&
  acceptCgu.value,
)

const validateForm = (): boolean => {
  firstNameError.value = ''
  lastNameError.value = ''
  usernameError.value = ''
  emailError.value = ''
  passwordError.value = ''
  confirmPasswordError.value = ''
  cguError.value = ''
  let valid = true

  if (!firstName.value.trim()) { firstNameError.value = 'Le prénom est requis.'; valid = false }
  if (!lastName.value.trim()) { lastNameError.value = 'Le nom est requis.'; valid = false }
  if (!username.value.trim()) { usernameError.value = 'Le pseudonyme est requis.'; valid = false }
  if (!email.value.trim()) {
    emailError.value = "L'adresse e-mail est requise."; valid = false
  } else if (!/^[^\s@]+@[^\s@]+\.[^\s@]+$/.test(email.value)) {
    emailError.value = 'Veuillez saisir une adresse e-mail valide.'; valid = false
  }
  if (!password.value.trim()) {
    passwordError.value = 'Le mot de passe est requis.'; valid = false
  } else if (password.value.length < 8) {
    passwordError.value = 'Le mot de passe doit contenir au moins 8 caractères.'; valid = false
  }
  if (!confirmPassword.value.trim()) {
    confirmPasswordError.value = 'Veuillez confirmer votre mot de passe.'; valid = false
  } else if (confirmPassword.value !== password.value) {
    confirmPasswordError.value = 'Les mots de passe ne correspondent pas.'; valid = false
  }
  if (!acceptCgu.value) { cguError.value = "Vous devez accepter les Conditions d'Utilisation."; valid = false }

  return valid
}

const handleSubmit = async () => {
  if (!validateForm()) return
  isLoading.value = true

  try {
    await authDAO.register({
      firstName: firstName.value,
      lastName: lastName.value,
      username: username.value,
      email: email.value,
      password: password.value,
    })
  } catch {
    toast.error('Inscription échouée', "Une erreur est survenue lors de l'inscription. Veuillez réessayer.")
    isLoading.value = false
    return
  }

  try {
    const authResponse = await authDAO.login({ email: email.value, password: password.value })
    authStore.setAuth(authResponse.token, authResponse.expiration)
    await userStore.fetchMe()
    router.push({ name: 'register-complete' })
  } catch {
    toast.error('Connexion automatique échouée', 'Votre compte a été créé. Veuillez vous connecter manuellement.')
    router.push({ name: 'login' })
  } finally {
    isLoading.value = false
  }
}
</script>

<template>
  <form class="flex flex-col gap-5" @submit.prevent="handleSubmit">
    <div class="flex gap-4">
      <InputText v-model="firstName" label="Prénom" type="text" placeholder="Votre prénom" :required="true" :disabled="isLoading" :error="firstNameError" />
      <InputText v-model="lastName" label="Nom" type="text" placeholder="Votre nom" :required="true" :disabled="isLoading" :error="lastNameError" />
    </div>
    <InputText v-model="username" label="Pseudonyme" type="text" placeholder="Entrez votre pseudonyme" :required="true" :disabled="isLoading" :error="usernameError" />
    <InputText v-model="email" label="Adresse e-mail" type="email" placeholder="Entrez votre adresse e-mail" :required="true" :disabled="isLoading" :error="emailError" />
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
    <InputText
      v-model="confirmPassword"
      label="Confirmation"
      :type="showConfirmPassword ? 'text' : 'password'"
      placeholder="Confirmez votre mot de passe"
      :required="true"
      :disabled="isLoading"
      :error="confirmPasswordError"
      :icon-end="showConfirmPassword ? 'fas fa-eye-slash' : 'fas fa-eye'"
      @icon-end-click="showConfirmPassword = !showConfirmPassword"
    />
    <Checkbox v-model="acceptCgu" :required="true" :error="cguError">
      <span class="text-text-light">J'accepte les</span>&nbsp;
      <RouterLink to="/cgu" class="text-accent-600 underline underline-offset-2 hover:text-accent-500 transition-colors">Conditions d'Utilisation</RouterLink>
    </Checkbox>
    <Button variant="fill" shade="accent" class="mt-2 h-10" :disabled="isLoading || !isFormValid" @click="handleSubmit">
      <span v-if="isLoading" class="inline-flex items-center gap-2">
        <i class="fas fa-spinner fa-spin" />
        Inscription en cours…
      </span>
      <span v-else>Créer un compte</span>
    </Button>
  </form>
</template>
