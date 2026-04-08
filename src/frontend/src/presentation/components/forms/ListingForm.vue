<script setup lang="ts">
import { ref, computed, onMounted } from 'vue'
import { useRoute, useRouter } from 'vue-router'
import { useAppToast } from '@/composables/useAppToast'
import { listingDAO } from '@/api/ListingDAOImpl'
import { useListingStore } from '@/stores/listingStore'
import { useUnavailabilityStore } from '@/stores/unavailabilityStore'
import InputText from '@/presentation/components/forms/InputText.vue'
import TextArea from '@/presentation/components/forms/TextArea.vue'
import ImageUploader from '@/presentation/components/forms/ImageUploader.vue'
import MultiSelectButton from '@/presentation/components/forms/MultiSelectButton.vue'
import BookingCalendar from '@/presentation/components/commons/BookingCalendar.vue'
import Button from '@/presentation/components/commons/Button.vue'
import type { ListingType, DepotType, TimeslotType } from '@/domain/entities/Listing'

const route = useRoute()
const router = useRouter()
const listingStore = useListingStore()
const unavailabilityStore = useUnavailabilityStore()
const toast = useAppToast()

const listingId = computed(() => {
  const id = route.params.id
  return id ? Number(id) : null
})
const isEditMode = computed(() => listingId.value !== null)

const title = ref('')
const details = ref('')
const photos = ref<File[]>([])
const existingPhotos = ref<{ id: number; url: string }[]>([])
const photoIdsToDelete = ref<number[]>([])
const depots = ref<DepotType[]>([])
const timeslots = ref<TimeslotType[]>([])
const loading = ref(false)
const error = ref<string | null>(null)

const depotOptions = [
  { value: 'HOME' as DepotType, label: 'Domicile', icon: 'fa-regular fa-house' },
  { value: 'PUBLIC_PLACE' as DepotType, label: 'Lieu public', icon: 'fa-regular fa-location-dot' },
  { value: 'DEPOT' as DepotType, label: 'Point de dépôt', icon: 'fa-regular fa-building' },
]

const timeslotOptions = [
  { value: 'MORNING' as TimeslotType, label: 'Matin', icon: 'fa-regular fa-sun' },
  { value: 'AFTERNOON' as TimeslotType, label: 'Après-midi', icon: 'fa-regular fa-cloud-sun' },
  { value: 'EVENING' as TimeslotType, label: 'Soirée', icon: 'fa-regular fa-moon' },
  { value: 'WEEKEND' as TimeslotType, label: 'Week-end', icon: 'fa-regular fa-calendar-week' },
]

const pendingAddDates = ref<Set<string>>(new Set())
const pendingRemoveDates = ref<Set<string>>(new Set())

const calendarMaxDate = computed(() => {
  const date = new Date()
  date.setMonth(date.getMonth() + 3)
  const y = date.getFullYear()
  const m = String(date.getMonth() + 1).padStart(2, '0')
  const day = String(date.getDate()).padStart(2, '0')
  return `${y}-${m}-${day}`
})

const existingUnavailableDates = computed(() => {
  if (!listingId.value) return []
  return unavailabilityStore.unavailableDatesByListing[listingId.value] ?? []
})

const calendarSelectedDates = computed(() => {
  const dates = new Set<string>()
  for (const date of existingUnavailableDates.value) {
    if (!pendingRemoveDates.value.has(date)) dates.add(date)
  }
  for (const date of pendingAddDates.value) dates.add(date)
  return [...dates]
})

const onUnavailabilityDateToggle = (date: string, selected: boolean) => {
  if (selected) {
    if (pendingRemoveDates.value.has(date)) pendingRemoveDates.value.delete(date)
    else pendingAddDates.value.add(date)
  } else {
    if (pendingAddDates.value.has(date)) pendingAddDates.value.delete(date)
    else pendingRemoveDates.value.add(date)
  }
}

const originalTitle = ref('')
const originalDetails = ref('')
const originalDepots = ref<DepotType[]>([])
const originalTimeslots = ref<TimeslotType[]>([])

const hasChanges = computed(() => {
  if (!isEditMode.value) return true
  return (
    title.value !== originalTitle.value ||
    details.value !== originalDetails.value ||
    photos.value.length > 0 ||
    photoIdsToDelete.value.length > 0 ||
    JSON.stringify([...depots.value].sort()) !== JSON.stringify([...originalDepots.value].sort()) ||
    JSON.stringify([...timeslots.value].sort()) !== JSON.stringify([...originalTimeslots.value].sort()) ||
    pendingAddDates.value.size > 0 ||
    pendingRemoveDates.value.size > 0
  )
})

const isFormValid = computed(() =>
  title.value.trim() !== '' &&
  details.value.trim() !== '' &&
  (isEditMode.value || photos.value.length > 0) &&
  depots.value.length > 0 &&
  timeslots.value.length > 0 &&
  hasChanges.value,
)

const loadListing = async () => {
  if (!listingId.value) return
  loading.value = true
  error.value = null
  try {
    const listing = await listingDAO.get(listingId.value)
    title.value = listing.title
    details.value = listing.details
    depots.value = listing.depots
    timeslots.value = listing.timeslots
    originalTitle.value = listing.title
    originalDetails.value = listing.details
    originalDepots.value = [...listing.depots]
    originalTimeslots.value = [...listing.timeslots]
    existingPhotos.value = listing.photos ?? []
    await Promise.all([
      unavailabilityStore.fetchAllUnavailabilities(listingId.value!),
      unavailabilityStore.fetchManualUnavailabilities(listingId.value!),
    ])
  } catch (e) {
    error.value = e instanceof Error ? e.message : "Erreur lors du chargement de l'annonce"
  } finally {
    loading.value = false
  }
}

