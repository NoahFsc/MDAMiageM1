<script setup lang="ts">
import { ref, reactive, computed, onMounted } from 'vue'
import { useRouter } from 'vue-router'
import InputText from '@/presentation/components/forms/InputText.vue'
import Button from '@/presentation/components/commons/Button.vue'
import ProfileFormSection from '@/presentation/components/forms/ProfileFormSection.vue'
import DocumentDropZone from '@/presentation/components/forms/DocumentDropZone.vue'
import CustomModal from '@/presentation/components/modals/CustomModal.vue'
import DeleteModal from '@/presentation/components/modals/DeleteModal.vue'
import { useUserStore } from '@/stores/userStore'
import { useAppToast } from '@/composables/useAppToast'
import { documentDAO } from '@/api/DocumentDAOImpl'
import type { UserDocument, DocumentStatus } from '@/domain/entities/Document'

const router = useRouter()
const userStore = useUserStore()
const toast = useAppToast()

const cniFile = ref<File | null>(null)
const proofFile = ref<File | null>(null)
const existingDocuments = ref<UserDocument[]>([])

onMounted(async () => {
  try {
    existingDocuments.value = await documentDAO.getMyDocuments()
  } catch {
    // Non-bloquant : le formulaire reste utilisable sans les documents
  }
})

const cniDocument = computed(() =>
  existingDocuments.value.find((d) => d.type === 'IDENTITY_CARD') ?? null,
)
const proofDocument = computed(() =>
  existingDocuments.value.find((d) => d.type === 'PROOF_OF_ADDRESS') ?? null,
)

const DOC_STATUS_CONFIG: Record<DocumentStatus, { icon: string; iconClass: string; text: string; textClass: string }> = {
  APPROVED: { icon: 'fa-solid fa-circle-check', iconClass: 'text-success-500', text: 'Document actuel validé', textClass: 'text-success-600' },
  REJECTED: { icon: 'fa-solid fa-circle-xmark', iconClass: 'text-danger-500', text: 'Document refusé', textClass: 'text-danger-600' },
  PENDING:  { icon: 'fa-regular fa-clock', iconClass: 'text-text-placeholder', text: 'Document en attente de validation', textClass: 'text-text-lighter' },
}

const cniStatus = computed(() => cniDocument.value ? DOC_STATUS_CONFIG[cniDocument.value.status] : null)
const proofStatus = computed(() => proofDocument.value ? DOC_STATUS_CONFIG[proofDocument.value.status] : null)

const showDeleteConfirm = ref(false)
const showPasswordModal = ref(false)
const deletePassword = ref('')
const deletePasswordError = ref('')

const form = ref({
  lastName: userStore.user?.lastName ?? '',
  firstName: userStore.user?.firstName ?? '',
  email: userStore.user?.email ?? '',
  phone: userStore.user?.phone ?? '',
  city: userStore.user?.city ?? '',
})

const errors = reactive({
  lastName: '',
  firstName: '',
  email: '',
  phone: '',
})

const emailRegex = /^[^\s@]+@[^\s@]+\.[^\s@]+$/
const phoneRegex = /^(?:\+33|0)\s?[1-9](?:[\s.-]?\d{2}){4}$/

const validate = (): boolean => {
  errors.lastName = form.value.lastName.trim() ? '' : 'Le nom est requis.'
  errors.firstName = form.value.firstName.trim() ? '' : 'Le prénom est requis.'
  errors.email = !form.value.email.trim()
    ? "L'adresse e-mail est requise."
    : !emailRegex.test(form.value.email.trim())
      ? "L'adresse e-mail n'est pas valide."
      : ''
  errors.phone =
    form.value.phone.trim() && !phoneRegex.test(form.value.phone.trim())
      ? "Le numéro de téléphone n'est pas valide."
      : ''
  return !errors.lastName && !errors.firstName && !errors.email && !errors.phone
}

const handleSubmit = async () => {
  if (!validate()) return

  try {
    await userStore.updateMe({
      firstName: form.value.firstName.trim(),
      lastName: form.value.lastName.trim(),
      phone: form.value.phone.trim(),
      city: form.value.city.trim(),
      email: form.value.email.trim(),
    })

    const uploads: Promise<void>[] = []
    if (cniFile.value) {
      const file = cniFile.value
      uploads.push(
        documentDAO.uploadDocument('IDENTITY_CARD', file)
          .then(() => { cniFile.value = null })
          .catch(() => { toast.error("Erreur CNI", "Impossible de téléverser la carte d'identité.") }),
      )
    }
    if (proofFile.value) {
      const file = proofFile.value
      uploads.push(
        documentDAO.uploadDocument('PROOF_OF_ADDRESS', file)
          .then(() => { proofFile.value = null })
          .catch(() => { toast.error('Erreur justificatif', 'Impossible de téléverser le justificatif de domicile.') }),
      )
    }
    if (uploads.length) await Promise.allSettled(uploads)

    toast.success('Profil mis à jour', 'Vos informations ont été enregistrées.')
    router.push('/profile')
  } catch {
    toast.error('Erreur', 'Impossible de mettre à jour le profil.')
  }
}

const openPasswordModal = () => {
  showDeleteConfirm.value = false
  deletePassword.value = ''
  deletePasswordError.value = ''
  showPasswordModal.value = true
}

const handleDeleteAccount = async () => {
  if (!deletePassword.value.trim()) {
    deletePasswordError.value = 'Veuillez saisir votre mot de passe.'
    return
  }
  deletePasswordError.value = ''
  try {
    await userStore.deleteMe(deletePassword.value)
    toast.success('Compte supprimé', 'Votre compte a été supprimé avec succès.')
    router.push('/login')
  } catch {
    deletePasswordError.value = 'Mot de passe incorrect.'
  }
}

