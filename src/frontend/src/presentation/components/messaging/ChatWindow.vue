<script setup lang="ts">
import { computed, ref } from 'vue'
import { RouterLink } from 'vue-router'
import InputText from '@/presentation/components/forms/InputText.vue'
import MessageBubble from '@/presentation/components/messaging/MessageBubble.vue'
import BookingCard from '@/presentation/components/messaging/BookingCard.vue'
import BookingSystemPill from '@/presentation/components/messaging/booking/BookingSystemPill.vue'
import CustomModal from '@/presentation/components/modals/CustomModal.vue'
import Button from '@/presentation/components/commons/Button.vue'
import UserAvatar from '@/presentation/components/commons/UserAvatar.vue'
import type { Conversation } from '@/domain/entities/Conversation'
import { useAuthStore } from '@/stores/authStore'
import { useConversationStore } from '@/stores/conversationStore'
import { useBookingStore } from '@/stores/bookingStore'
import { useAppToast } from '@/composables/useAppToast'
import { chatService } from '@/api/SignalRChatService'
import { formatRelativeDate } from '@/utils/formatDate'

const props = defineProps<{
  conversation: Conversation
}>()

const emit = defineEmits<{
  back: []
}>()

const authStore = useAuthStore()
const conversationStore = useConversationStore()
const bookingStore = useBookingStore()
const toast = useAppToast()

const statusLabels: Record<string, string> = {
  ACTIVE: 'Disponible',
  BLOCKED: 'Indisponible',
  RESERVED: 'Réservée',
}

const otherUser = computed(() => {
  const currentUserId = authStore.user?.userId
  const isBorrower =
    props.conversation.borrower && String(props.conversation.borrower.id) === String(currentUserId)
  return isBorrower ? props.conversation.listing?.owner : props.conversation.borrower
})

const recipientName = computed(() =>
  otherUser.value
    ? `${otherUser.value.firstName} ${otherUser.value.lastName.charAt(0)}.`
    : 'Utilisateur inconnu',
)

const recipientPhotoUrl = computed(() => otherUser.value?.avatarPhotoUrl)
const recipientPhone = computed(() => otherUser.value?.phone)

const copied = ref(false)

async function copyPhone() {
  if (!recipientPhone.value) return
  await navigator.clipboard.writeText(recipientPhone.value)
  copied.value = true
  setTimeout(() => (copied.value = false), 2000)
}

const displayStatus = computed(() => {
  const status = props.conversation.listing?.status
  return status ? (statusLabels[status] ?? status) : undefined
})

const messages = computed(
  () => conversationStore.messagesByConversation[props.conversation.id] ?? [],
)

const latestBookingMessageIds = computed(() => {
  const map = new Map<number, number>()
  for (const msg of messages.value) {
    if (msg.bookingId) map.set(msg.bookingId, msg.id)
  }
  return new Set(map.values())
})

// Booking courant : dernier booking de la conversation (déjà chargé par BookingCard au montage)
const currentBookingId = computed(() => {
  for (let i = messages.value.length - 1; i >= 0; i--) {
    const bookingId = messages.value[i]?.bookingId
    if (bookingId) return bookingId
  }
  return undefined
})

const currentBooking = computed(() =>
  currentBookingId.value ? bookingStore.bookingsById[currentBookingId.value] : undefined,
)

// Visible uniquement avant le démarrage effectif de la prestation
const canCancelBooking = computed(() =>
  currentBooking.value?.status === 'CONFIRMED' ||
  currentBooking.value?.status === 'CONFIRMED_PHOTO_REQUIRED',
)

const cancelDates = computed(() => {
  if (!currentBooking.value) return ''
  const opts: Intl.DateTimeFormatOptions = { day: 'numeric', month: 'long' }
  const start = new Date(currentBooking.value.startDate).toLocaleDateString('fr-FR', opts)
  const end = new Date(currentBooking.value.endDate).toLocaleDateString('fr-FR', opts)
  return `${start} au ${end}`
})

const showCancelModal = ref(false)
const cancelling = ref(false)

