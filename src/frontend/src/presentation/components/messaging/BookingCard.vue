<script setup lang="ts">
import { computed, watch, onMounted, ref } from 'vue'
import type { Message } from '@/domain/entities/Message'
import { parseUtcDate } from '@/utils/formatDate'
import type { Conversation } from '@/domain/entities/Conversation'
import type { BookingStatus } from '@/domain/entities/Booking'
import { unavailabilityDAO } from '@/api/UnavailabilityDAOImpl'
import { useBookingStore } from '@/stores/bookingStore'
import { useAppToast } from '@/composables/useAppToast'
import BookingPhotoUpload from '@/presentation/components/messaging/booking/BookingPhotoUpload.vue'
import BookingPhotoValidation from '@/presentation/components/messaging/booking/BookingPhotoValidation.vue'
import BookingPhotoRefusal from '@/presentation/components/messaging/booking/BookingPhotoRefusal.vue'
import BookingPendingActions from '@/presentation/components/messaging/booking/BookingPendingActions.vue'
import BookingStatusBanner from '@/presentation/components/messaging/booking/BookingStatusBanner.vue'
import BookingSystemPill from '@/presentation/components/messaging/booking/BookingSystemPill.vue'
import UserAvatar from '@/presentation/components/commons/UserAvatar.vue'
import ReviewForm from '@/presentation/components/reviews/ReviewForm.vue'
import BookingReviewPrompt from '@/presentation/components/messaging/booking/BookingReviewPrompt.vue'

const props = withDefaults(
  defineProps<{
    message: Message
    conversation: Conversation
    currentUserId: string
    senderInitial?: string
    senderPhotoUrl?: string
  }>(),
  {
    senderInitial: '?',
    senderPhotoUrl: undefined,
  },
)

const bookingStore = useBookingStore()
const toast = useAppToast()
const submitting = ref(false)
const showReturnPhotoDecision = ref(false)
const showPendingCounterProposal = ref(false)
const pendingCounterProposalDates = ref<string[]>([])
const unavailableDates = ref<string[]>([])
const hasLoadedUnavailableDates = ref(false)
const showReviewForm = ref(false)

const booking = computed(() =>
  props.message.bookingId ? bookingStore.bookingsById[props.message.bookingId] : undefined,
)

// Uniquement les photos du dernier batch (chaque batch repart à index=0)
const photos = computed(() => {
  const all = props.message.bookingId
    ? [...(bookingStore.photosByBookingId[props.message.bookingId] ?? [])].sort((a, b) => a.id - b.id)
    : []
  let lastBatchStart = -1
  for (let i = all.length - 1; i >= 0; i--) {
    if (all[i]!.index === 0) { lastBatchStart = i; break }
  }
  return lastBatchStart === -1 ? all : all.slice(lastBatchStart)
})

const isOwner = computed(
  () => String(props.conversation.listing?.owner?.id) === String(props.currentUserId),
)

const isBorrower = computed(
  () => String(props.conversation.borrower?.id) === String(props.currentUserId),
)

const status = computed(() => booking.value?.status)

const isMine = computed(() => String(props.message.senderId) === props.currentUserId)

const formattedTime = computed(() => {
  const date = parseUtcDate(props.message.createdAt as unknown as string)
  return date.toLocaleTimeString('fr-FR', { hour: '2-digit', minute: '2-digit' })
})

const isLoading = computed(() =>
  props.message.bookingId ? bookingStore.loadingBookings.has(props.message.bookingId) : false,
)

onMounted(async () => {
  if (props.message.bookingId) {
    await bookingStore.fetchBooking(props.message.bookingId)
  }
})

async function ensureUnavailableDatesLoaded() {
  if (hasLoadedUnavailableDates.value) return

  const listingId = props.conversation.listing?.id
  if (!listingId) return

  try {
    const response = await unavailabilityDAO.getAllUnavailabilities(listingId)
    unavailableDates.value = response.unavailableDates
    hasLoadedUnavailableDates.value = true
  } catch {
    unavailableDates.value = []
  }
}

// Re-fetch quand le booking est invalidé suite à un changement de statut en temps réel
watch(booking, async (newBooking) => {
  if (!newBooking && props.message.bookingId) {
    await bookingStore.fetchBooking(props.message.bookingId)
  }
})

// Récupérer les photos quand l'utilisateur concerné doit les valider
watch(status, async (newStatus) => {
  if (!props.message.bookingId || !newStatus) return

  const shouldFetch =
    (newStatus === 'CONFIRMED_PHOTO_SENT' && isBorrower.value) ||
    (newStatus === 'IN_PROGRESS_PHOTO_SENT' && isOwner.value)

  if (shouldFetch) {
    await bookingStore.fetchPhotos(props.message.bookingId)
  }
}, { immediate: true })