onMounted(async () => {
  if (isEditMode.value) {
    await loadListing()
  } else if (listingStore.draft) {
    title.value = listingStore.draft.title
    details.value = listingStore.draft.details
    photos.value = listingStore.draft.photos
    depots.value = listingStore.draft.depots
    timeslots.value = listingStore.draft.timeslots
    pendingAddDates.value = new Set(listingStore.draft.unavailableDates)
  } else {
    const typeParam = route.query.type as string
    // listingType is managed by ListingFormView via the draft/store, not needed here
    void typeParam
  }
})

const goBack = () => {
  router.push(isEditMode.value ? '/profile' : '/listings/new')
}

const goNext = async () => {
  if (isEditMode.value && listingId.value) {
    try {
      await listingStore.updateListing(
        listingId.value,
        {
          title: title.value,
          details: details.value,
          photos: photos.value.length > 0 ? photos.value : undefined,
          photoIdsToDelete: photoIdsToDelete.value.length > 0 ? photoIdsToDelete.value : undefined,
          depots: depots.value,
          timeslots: timeslots.value,
        },
        pendingAddDates.value,
        pendingRemoveDates.value,
      )
      toast.success('Succès !', 'Votre annonce a été modifiée avec succès.')
      router.push('/profile')
    } catch {
      toast.error('Erreur', "Impossible de modifier l'annonce. Veuillez réessayer.")
    }
  } else {
    listingStore.saveDraft({
      title: title.value,
      details: details.value,
      type: (route.query.type === 'search' ? 'SEARCH' : 'CLASSIC') as ListingType,
      photos: photos.value,
      depots: depots.value,
      timeslots: timeslots.value,
      unavailableDates: [...pendingAddDates.value],
    })
    router.push('/listings/new/validation')
  }
}
</script>

<template>
  <div>
    <!-- Message d'erreur -->
    <div v-if="error" class="bg-danger-50 border border-danger-200 rounded-2xl p-4 mb-6">
      <p class="text-danger-600">{{ error }}</p>
    </div>

    <!-- Loading -->
    <div v-if="loading" class="flex items-center justify-center py-12">
      <i class="fa-solid fa-spinner fa-spin text-4xl text-accent-500" />
    </div>

    <!-- Formulaire -->
    <div v-else class="space-y-8 max-w-3xl mx-auto">
      <h2 class="flex items-center gap-2 text-xl font-semibold text-text-darker mb-6">
        <i class="fa-regular fa-circle-info" />
        Informations générales
      </h2>
      <div class="space-y-6">
        <InputText v-model="title" label="Titre de l'annonce" placeholder="Ex : Perceuse à percussion" :required="true" />
        <TextArea v-model="details" label="Description détaillée" placeholder="Décrivez l'état, les accessoires fournis, les conditions d'utilisation..." :required="true" :max-length="500" :rows="6" />
      </div>

      <div class="h-0.5 bg-text-disabled/20" />

      <h2 class="flex items-center gap-2 text-xl font-semibold text-text-darker mb-6">
        <i class="fa-regular fa-image" />
        Photos
        <span class="text-danger-500 font-bold">*</span>
      </h2>
      <ImageUploader
        v-model="photos"
        v-model:deleted-ids="photoIdsToDelete"
        :existing-photos="existingPhotos"
        label=""
        :max-files="5"
        :required="!isEditMode"
      />

      <div class="h-0.5 bg-text-disabled/20" />

      <h2 class="flex items-center gap-2 text-xl font-semibold text-text-darker mb-6">
        <i class="fa-regular fa-calendar-xmark" />
        Gérer les indisponibilités
        <span class="text-danger-500 font-bold">*</span>
      </h2>
      <div class="max-w-sm">
        <BookingCalendar
          :selected-dates="calendarSelectedDates"
          :max-date="calendarMaxDate"
          mode="available"
          @select="onUnavailabilityDateToggle"
        />
      </div>

      <div class="h-0.5 bg-text-disabled/20" />

      <h2 class="flex items-center gap-2 text-xl font-semibold text-text-darker mb-6">
        <i class="fa-regular fa-sliders" />
        Préférences de l'échange
      </h2>
      <div class="space-y-6">
        <MultiSelectButton v-model="depots" :options="depotOptions" label="Point de dépôt préféré" :required="true" shade="accent" />
        <MultiSelectButton v-model="timeslots" :options="timeslotOptions" label="Créneaux horaires" :required="true" :shade="'primary'" />
      </div>
    </div>

    <!-- Boutons de navigation -->
    <div class="flex items-center justify-between mt-8 max-w-3xl mx-auto">
      <Button variant="ghost" shade="neutral" @click="goBack">
        <i class="fa-regular fa-arrow-left mr-2" />
        {{ isEditMode ? 'Retour au profil' : 'Précédent' }}
      </Button>
      <Button variant="fill" shade="accent" :disabled="loading || !isFormValid" @click="goNext">
        <span v-if="loading" class="inline-flex items-center gap-2">
          <i class="fa-solid fa-spinner fa-spin" />
          Chargement...
        </span>
        <span v-else class="inline-flex items-center gap-2">
          {{ isEditMode ? 'Enregistrer les modifications' : 'Suivant' }}
          <i v-if="!isEditMode" class="fa-regular fa-arrow-right" />
          <i v-else class="fa-regular fa-check" />
        </span>
      </Button>
    </div>
  </div>
</template>
