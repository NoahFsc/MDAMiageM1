<script setup lang="ts">
import { ref, computed } from 'vue'
import { useAppToast } from '@/composables/useAppToast'
import SelectInput from '@/presentation/components/forms/SelectInput.vue'
import TextArea from '@/presentation/components/forms/TextArea.vue'
import FileInput from '@/presentation/components/forms/FileInput.vue'
import Checkbox from '@/presentation/components/forms/Checkbox.vue'
import Button from '@/presentation/components/commons/Button.vue'
import { contactDAO } from '@/api/ContactDAOImpl'

const toast = useAppToast()

const motif = ref('')
const message = ref('')
const attachment = ref<File | null>(null)
const rgpdAccepted = ref(false)
const isLoading = ref(false)
const motifError = ref('')
const messageError = ref('')
const rgpdError = ref('')

const motifOptions = [
  { value: 'Problème technique', label: 'Problème technique' },
  { value: 'Suggestion', label: 'Suggestion' },
  { value: 'Signalement', label: 'Signalement' },
  { value: 'Question générale', label: 'Question générale' },
  { value: 'Autre', label: 'Autre' },
]

const isFormValid = computed(
  () => motif.value !== '' && message.value.trim() !== '' && rgpdAccepted.value,
)

function validateForm(): boolean {
  motifError.value = ''
  messageError.value = ''
  rgpdError.value = ''
  let valid = true
  if (!motif.value) { motifError.value = 'Veuillez sélectionner un motif.'; valid = false }
  if (!message.value.trim()) { messageError.value = 'Le message est requis.'; valid = false }
  if (!rgpdAccepted.value) { rgpdError.value = 'Vous devez accepter la politique de confidentialité.'; valid = false }
  return valid
}

async function handleSubmit() {
  if (!validateForm()) return
  isLoading.value = true
  try {
    await contactDAO.sendMessage({ motif: motif.value, message: message.value, attachment: attachment.value })
    toast.success('Message envoyé', 'Nous vous répondrons dans les plus brefs délais.')
    motif.value = ''
    message.value = ''
    attachment.value = null
    rgpdAccepted.value = false
  } catch {
    toast.error('Erreur', 'Une erreur est survenue. Veuillez réessayer.')
  } finally {
    isLoading.value = false
  }
}
</script>

<template>
  <form class="flex flex-col gap-5" @submit.prevent="handleSubmit">
    <div class="flex flex-col gap-1">
      <SelectInput
        v-model="motif"
        label="Motif de contact"
        :options="motifOptions"
        placeholder="Sélectionner un motif"
        :required="true"
        :disabled="isLoading"
      />
      <p v-if="motifError" class="text-sm text-danger-500">{{ motifError }}</p>
    </div>
    <div class="flex flex-col gap-1">
      <TextArea
        v-model="message"
        label="Message"
        placeholder="Décrivez votre demande en quelques lignes..."
        :required="true"
        :max-length="500"
        :rows="7"
        :disabled="isLoading"
      />
      <p v-if="messageError" class="text-sm text-danger-500">{{ messageError }}</p>
    </div>
    <FileInput
      v-model="attachment"
      label="Pièces jointes"
      accept="image/png, image/jpeg, application/pdf"
      :max-size="5242880"
      :disabled="isLoading"
    />
    <div class="flex flex-col gap-1">
      <Checkbox v-model="rgpdAccepted" :required="true" :error="rgpdError" :disabled="isLoading">
        J'accepte que mes données soient traitées pour répondre à ma demande. Voir la
        <RouterLink to="/terms" class="underline text-accent-600 hover:text-accent-700">Politique de confidentialité</RouterLink>.
      </Checkbox>
    </div>
    <div class="flex justify-end">
      <Button variant="fill" shade="accent" :disabled="isLoading || !isFormValid" @click="handleSubmit">
        <i v-if="isLoading" class="fa-regular fa-spinner fa-spin mr-2" />
        <i v-else class="fa-regular fa-paper-plane mr-2" />
        {{ isLoading ? 'Envoi en cours…' : 'Envoyer le message' }}
      </Button>
    </div>
  </form>
</template>