watch(
  [status, isMine],
  async ([newStatus, mine]) => {
    if (newStatus === 'PENDING' && !mine) {
      await ensureUnavailableDatesLoaded()
    }
  },
  { immediate: true },
)

// --- Données d'affichage ---

const isTerminated = computed(
  () => status.value === 'CANCELED' || status.value === 'REFUSED',
)

const headerLabel = computed(() => {
  switch (status.value) {
    case 'CONFIRMED_PHOTO_REQUIRED':
    case 'CONFIRMED_PHOTO_SENT':
      return 'PRESTATION À VENIR'
    case 'IN_PROGRESS':
      return 'PRESTATION EN COURS'
    case 'IN_PROGRESS_PHOTO_REQUIRED':
    case 'IN_PROGRESS_PHOTO_SENT':
      return 'FIN DE PRESTATION'
    case 'FINISHED':
      return isBorrower.value && !hasReview.value ? 'ÉVALUER L\'ÉCHANGE' : 'PRESTATION TERMINÉE'
    case 'CANCELED':
      return 'PRESTATION ANNULÉE'
    case 'REFUSED':
      return 'PRESTATION REFUSÉE'
    default:
      return 'NOUVELLE PRESTATION'
  }
})

const headerLabelClass = computed(() =>
  isTerminated.value ? 'text-text-lighter' : 'text-accent-600',
)

const pillVariant = computed((): 'info' | 'success' | 'danger' => {
  switch (status.value) {
    case 'IN_PROGRESS':
    case 'FINISHED':
      return 'success'
    case 'REFUSED':
    case 'CANCELED':
      return 'danger'
    default:
      return 'info'
  }
})

const headerIcon = computed(() => {
  switch (status.value) {
    case 'PENDING':
      return 'fa-regular fa-calendar-clock'
    case 'CONFIRMED':
      return 'fa-regular fa-calendar-check'
    case 'CONFIRMED_PHOTO_REQUIRED':
    case 'CONFIRMED_PHOTO_SENT':
    case 'IN_PROGRESS_PHOTO_REQUIRED':
    case 'IN_PROGRESS_PHOTO_SENT':
      return 'fa-regular fa-camera'
    case 'CANCELED':
    case 'REFUSED':
      return 'fa-regular fa-calendar-xmark'
    default:
      return 'fa-regular fa-circle-check'
  }
})

const formattedDates = computed(() => {
  if (!booking.value) return ''
  const opts: Intl.DateTimeFormatOptions = { day: 'numeric', month: 'long' }
  const start = new Date(booking.value.startDate).toLocaleDateString('fr-FR', opts)
  const end = new Date(booking.value.endDate).toLocaleDateString('fr-FR', opts)
  return `${start} - ${end}`
})

const duration = computed(() => {
  if (!booking.value) return ''
  const ms = new Date(booking.value.endDate).getTime() - new Date(booking.value.startDate).getTime()
  return `${Math.round(ms / (1000 * 60 * 60 * 24))}j`
})

const listingTitle = computed(() => props.conversation.listing?.title ?? 'Annonce inconnue')

// Sous-titre affiché sous les dates : contextuel selon l'état, sinon titre + durée
const listingSubtitle = computed(() => {
  switch (status.value) {
    case 'CONFIRMED_PHOTO_SENT':
      return isBorrower.value ? 'Photos reçues' : 'Photos envoyées'
    case 'IN_PROGRESS_PHOTO_SENT':
      return isOwner.value ? 'Photos reçues' : 'Photos envoyées'
    case 'CANCELED':
      return "La prestation n'a pas abouti"
    default:
      return `${listingTitle.value} - ${duration.value}`
  }
})

// --- Actions ---

async function handleStatusUpdate(newStatus: BookingStatus, files?: File[]) {
  if (!props.message.bookingId || submitting.value) return
  submitting.value = true
  try {
    await bookingStore.updateStatus(props.message.bookingId, newStatus, files)
  } catch {
    toast.error('Erreur', 'Une erreur est survenue lors de la mise à jour.')
  } finally {
    submitting.value = false
  }
}

function onPhotoConfirm(files: File[]) {
  const target: BookingStatus =
    status.value === 'CONFIRMED_PHOTO_REQUIRED' ? 'CONFIRMED_PHOTO_SENT' : 'IN_PROGRESS_PHOTO_SENT'
  handleStatusUpdate(target, files)
}

function onAcceptPhotos() {
  const target: BookingStatus = status.value === 'CONFIRMED_PHOTO_SENT' ? 'IN_PROGRESS' : 'FINISHED'
  handleStatusUpdate(target)
}

