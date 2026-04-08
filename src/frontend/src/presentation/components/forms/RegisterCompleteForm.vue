<script setup lang="ts">
import { ref, computed } from 'vue'
import { useRouter } from 'vue-router'
import { useAppToast } from '@/composables/useAppToast'
import FileInput from '@/presentation/components/forms/FileInput.vue'
import InputText from '@/presentation/components/forms/InputText.vue'
import Button from '@/presentation/components/commons/Button.vue'
import { useUserStore } from '@/stores/userStore'
import { documentDAO } from '@/api/DocumentDAOImpl'

const router = useRouter()
const userStore = useUserStore()
const toast = useAppToast()

const cniFile = ref<File | null>(null)
const proofFile = ref<File | null>(null)
const city = ref('')
const phone = ref('')
const isSubmitting = ref(false)

const isAnyDataEntered = computed(
  () => !!cniFile.value || !!proofFile.value || !!city.value.trim() || !!phone.value.trim(),
)

const handleConfirm = async () => {
  isSubmitting.value = true
  try {
    if (phone.value.trim() || city.value.trim()) {
      await userStore.updateMe({
        phone: phone.value.trim() || undefined,
        city: city.value.trim() || undefined,
      })
    }
    if (cniFile.value) {
      await documentDAO.uploadDocument('IDENTITY_CARD', cniFile.value)
    }
    if (proofFile.value) {
      await documentDAO.uploadDocument('PROOF_OF_ADDRESS', proofFile.value)
    }
    toast.success('Succès', 'Vos informations ont été mises à jour avec succès.')
  } catch {
    toast.error('Erreur', "Une erreur est survenue. Certaines données n'ont pas été enregistrées.")
  } finally {
    isSubmitting.value = false
  }
  router.push({ name: 'home' })
}
</script>

<template>
  <form class="flex flex-col gap-5" @submit.prevent="handleConfirm">
    <div class="grid grid-cols-2 gap-4">
      <FileInput v-model="cniFile" label="Carte d'identité" :required="false" :disabled="isSubmitting" :show-formats-info="false" />
      <FileInput v-model="proofFile" label="Justificatif de domicile" :required="false" :disabled="isSubmitting" :show-formats-info="false" />
    </div>
    <p class="text-text-placeholder -mt-2">Formats acceptés : PDF, JPG, PNG (Max 5 Mo)</p>
    <InputText v-model="city" label="Localisation" placeholder="Entrez votre adresse" icon-end="fa-regular fa-location-dot" :disabled="isSubmitting" />
    <InputText v-model="phone" label="Numéro de téléphone" placeholder="Entrez votre numéro" :disabled="isSubmitting" />
    <div class="flex gap-3 mt-2">
      <Button type="button" variant="outline" shade="neutral" class="flex-1 h-10" :disabled="isSubmitting" @click="router.push({ name: 'home' })">
        Plus tard
      </Button>
      <Button type="submit" variant="fill" shade="accent" class="flex-1 h-10 inline-flex justify-center items-center gap-2" :disabled="isSubmitting || !isAnyDataEntered">
        <span v-if="isSubmitting" class="inline-flex items-center gap-2">
          <i class="fas fa-spinner fa-spin" />
          Enregistrement…
        </span>
        <span v-else>Confirmer</span>
      </Button>
    </div>
  </form>
</template>