async function confirmCancelBooking() {
  if (!currentBookingId.value || cancelling.value) return
  cancelling.value = true
  try {
    await bookingStore.updateStatus(currentBookingId.value, 'CANCELED')
    showCancelModal.value = false
  } catch {
    toast.error('Erreur', 'Impossible d\'annuler la prestation.')
  } finally {
    cancelling.value = false
  }
}

const newMessage = ref('')
const sending = ref(false)

async function send() {
  const content = newMessage.value.trim()
  if (!content || sending.value) return

  sending.value = true
  try {
    await chatService.sendMessage(props.conversation.id, content)
    newMessage.value = ''
  } finally {
    sending.value = false
  }
}

function getDateKey(dateValue: string | Date): string | null {
  const date = dateValue instanceof Date ? dateValue : new Date(dateValue)
  if (Number.isNaN(date.getTime())) return null
  const year = date.getFullYear()
  const month = String(date.getMonth() + 1).padStart(2, '0')
  const day = String(date.getDate()).padStart(2, '0')
  return `${year}-${month}-${day}`
}

function shouldShowDatePill(dateValue: string | Date, index: number): boolean {
  const currentKey = getDateKey(dateValue)
  if (!currentKey) return false
  if (index === 0) return true

  const previousMessage = messages.value[index - 1]
  const previousKey = previousMessage ? getDateKey(previousMessage.createdAt) : null

  return currentKey !== previousKey
}

function getDatePillLabel(dateValue: string | Date): string {
  const relativeLabel = formatRelativeDate(dateValue)
  if (relativeLabel === "Aujourd'hui" || relativeLabel === 'Hier') {
    return relativeLabel
  }

  const date = dateValue instanceof Date ? dateValue : new Date(dateValue)
  if (Number.isNaN(date.getTime())) return ''

  return date.toLocaleDateString('fr-FR', {
    day: 'numeric',
    month: 'long',
    year: 'numeric',
  })
}
</script>