function onRejectPhotos() {
  if (status.value === 'IN_PROGRESS_PHOTO_SENT' && isOwner.value) {
    // L'owner peut choisir entre recommencer ou mettre fin à la prestation
    showReturnPhotoDecision.value = true
    return
  }
  const target: BookingStatus =
    status.value === 'CONFIRMED_PHOTO_SENT' ? 'CONFIRMED_PHOTO_REQUIRED' : 'IN_PROGRESS_PHOTO_REQUIRED'
  handleStatusUpdate(target)
}

function onRetryFromDecision() {
  showReturnPhotoDecision.value = false
  handleStatusUpdate('IN_PROGRESS_PHOTO_REQUIRED')
}

function onTerminateFromDecision() {
  showReturnPhotoDecision.value = false
  handleStatusUpdate('CANCELED')
}

function onPendingAccept() {
  handleStatusUpdate('CONFIRMED')
}

function onPendingReject() {
  showPendingCounterProposal.value = true
  pendingCounterProposalDates.value = []
}

function onPendingCounterDates(dates: string[]) {
  pendingCounterProposalDates.value = dates
}

function onCancelPendingCounterProposal() {
  showPendingCounterProposal.value = false
  pendingCounterProposalDates.value = []
}

async function onSubmitPendingCounterProposal() {
  if (!props.message.bookingId || submitting.value) return

  if (pendingCounterProposalDates.value.length < 2) {
    toast.error('Erreur', 'Veuillez sélectionner une plage de dates valide.')
    return
  }

  const startDate = pendingCounterProposalDates.value[0]
  const endDate = pendingCounterProposalDates.value[pendingCounterProposalDates.value.length - 1]

  if (!startDate || !endDate) {
    toast.error('Erreur', 'Veuillez sélectionner une plage de dates valide.')
    return
  }

  const borrowerId = props.conversation.borrower?.id
  if (!borrowerId) {
    toast.error('Erreur', 'Impossible de retrouver l\'emprunteur pour créer la contre-proposition.')
    return
  }

  submitting.value = true
  try {
    await bookingStore.updateStatus(props.message.bookingId, 'REFUSED')
    await bookingStore.createBooking({
      conversationId: props.conversation.id,
      borrowerId,
      startDate,
      endDate,
    })

    showPendingCounterProposal.value = false
    pendingCounterProposalDates.value = []
  } catch {
    toast.error('Erreur', 'Impossible de proposer un nouveau créneau.')
  } finally {
    submitting.value = false
  }
}

const hasReview = computed(() => booking.value?.note != null)

async function handleSubmitReview(payload: { note: number; description: string }) {
  if (!props.message.bookingId) return
  try {
    await bookingStore.submitReview(props.message.bookingId, { rating: payload.note, comment: payload.description })
    showReviewForm.value = false
    toast.success('Merci !', 'Votre avis a bien été enregistré.')
  } catch {
    toast.error('Erreur', 'Une erreur est survenue lors de l\'envoi de votre avis.')
  }
}

// Réinitialiser l'écran de décision si le statut change
watch(status, () => {
  showReturnPhotoDecision.value = false
  showPendingCounterProposal.value = false
  pendingCounterProposalDates.value = []
})
</script>

