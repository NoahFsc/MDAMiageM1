<script setup lang="ts">
import { ref, computed } from 'vue'
import { useRouter } from 'vue-router'
import { useAppToast } from '@/composables/useAppToast'
import InputText from '@/presentation/components/forms/InputText.vue'
import Button from '@/presentation/components/commons/Button.vue'
import { authDAO } from '@/api/AuthDAOImpl'

const router = useRouter()
const toast = useAppToast()

const email = ref('')
const isLoading = ref(false)
const emailError = ref('')

const isFormValid = computed(() => email.value.trim() !== '')

const validateForm = (): boolean => {
  emailError.value = ''
  if (!email.value.trim()) {
    emailError.value = "L'adresse e-mail est requise."
    return false
  }
  if (!/^[^\s@]+@[^\s@]+\.[^\s@]+$/.test(email.value)) {
    emailError.value = 'Veuillez saisir une adresse e-mail valide.'
    return false
  }
  return true
}

const handleSubmit = async () => {
  if (!validateForm()) return
  isLoading.value = true
  try {
    await authDAO.forgotPassword({ email: email.value })
    toast.success('Email envoyé', 'Si un compte existe avec cette adresse e-mail, vous recevrez un email avec les instructions pour réinitialiser votre mot de passe.')
  } catch {
    toast.error('Une erreur est survenue', "Une erreur est survenue lors de l'envoi de l'email de réinitialisation.")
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
    <div class="flex flex-col gap-1">
      <Button variant="fill" shade="accent" class="mt-2 h-10" :disabled="isLoading || !isFormValid" @click="handleSubmit">
        <span v-if="isLoading" class="inline-flex items-center gap-2">
          <i class="fas fa-spinner fa-spin" />
          Envoi en cours...
        </span>
        <span v-else>Réinitialiser le mot de passe</span>
      </Button>
      <Button variant="ghost" shade="neutral" class="mt-2 h-10" :disabled="isLoading" @click="router.push({ name: 'login' })">
        <i class="fas fa-arrow-left mr-2" />Retour à la connexion
      </Button>
    </div>
  </form>
</template>
