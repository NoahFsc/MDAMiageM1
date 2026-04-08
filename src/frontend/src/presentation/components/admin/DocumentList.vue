<script setup lang="ts">
import { ref, watch } from 'vue'
import type { DocumentDto, DocumentStatus } from '@/domain/daos/IAdminDAO'
import type { UserStatus } from '@/domain/entities/User'
import { adminDAO } from '@/api/AdminDAOImpl'
import InputText from '@/presentation/components/forms/InputText.vue'
import Button from '@/presentation/components/commons/Button.vue'
import Tag from '@/presentation/components/commons/Tag.vue'

type TagShade = 'primary' | 'accent' | 'danger' | 'success' | 'neutral' | 'transparent'

const USER_STATUS_CONFIG: Record<UserStatus, { label: string; shade: TagShade }> = {
  ACTIVE:    { label: 'ACTIF',      shade: 'success' },
  PENDING:   { label: 'EN ATTENTE', shade: 'transparent' },
  SUSPENDED: { label: 'SUSPENDU',   shade: 'neutral' },
  BLOCKED:   { label: 'BLOQUÉ',     shade: 'danger' },
}

const DOC_STATUS_CONFIG: Record<DocumentStatus, { label: string; shade: TagShade }> = {
  PENDING:  { label: 'EN ATTENTE', shade: 'transparent' },
  APPROVED: { label: 'VALIDÉ',     shade: 'success' },
  REJECTED: { label: 'REJETÉ',     shade: 'danger' },
}

const DOC_TYPE_LABEL: Record<DocumentDto['type'], string> = {
  IDENTITY_CARD:    "Carte d'identité",
  PROOF_OF_ADDRESS: 'Justificatif de domicile',
  OTHER:            'Autre document',
}

const props = defineProps<{
  isOpen: boolean
  userId: number
  userStatus: UserStatus
}>()

const emit = defineEmits<{
  userActivated: []
}>()

const documents       = ref<DocumentDto[]>([])
const docsLoading     = ref(false)
const docsError       = ref<string | null>(null)
const rejectingId     = ref<number | null>(null)
const rejectReason    = ref('')
const rejectError     = ref('')
const actionLoadingId = ref<number | null>(null)

watch(() => props.isOpen && props.userId, async (val) => {
  if (!val) return
  docsLoading.value = true
  docsError.value = null
  documents.value = []
  try {
    documents.value = await adminDAO.getUserDocuments(props.userId)
  } catch {
    docsError.value = 'Impossible de charger les justificatifs.'
  } finally {
    docsLoading.value = false
  }
}, { immediate: true })

watch(() => props.isOpen, (open) => {
  if (!open) {
    rejectingId.value = null
    rejectReason.value = ''
    rejectError.value = ''
  }
})

async function handleView(doc: DocumentDto) {
  try {
    const blobUrl = await adminDAO.getDocumentBlob(doc.id)
    const win = window.open(blobUrl, '_blank')
    setTimeout(() => URL.revokeObjectURL(blobUrl), 30_000)
    if (!win) docsError.value = "Le navigateur a bloqué l'ouverture de l'onglet."
  } catch {
    docsError.value = 'Impossible de charger le document.'
  }
}

async function handleValidate(doc: DocumentDto) {
  actionLoadingId.value = doc.id
  try {
    const updated = await adminDAO.validateDocument(doc.id)
    const idx = documents.value.findIndex(d => d.id === doc.id)
    if (idx !== -1) documents.value[idx] = updated

    const hasIdentity = documents.value.some(d => d.type === 'IDENTITY_CARD'    && d.status === 'APPROVED')
    const hasAddress  = documents.value.some(d => d.type === 'PROOF_OF_ADDRESS' && d.status === 'APPROVED')
    if (hasIdentity && hasAddress && props.userStatus === 'PENDING')
      emit('userActivated')
  } catch (e) {
    docsError.value = (e as { response?: { data?: { message?: string } } })?.response?.data?.message ?? 'Impossible de valider le document.'
  } finally {
    actionLoadingId.value = null
  }
}

function startReject(doc: DocumentDto) {
  rejectingId.value = doc.id
  rejectReason.value = ''
  rejectError.value = ''
}

function cancelReject() {
  rejectingId.value = null
  rejectReason.value = ''
  rejectError.value = ''
}

