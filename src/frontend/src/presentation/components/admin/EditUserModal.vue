<script setup lang="ts">
import { ref, watch } from 'vue'
import type { AdminUserDto } from '@/domain/daos/IAdminDAO'
import CustomModal from '@/presentation/components/modals/CustomModal.vue'
import InputText from '@/presentation/components/forms/InputText.vue'
import Button from '@/presentation/components/commons/Button.vue'
import DocumentList from '@/presentation/components/admin/DocumentList.vue'

const props = defineProps<{
  isOpen: boolean
  user: AdminUserDto | null
  loading: boolean
  error?: string | null
}>()

const emit = defineEmits<{
  close: []
  confirm: [payload: { firstName: string; lastName: string; email: string }]
  userActivated: []
}>()

const firstName  = ref('')
const lastName   = ref('')
const email      = ref('')
const emailError = ref('')

const EMAIL_REGEX = /^[^\s@]+@[^\s@]+\.[^\s@]+$/

watch(() => props.user, (u: AdminUserDto | null) => {
  if (u) {
    firstName.value  = u.firstName
    lastName.value   = u.lastName
    email.value      = u.email
    emailError.value = ''
  }
}, { immediate: true })

function validateEmail() {
  if (!email.value.trim()) {
    emailError.value = "L'email est obligatoire."
  } else if (!EMAIL_REGEX.test(email.value.trim())) {
    emailError.value = "L'adresse email n'est pas valide."
  } else {
    emailError.value = ''
  }
}

const isDirty = () =>
  firstName.value.trim() !== (props.user?.firstName ?? '') ||
  lastName.value.trim()  !== (props.user?.lastName  ?? '') ||
  email.value.trim()     !== (props.user?.email      ?? '')

const isValid = () =>
  isDirty() &&
  firstName.value.trim() &&
  lastName.value.trim() &&
  EMAIL_REGEX.test(email.value.trim())

function handleConfirm() {
  validateEmail()
  if (!isValid()) return
  emit('confirm', {
    firstName: firstName.value.trim(),
    lastName:  lastName.value.trim(),
    email:     email.value.trim(),
  })
}
</script>

<template>
  <CustomModal :is-open="isOpen" header-shade="accent" @close="$emit('close')">
    <template #header>
      <span class="font-bold">Modification</span> - {{ user?.lastName }} {{ user?.firstName }}
    </template>

    <template #body>
      <div class="space-y-6">

        <div v-if="error" class="flex items-center gap-2 rounded-lg bg-danger-50 border border-danger-200 px-4 py-3 text-sm text-danger-700">
          <i class="fa-solid fa-circle-exclamation shrink-0" />
          {{ error }}
        </div>

        <section>
          <h3 class="text-lg font-semibold text-gray-800 mb-3">Informations du compte</h3>
          <div class="space-y-4">
            <div class="grid grid-cols-2 gap-4">
              <InputText v-model="lastName"  label="Nom de l'utilisateur"    placeholder="Nom"    required />
              <InputText v-model="firstName" label="Prénom de l'utilisateur" placeholder="Prénom" required />
            </div>
            <InputText
              v-model="email"
              label="Email de l'utilisateur"
              type="email"
              placeholder="Email"
              :error="emailError"
              required
              @blur="validateEmail"
            />
          </div>
        </section>

        <DocumentList
          v-if="user"
          :is-open="isOpen"
          :user-id="user.id"
          :user-status="user.status"
          @user-activated="$emit('userActivated')"
        />

      </div>
    </template>

    <template #footer-start>
      <Button variant="outline" shade="neutral" @click="$emit('close')">Annuler</Button>
    </template>

    <template #footer-end>
      <Button
        variant="fill" shade="accent"
        :disabled="loading || !isValid()"
        @click="handleConfirm"
      >
        <i v-if="loading" class="fa-solid fa-spinner fa-spin" />
        Enregistrer les modifications
      </Button>
    </template>
  </CustomModal>
</template>