<template>
  <div
    class="col-start-1 row-start-1 flex items-center justify-between border-b border-gray-200 p-4 md:col-start-2"
  >
    <div class="flex items-center gap-3">
      <!-- Mobile back button -->
      <button
        class="flex size-10 items-center justify-center rounded-full text-text-darker transition-colors hover:bg-bg-500 md:hidden"
        @click="emit('back')"
      >
        <i class="fas fa-arrow-left text-sm" />
      </button>

      <UserAvatar
        :initials="recipientName.charAt(0).toUpperCase()"
        :photo-url="recipientPhotoUrl"
        :alt="recipientName"
        badge="online"
        size="sm"
      />

      <RouterLink class="truncate font-bold text-text-darker" :to="`/profile/${otherUser?.id}`">{{
        recipientName
      }}</RouterLink>
    </div>

    <button
      v-if="recipientPhone"
      class="flex size-9 shrink-0 items-center justify-center rounded-full cursor-pointer text-text-placeholder transition-colors hover:bg-bg-500 hover:text-accent-500"
      :title="copied ? 'Copié !' : 'Copier le numéro'"
      @click="copyPhone"
    >
      <i :class="copied ? 'fa-regular fa-check text-accent-500' : 'fa-regular fa-phone'" />
    </button>
  </div>

  <div class="col-start-1 row-start-2 flex flex-col overflow-hidden md:col-start-2">
    <!-- Bandeau annonce -->
    <div class="flex items-center gap-3 border-b border-gray-200 px-4 py-3">
      <img
        v-if="conversation.listing?.photoUrl"
        :src="conversation.listing.photoUrl"
        :alt="conversation.listing?.title"
        class="size-12 shrink-0 rounded-lg border border-gray-200 object-cover"
      />

      <div v-else class="flex size-12 shrink-0 items-center justify-center rounded-lg bg-gray-100">
        <i class="fas fa-image text-text-lighter" />
      </div>

      <div class="min-w-0 flex-1">
        <p class="truncate text-sm font-semibold text-text-darker">
          {{ conversation.listing?.title ?? 'Annonce inconnue' }}
        </p>
        <p
          v-if="conversation.listing?.ownerCity || displayStatus"
          class="truncate text-xs text-text-lighter"
        >
          <span v-if="conversation.listing?.ownerCity">{{ conversation.listing.ownerCity }}</span>
          <span v-if="conversation.listing?.ownerCity && displayStatus"> &middot; </span>
          <span v-if="displayStatus">{{ displayStatus }}</span>
        </p>
      </div>

      <div class="flex shrink-0 flex-col items-end gap-1">
        <RouterLink
          :to="`/listings/${conversation.listing?.id}`"
          class="text-xs text-accent-500 transition-colors hover:text-accent-600"
        >
          Voir l'annonce
        </RouterLink>
        <Button
          v-if="canCancelBooking"
          variant="ghost"
          shade="danger"
          class="px-0! py-0! text-xs"
          @click="showCancelModal = true"
        >
          Mettre fin à l'échange
        </Button>
      </div>
    </div>

    <div class="flex flex-1 flex-col-reverse overflow-y-auto p-4">
      <!-- Loading -->
      <div v-if="conversationStore.loading" class="flex flex-1 items-center justify-center">
        <i class="fas fa-spinner fa-spin text-xl text-text-lighter" />
      </div>

      <!-- Liste des messages -->
      <div v-else class="flex flex-col gap-3">
        <template v-for="(msg, index) in messages" :key="msg.id">
          <BookingSystemPill
            v-if="shouldShowDatePill(msg.createdAt, index)"
            :label="getDatePillLabel(msg.createdAt)"
          />
          <!-- Dernier message de réservation : pill système + card interactive -->
          <BookingCard
            v-if="msg.bookingId && latestBookingMessageIds.has(msg.id)"
            :message="msg"
            :conversation="conversation"
            :current-user-id="authStore.user?.userId ?? ''"
            :sender-initial="recipientName.charAt(0).toUpperCase()"
            :sender-photo-url="recipientPhotoUrl"
          />
          <!-- Messages de réservation précédents : pill système seul (gris, statut non disponible) -->
          <BookingSystemPill v-else-if="msg.bookingId" :label="msg.content" />
          <!-- Message classique -->
          <MessageBubble
            v-else
            :message="msg"
            :current-user-id="authStore.user?.userId ?? ''"
            :sender-initial="recipientName.charAt(0).toUpperCase()"
            :sender-photo-url="recipientPhotoUrl"
          />
        </template>
      </div>
    </div>

    <!-- Modale de confirmation d'annulation -->
    <CustomModal :is-open="showCancelModal" header-shade="danger" @close="showCancelModal = false">
      <template #header>Annulation - Réservation</template>
      <template #body>
        <div class="flex gap-3 rounded-xl border border-danger-500/20 bg-danger-500/10 p-4">
          <i class="fa-solid fa-triangle-exclamation mt-0.5 shrink-0 text-danger-500" />
          <div>
            <p class="text-sm font-bold text-text-darker">ATTENTION : Cette action est irréversible</p>
            <p class="mt-1 text-sm text-text-lighter">
              Vous annulerez la prestation à venir du {{ cancelDates }}.
              Vous devrez à nouveau réserver via l'annonce.
            </p>
          </div>
        </div>
      </template>
      <template #footer-start>
        <Button variant="ghost" shade="neutral" @click="showCancelModal = false">Retour</Button>
      </template>
      <template #footer-end>
        <Button variant="fill" shade="danger" :disabled="cancelling" @click="confirmCancelBooking">
          <i v-if="cancelling" class="fas fa-spinner fa-spin mr-1" />
          <i v-else class="fa-solid fa-xmark mr-1" />
          Confirmer l'annulation
        </Button>
      </template>
    </CustomModal>

    <!-- Input -->
    <form class="flex items-center gap-3 border-t border-gray-200 p-4" @submit.prevent="send">
      <InputText
        :model-value="newMessage"
        placeholder="Écrire un message..."
        :disabled="sending"
        icon-end="fas fa-paper-plane"
        class="flex-1"
        @update:model-value="newMessage = $event"
        @icon-end-click="send"
      />
    </form>
  </div>
</template>
