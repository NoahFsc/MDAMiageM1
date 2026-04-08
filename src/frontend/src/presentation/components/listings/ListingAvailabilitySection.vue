<script setup lang="ts">
import { computed, ref } from 'vue'
import { useRouter } from 'vue-router'
import { useUnavailabilityStore } from '@/stores/unavailabilityStore'
import { useBookingStore } from '@/stores/bookingStore'
import { useAuthStore } from '@/stores/authStore'
import { useConversationStore } from '@/stores/conversationStore'
import { useAppToast } from '@/composables/useAppToast'
import BookingCalendar from '@/presentation/components/commons/BookingCalendar.vue'
import Button from '@/presentation/components/commons/Button.vue'
import BookingConfirmModal from '@/presentation/components/modals/BookingConfirmModal.vue'

const props = defineProps<{
  listingId: number
  ownerFirstName: string
  ownerLastName: string
  isOwner: boolean
}>()

const router = useRouter()
const unavailabilityStore = useUnavailabilityStore()
const bookingStore = useBookingStore()
const authStore = useAuthStore()
const conversationStore = useConversationStore()
const toast = useAppToast()

const selectedDates = ref<string[]>([])
const bookingLoading = ref(false)
const showBookingModal = ref(false)
const showUnavailableWarning = ref(false)

const ownerFullName = computed(() => `${props.ownerFirstName} ${props.ownerLastName}`)

const disabledDates = computed(
  () => unavailabilityStore.unavailableDatesByListing[props.listingId] ?? [],
)

const calendarMaxDate = computed(() => {
  const date = new Date()
  date.setMonth(date.getMonth() + 3)
  const y = date.getFullYear()
  const m = String(date.getMonth() + 1).padStart(2, '0')
  const day = String(date.getDate()).padStart(2, '0')
  return `${y}-${m}-${day}`
})

const canBook = computed(
  () => authStore.isAuthenticated && !props.isOwner && selectedDates.value.length > 0,
)

const onRangeSelected = (dates: string[]) => {
  selectedDates.value = dates
  showUnavailableWarning.value = false
}

const onRangeUnavailable = () => {
  selectedDates.value = []
  showUnavailableWarning.value = true
}

const openBookingModal = () => {
  if (canBook.value) showBookingModal.value = true
}

const contactOwner = async () => {
  try {
    const conversation = await conversationStore.getOrCreateByListing(props.listingId)
    router.push({ path: '/inbox', query: { conversation: String(conversation.id) } })
  } catch {
    toast.error('Erreur', "Impossible d'ouvrir la conversation.")
  }
}

const confirmBooking = async () => {
  if (!canBook.value || !props.listingId) return

  const sorted = [...selectedDates.value].sort()
  const startDate = sorted[0]!
  const endDate = sorted[sorted.length - 1]!

  bookingLoading.value = true
  try {
    const conversation = await conversationStore.getOrCreateByListing(props.listingId)

    await bookingStore.createBooking({
      conversationId: conversation.id,
      borrowerId: Number(authStore.user!.userId),
      startDate: `${startDate}T00:00:00`,
      endDate: `${endDate}T23:59:59`,
    })

    showBookingModal.value = false
    selectedDates.value = []
    router.push({ path: '/inbox', query: { conversation: String(conversation.id) } })
  } catch {
    toast.error('Erreur', 'Impossible de créer la réservation. Veuillez réessayer.')
  } finally {
    bookingLoading.value = false
  }
}
</script>

<template>
  <div class="p-6">
    <div class="flex items-center gap-2 mb-4">
      <i class="fa-regular fa-calendar-days text-text-darker" />
      <h3 class="font-bold text-text-darker">Disponibilités</h3>
    </div>

    <BookingCalendar
      :disabled-dates="disabledDates"
      :selected-dates="selectedDates"
      :max-date="calendarMaxDate"
      :range="!isOwner"
      @select-range="onRangeSelected"
      @range-unavailable="onRangeUnavailable"
    />

    <div
      v-if="showUnavailableWarning"
      class="mt-4 flex items-start gap-3 rounded-xl bg-danger-400/10 border border-danger-500/30 px-4 py-3"
    >
      <i class="fa-regular fa-circle-exclamation text-danger-500 text-lg mt-0.5 shrink-0"></i>
      <p class="text-sm text-danger-700">
        La plage sélectionnée contient des dates indisponibles. Veuillez choisir une période sans interruption.
      </p>
    </div>

    <template v-if="!isOwner && authStore.isAuthenticated">
      <Button
        variant="fill"
        shade="primary"
        class="w-full mt-6 h-12 font-bold"
        :disabled="!canBook || bookingLoading"
        @click="openBookingModal"
      >
        <span v-if="bookingLoading" class="inline-flex items-center gap-2">
          <i class="fa-solid fa-spinner fa-spin" />
          Envoi en cours...
        </span>
        <span v-else class="inline-flex items-center gap-2">
          <i class="fa-solid fa-check" />
          Confirmer la réservation
        </span>
      </Button>

      <Button
        variant="outline"
        shade="primary"
        class="w-full mt-3 h-12 font-bold"
        @click="contactOwner"
      >
        <span class="inline-flex items-center gap-2">
          <i class="fa-regular fa-comment"></i>
          Contacter {{ ownerFirstName }} {{ ownerLastName }}
        </span>
      </Button>

      <p
        class="text-center text-xs text-text-placeholder mt-4 flex items-center justify-center gap-1.5"
      >
        <i class="fa-regular fa-shield-check" />
        Échange sécurisé via la plateforme
      </p>
    </template>

    <BookingConfirmModal
      :is-open="showBookingModal"
      :owner-full-name="ownerFullName"
      :selected-dates="selectedDates"
      :loading="bookingLoading"
      @close="showBookingModal = false"
      @confirm="confirmBooking"
    />
  </div>
</template>