const closePasswordModal = () => {
  showPasswordModal.value = false
  deletePassword.value = ''
  deletePasswordError.value = ''
}
</script>

<template>
  <form class="flex flex-col gap-4" @submit.prevent="handleSubmit">
    <!-- Section 1 — Informations personnelles -->
    <ProfileFormSection title="Informations Personnelles" icon="fa-regular fa-user">
      <div class="grid grid-cols-1 md:grid-cols-2 gap-4">
        <InputText v-model="form.lastName" label="Nom" placeholder="Votre nom" :required="true" :error="errors.lastName" />
        <InputText v-model="form.firstName" label="Prénom" placeholder="Votre prénom" :required="true" :error="errors.firstName" />
      </div>
      <div class="mt-4">
        <InputText v-model="form.email" label="Adresse e-mail" type="email" placeholder="votre@email.com" :required="true" :error="errors.email" />
      </div>
    </ProfileFormSection>

    <!-- Section 2 — Coordonnées -->
    <ProfileFormSection title="Coordonnées" icon="fa-regular fa-phone">
      <div class="grid grid-cols-1 md:grid-cols-2 gap-4">
        <InputText v-model="form.phone" label="Numéro de téléphone" placeholder="06 00 00 00 00" :error="errors.phone" />
        <InputText v-model="form.city" label="Localisation" placeholder="Votre ville" icon-end="fa-regular fa-location-dot" />
      </div>
    </ProfileFormSection>

    <!-- Section 3 — Pièces justificatives -->
    <ProfileFormSection title="Pièces justificatives" icon="fa-solid fa-id-card">
      <div class="flex items-start gap-3 p-4 rounded-xl bg-warning-500/10 border border-warning-500/30 mb-6">
        <i class="fa-solid fa-triangle-exclamation text-warning-600 mt-0.5 shrink-0" />
        <p class="text-sm text-warning-600">
          <span class="font-bold">ATTENTION :</span> toute modification de ces documents nécessitera
          une nouvelle validation par l'administration avant que votre profil ne soit de nouveau vérifié.
        </p>
      </div>

      <div class="grid grid-cols-1 md:grid-cols-2 gap-6">
        <div class="flex flex-col gap-2">
          <p class="font-medium text-text-darker text-sm">Carte Nationale d'Identité (CNI)</p>
          <DocumentDropZone v-model="cniFile" :disabled="userStore.loading" />
          <div v-if="cniStatus" class="flex items-center gap-1.5 text-sm mt-1">
            <i :class="[cniStatus.icon, cniStatus.iconClass]" />
            <span :class="cniStatus.textClass">{{ cniStatus.text }}</span>
          </div>
        </div>

        <div class="flex flex-col gap-2">
          <p class="font-medium text-text-darker text-sm">Justificatif de domicile</p>
          <DocumentDropZone v-model="proofFile" :disabled="userStore.loading" />
          <div v-if="proofStatus" class="flex items-center gap-1.5 text-sm mt-1">
            <i :class="[proofStatus.icon, proofStatus.iconClass]" />
            <span :class="proofStatus.textClass">{{ proofStatus.text }}</span>
          </div>
        </div>
      </div>
    </ProfileFormSection>

    <!-- Actions -->
    <div class="flex flex-col items-center gap-3 mt-2 md:flex-row md:justify-between">
      <Button
        type="button"
        variant="outline"
        shade="danger"
        class="w-full inline-flex justify-center items-center gap-1.5 h-10 rounded-lg px-6 md:w-auto"
        @click="showDeleteConfirm = true"
      >
        <i class="fas fa-trash text-sm" />
        Supprimer mon compte
      </Button>
      <div class="flex flex-col items-center gap-3 w-full md:flex-row md:w-auto">
        <Button variant="ghost" shade="neutral" class="w-full h-10 rounded-lg px-6 md:w-auto" @click="router.push('/profile')">
          Annuler
        </Button>
        <Button
          type="submit"
          variant="fill"
          shade="primary"
          class="w-full inline-flex justify-center items-center gap-1.5 h-10 rounded-lg px-6 md:w-auto"
          :disabled="userStore.loading"
        >
          <i class="fas fa-save text-sm" />
          Enregistrer les modifications
        </Button>
      </div>
    </div>

    <!-- Étape 1 : confirmation générique -->
    <DeleteModal
      :is-open="showDeleteConfirm"
      title="du compte"
      :loading="false"
      @close="showDeleteConfirm = false"
      @confirm="openPasswordModal"
    />

    <!-- Étape 2 : saisie du mot de passe -->
    <CustomModal :is-open="showPasswordModal" header-shade="danger" @close="closePasswordModal">
      <template #header>
        <span class="font-bold">Confirmation</span> - Suppression du compte
      </template>
      <template #body>
        <InputText
          v-model="deletePassword"
          label="Mot de passe"
          type="password"
          placeholder="Votre mot de passe"
          :required="true"
          :error="deletePasswordError"
        />
      </template>
      <template #footer-end>
        <Button variant="ghost" shade="neutral" class="h-10 rounded-lg px-6" @click="closePasswordModal">
          Annuler
        </Button>
        <Button
          variant="fill"
          shade="danger"
          class="inline-flex items-center gap-1.5 h-10 rounded-lg px-6"
          :disabled="userStore.loading || !deletePassword.trim()"
          @click="handleDeleteAccount"
        >
          <i class="fa-regular fa-trash text-sm" />
          Confirmer
        </Button>
      </template>
    </CustomModal>
  </form>
</template>