async function confirmReject(doc: DocumentDto) {
  if (!rejectReason.value.trim()) {
    rejectError.value = 'La raison est obligatoire.'
    return
  }
  actionLoadingId.value = doc.id
  try {
    const updated = await adminDAO.rejectDocument(doc.id, rejectReason.value.trim())
    const idx = documents.value.findIndex(d => d.id === doc.id)
    if (idx !== -1) documents.value[idx] = updated
    rejectingId.value = null
    rejectReason.value = ''
  } catch (e) {
    rejectError.value = (e as { response?: { data?: { message?: string } } })?.response?.data?.message ?? 'Impossible de rejeter le document.'
  } finally {
    actionLoadingId.value = null
  }
}
</script>

<template>
  <section class="border-t border-text-disabled/20 pt-6">
    <div class="flex items-center justify-between mb-3">
      <h3 class="text-lg font-semibold text-gray-800">Justificatifs fournis</h3>
      <Tag :shade="USER_STATUS_CONFIG[userStatus].shade">
        {{ USER_STATUS_CONFIG[userStatus].label }}
      </Tag>
    </div>

    <div v-if="docsLoading" class="py-6 text-center text-sm text-text-light">
      <i class="fa-solid fa-spinner fa-spin mr-2" />Chargement...
    </div>

    <div v-else-if="docsError" class="flex items-center gap-2 text-sm text-danger-600 py-2">
      <i class="fa-solid fa-circle-exclamation shrink-0" />{{ docsError }}
    </div>

    <div v-else-if="documents.length === 0" class="text-sm text-text-light py-4 text-center">
      Aucun justificatif soumis.
    </div>

    <div v-else class="divide-y divide-text-disabled/20 border-b border-text-disabled/20">
      <div v-for="doc in documents" :key="doc.id" class="py-3 space-y-2">

        <div class="flex items-center gap-3">
          <div class="w-8 h-8 flex items-center justify-center shrink-0">
            <i
              :class="doc.type === 'IDENTITY_CARD' ? 'fa-solid fa-id-card' : 'fa-solid fa-file-lines'"
              class="text-text-light text-2xl"
            />
          </div>
          <div class="flex-1 min-w-0">
            <p class="text-xs text-text-darker truncate mb-0 leading-tight">
              {{ DOC_TYPE_LABEL[doc.type] }}
            </p>
            <button class="text-xs text-accent-600 leading-tight hover:underline" @click="handleView(doc)">
              Voir le document (Ouvre un nouvel onglet)
            </button>
          </div>
          <Tag :shade="DOC_STATUS_CONFIG[doc.status].shade" class="shrink-0">
            {{ DOC_STATUS_CONFIG[doc.status].label }}
          </Tag>
          <div v-if="rejectingId !== doc.id" class="flex gap-2 shrink-0">
            <Button
              variant="fill" shade="accent"
              class="text-xs px-3 py-1.5 h-auto"
              :disabled="doc.status !== 'PENDING' || actionLoadingId === doc.id"
              @click="handleValidate(doc)"
            >
              <i v-if="actionLoadingId === doc.id" class="fa-solid fa-spinner fa-spin mr-1" />
              Valider
            </Button>
            <Button
              variant="fill" shade="danger"
              class="text-xs px-3 py-1.5 h-auto"
              :disabled="doc.status !== 'PENDING' || actionLoadingId === doc.id"
              @click="startReject(doc)"
            >
              Refuser
            </Button>
          </div>
        </div>

        <div v-if="rejectingId === doc.id" class="ml-11 space-y-2">
          <InputText
            v-model="rejectReason"
            placeholder="Raison du rejet (obligatoire)"
            :error="rejectError"
          />
          <div class="flex gap-2">
            <Button
              variant="fill" shade="danger"
              class="text-xs px-3 py-1.5 h-auto"
              :disabled="actionLoadingId === doc.id"
              @click="confirmReject(doc)"
            >
              <i v-if="actionLoadingId === doc.id" class="fa-solid fa-spinner fa-spin mr-1" />
              Confirmer
            </Button>
            <Button variant="outline" shade="neutral" class="text-xs px-3 py-1.5 h-auto" @click="cancelReject">
              Annuler
            </Button>
          </div>
        </div>

        <div
          v-if="doc.status === 'REJECTED' && doc.rejectionReason && rejectingId !== doc.id"
          class="ml-11 text-xs text-danger-600"
        >
          Raison : {{ doc.rejectionReason }}
        </div>

      </div>
    </div>
  </section>
</template>