<template>
  <div class="flex flex-col items-center gap-3">
    <!-- Pill système -->
    <BookingSystemPill :label="message.content" :variant="pillVariant" />

    <!-- Card de suivi de prestation, alignée selon l'expéditeur -->
    <div class="flex w-full" :class="isMine ? 'justify-end' : 'justify-start'">
      <!-- Avatar de l'envoyeur -->
      <div v-if="!isMine" class="mr-2 flex shrink-0 items-end self-end">
        <UserAvatar :initials="senderInitial" :photo-url="senderPhotoUrl" size="sm" />
      </div>

      <div class="flex max-w-3/4 flex-col" :class="isMine ? 'items-end' : 'items-start'">
        <!-- Card de suivi de prestation -->
        <div class="w-96 overflow-hidden rounded-2xl border border-gray-200 bg-white">
          <!-- Chargement -->
          <div v-if="isLoading || !booking" class="flex items-center justify-center p-8">
            <i class="fas fa-spinner fa-spin text-xl text-text-lighter" />
          </div>

          <template v-else>
            <!-- En-tête -->
            <div class="p-3 bg-accent-10">
              <p class="text-xs font-bold tracking-wide" :class="headerLabelClass">{{ headerLabel }}</p>
              <!-- Dates et titre -->
              <div class="flex items-center gap-3">
                <i :class="[headerIcon, 'text-text-lighter']" />
                <div>
                  <p class="text-sm" :class="isTerminated ? 'text-text-lighter line-through' : 'font-semibold text-text-darker'">
                    {{ formattedDates }}
                  </p>
                  <p class="text-xs text-text-lighter">{{ listingSubtitle }}</p>
                </div>
              </div>
            </div>

            <!-- PENDING -->
            <template v-if="status === 'PENDING'">
              <BookingPendingActions
                v-if="!isMine"
                :submitting="submitting"
                :show-counter-proposal="showPendingCounterProposal"
                :selected-dates="pendingCounterProposalDates"
                :disabled-dates="unavailableDates"
                @accept="onPendingAccept"
                @reject="onPendingReject"
                @cancel-counter-proposal="onCancelPendingCounterProposal"
                @update-counter-proposal-dates="onPendingCounterDates"
                @submit-counter-proposal="onSubmitPendingCounterProposal"
              />
              <BookingStatusBanner
                v-else
                label="En attente de la réponse de votre interlocuteur"
                variant="warning"
              />
            </template>

            <!-- CONFIRMED -->
            <template v-if="status === 'CONFIRMED'">
              <BookingStatusBanner label="Prestation confirmée" variant="success" />
            </template>

            <!-- CONFIRMED_PHOTO_REQUIRED -->
            <template v-if="status === 'CONFIRMED_PHOTO_REQUIRED'">
              <BookingPhotoUpload
                v-if="isOwner" 
                button-label="Démarrer la prestation" 
                :submitting="submitting"
                @confirm="onPhotoConfirm" 
              />
              <BookingStatusBanner
                v-if="isBorrower" 
                label="En attente du démarrage de la prestation"
                variant="warning" 
              />
            </template>

            <!-- CONFIRMED_PHOTO_SENT -->
            <template v-if="status === 'CONFIRMED_PHOTO_SENT'">
              <BookingPhotoValidation
                v-if="isBorrower" 
                :photos="photos" 
                accept-label="Oui, démarrer"
                :submitting="submitting" 
                @accept="onAcceptPhotos" 
                @reject="onRejectPhotos" 
              />
              <BookingStatusBanner
                v-if="isOwner" 
                label="En attente de la réponse de votre interlocuteur"
                variant="warning" 
              />
            </template>

            <!-- IN_PROGRESS -->
            <template v-if="status === 'IN_PROGRESS'">
              <BookingStatusBanner label="Prestation en cours" variant="success" />
            </template>

            <!-- IN_PROGRESS_PHOTO_REQUIRED -->
            <template v-if="status === 'IN_PROGRESS_PHOTO_REQUIRED'">
              <BookingPhotoUpload
                v-if="isBorrower" 
                button-label="Terminer la prestation" 
                :submitting="submitting"
                @confirm="onPhotoConfirm" 
              />
              <BookingStatusBanner v-if="isOwner" label="En attente des photos de retour" variant="warning" />
            </template>

            <!-- IN_PROGRESS_PHOTO_SENT -->
            <template v-if="status === 'IN_PROGRESS_PHOTO_SENT'">
              <BookingPhotoRefusal
                v-if="isOwner && showReturnPhotoDecision" 
                :submitting="submitting"
                @retry="onRetryFromDecision" 
                @terminate="onTerminateFromDecision" 
              />
              <BookingPhotoValidation
                v-else-if="isOwner" 
                :photos="photos" 
                accept-label="Valider" 
                :submitting="submitting"
                @accept="onAcceptPhotos" 
                @reject="onRejectPhotos" 
              />
              <BookingStatusBanner v-if="isBorrower" label="En attente de validation" variant="success" />
            </template>

            <!-- FINISHED -->
            <template v-if="status === 'FINISHED'">
              <BookingReviewPrompt
                v-if="isBorrower"
                :reviewed="hasReview"
                @review="showReviewForm = true"
              />
              <BookingStatusBanner v-else label="Prestation terminée" variant="success" />
            </template>

            <!-- CANCELED -->
            <BookingStatusBanner v-if="status === 'CANCELED'" label="Prestation annulée" variant="danger" />
            <BookingStatusBanner v-if="status === 'REFUSED'" label="Prestation refusée" variant="danger" />
          </template>
        </div>

        

        <!-- Horodatage -->
        <div class="mt-1 flex items-center gap-1 px-1 text-xs text-text-lighter">
          <span>{{ formattedTime }}</span>
          <i v-if="isMine" class="fas fa-check-double text-xs" :class="message.isRead ? 'text-accent-500' : 'text-text-lighter'" />
        </div>
      </div>
    </div>
  </div>

  <!-- Modale d'avis -->
  <ReviewForm
    v-if="booking"
    :is-open="showReviewForm"
    :listing-title="listingTitle"
    @close="showReviewForm = false"
    @confirm="handleSubmitReview"
  />
</template>
