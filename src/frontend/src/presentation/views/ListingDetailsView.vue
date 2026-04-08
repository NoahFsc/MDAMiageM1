<script setup lang="ts">
import { computed, onMounted } from 'vue'
import { useRoute, RouterLink } from 'vue-router'
import { useListingStore } from '@/stores/listingStore'
import { useUnavailabilityStore } from '@/stores/unavailabilityStore'
import { useAuthStore } from '@/stores/authStore'
import type { DepotType, TimeslotType } from '@/domain/entities/Listing'
import Breadcrumb, { type BreadcrumbItem } from '@/presentation/components/commons/Breadcrumb.vue'
import ImageGallery from '@/presentation/components/commons/ImageGallery.vue'
import Tag from '@/presentation/components/commons/Tag.vue'
import SimilarProductCard from '@/presentation/components/cards/SimilarProductCard.vue'
import { formatRelativeDate } from '@/utils/formatDate'
import ListingAvailabilitySection from '@/presentation/components/listings/ListingAvailabilitySection.vue'

const route = useRoute()
const listingStore = useListingStore()
const unavailabilityStore = useUnavailabilityStore()
const authStore = useAuthStore()

const listingId = computed(() => Number(route.params.id))

const getDepotLabel = (depot: DepotType) => {
  const labels: Record<DepotType, string> = {
    HOME: 'Domicile',
    PUBLIC_PLACE: 'Lieu public',
    DEPOT: 'Point de dépôt',
  }
  return labels[depot]
}

const getTimeslotLabel = (timeslot: TimeslotType) => {
  const labels: Record<TimeslotType, string> = {
    MORNING: 'Matin',
    AFTERNOON: 'Après-midi',
    EVENING: 'Soirée',
    WEEKEND: 'Week-end',
  }
  return labels[timeslot]
}

const breadcrumbItems = computed<BreadcrumbItem[]>(() => [
  { label: 'Accueil', to: '/', icon: 'fa-regular fa-house' },
  { label: 'Catalogue', to: '/catalog' },
  { label: listingStore.currentListing?.title || 'Chargement...' },
])

const statusLabel = computed(() => {
  if (!listingStore.currentListing) return ''
  return listingStore.currentListing.status === 'ACTIVE' ? 'Disponible' : 'Indisponible'
})

const ownerFullName = computed(() => {
  if (!listingStore.currentListing) return ''
  return `${listingStore.currentListing.owner.firstName} ${listingStore.currentListing.owner.lastName}`
})

const ownerInitials = computed(() => {
  if (!listingStore.currentListing) return ''
  return `${listingStore.currentListing.owner.firstName[0]}`
})

const depotsSummary = computed(() => {
  if (!listingStore.currentListing || listingStore.currentListing.depots.length === 0)
    return 'Aucun point de rendez-vous défini'
  const labels = listingStore.currentListing.depots.map((d) => getDepotLabel(d).toLowerCase())
  if (labels.length === 1) return labels[0]
  if (labels.length === 2) return `${labels[0]} ou ${labels[1]}`
  return `${labels.slice(0, -1).join(', ')} ou ${labels[labels.length - 1]}`
})

const timeslotsSummary = computed(() => {
  if (!listingStore.currentListing || listingStore.currentListing.timeslots.length === 0)
    return 'Aucun créneau défini'
  const labels = listingStore.currentListing.timeslots.map((t) => getTimeslotLabel(t).toLowerCase())
  if (labels.length === 1) return labels[0]
  if (labels.length === 2) return `${labels[0]} ou ${labels[1]}`
  return `${labels.slice(0, -1).join(', ')} ou ${labels[labels.length - 1]}`
})

const listingCreatedAgo = computed(() =>
  listingStore.currentListing
    ? formatRelativeDate(listingStore.currentListing.createdAt).toLowerCase()
    : ''
)

const isOwner = computed(() => {
  if (!authStore.user || !listingStore.currentListing) return false
  return String(listingStore.currentListing.owner.id) === String(authStore.user.userId)
})

onMounted(async () => {
  try {
    await listingStore.fetchListing(listingId.value)
    await Promise.all([
      listingStore.fetchSimilarListings(listingId.value, 4),
      unavailabilityStore.fetchAllUnavailabilities(listingId.value),
    ])
  } catch (e) {
    console.error('Failed to load listing:', e)
  }
})
</script>

<template>
  <div class="max-w-7xl mx-auto px-6 py-8">
    <Breadcrumb :items="breadcrumbItems" class="mb-8" />

    <!-- Cas chargement -->
    <div v-if="listingStore.loading" class="flex items-center justify-center py-20">
      <i class="fa-solid fa-spinner fa-spin text-5xl text-accent-500"></i>
    </div>

    <!-- Cas erreur -->
    <div
      v-else-if="listingStore.error"
      class="bg-danger-400/20 border-2 border-danger-500 rounded-2xl p-6"
    >
      <div class="flex items-start gap-3">
        <i class="fa-regular fa-circle-exclamation text-danger-500 text-xl"></i>
        <div>
          <h3 class="font-semibold text-danger-700 mb-1">Erreur de chargement</h3>
          <p class="text-danger-600">{{ listingStore.error }}</p>
        </div>
      </div>
    </div>

    <!-- Contenu principal -->
    <div v-else-if="listingStore.currentListing" class="grid grid-cols-1 lg:grid-cols-3 gap-6">
      <!-- Colonne gauche (2/3) - Galerie + Description + Préférences -->
      <div class="lg:col-span-2 space-y-6">
        <ImageGallery :photos="listingStore.currentListing.photos" />

        <!-- Section Description -->
        <div class="bg-white rounded-2xl shadow-sm p-6">
          <div class="flex items-center gap-2 mb-4">
            <div class="w-1 h-8 bg-accent-600 rounded-full"></div>
            <h2 class="text-2xl font-bold text-text-darker">Description</h2>
          </div>
          <p class="text-text-light leading-relaxed whitespace-pre-wrap">
            {{ listingStore.currentListing.details }}
          </p>
        </div>

        <!-- Section Préférences de l'échange -->
        <div class="bg-white rounded-2xl shadow-sm p-6">
          <div class="flex items-center gap-2 mb-6">
            <div class="w-1 h-8 bg-text-disabled rounded-full"></div>
            <h2 class="text-2xl font-bold text-text-darker">Préférences de l'échange</h2>
          </div>

          <div class="gap-8 flex flex-col md:flex-row">
            <!-- Points de rendez-vous -->
            <div class="flex items-center gap-4 w-full">
              <div
                class="shrink-0 size-16 rounded-2xl bg-info-500/10 flex items-center justify-center"
              >
                <i class="fa-regular fa-location-dot text-info-500 text-2xl"></i>
              </div>
              <div>
                <h3 class="text-sm font-bold text-text-darker uppercase tracking-wide mb-2">
                  Point de rendez-vous
                </h3>
                <p class="text-text-dark capitalize">{{ depotsSummary }}</p>
              </div>
            </div>

            <!-- Créneaux préférés -->
            <div class="flex items-center gap-4 w-full">
              <div
                class="shrink-0 size-16 rounded-2xl bg-primary-10 flex items-center justify-center"
              >
                <i class="fa-regular fa-clock text-primary-500 text-2xl"></i>
              </div>
              <div>
                <h3 class="text-sm font-bold text-text-darker uppercase tracking-wide mb-2">
                  Créneaux préférés
                </h3>
                <p class="text-text-dark capitalize">{{ timeslotsSummary }}</p>
              </div>
            </div>
          </div>
        </div>
      </div>

      <!-- Colonne droite (1/3) - Info annonce + Propriétaire -->
      <div class="bg-white rounded-2xl shadow-sm self-start">
        <!-- Titre + Tags -->
        <div class="p-6">
          <!-- Titre avec checkmark -->
          <div class="flex items-start justify-between gap-4 mb-3">
            <h1 class="text-3xl font-bold text-text-darker flex-1">
              {{ listingStore.currentListing.title }}
            </h1>
            <i class="fa-regular fa-badge-check text-accent-500 text-3xl shrink-0"></i>
          </div>

          <!-- Date de mise en ligne -->
          <div class="text-text-light mb-4">
            Mise en ligne {{ listingCreatedAgo }}
          </div>

          <!-- Tags -->
          <div class="flex flex-wrap gap-2">
            <Tag shade="primary" class="rounded-sm text-sm">
              {{ statusLabel }}
            </Tag>
            <Tag shade="transparent" class="rounded-sm text-sm">
              {{ listingStore.currentListing.category.label }}
            </Tag>
          </div>
        </div>

        <!-- Propriétaire -->
        <div class="bg-bg-500 border-y border-text-disabled">
          <RouterLink
            :to="`/profile/${listingStore.currentListing.owner.id}`"
            class="flex items-center gap-4 p-6 group"
          >
            <!-- Avatar -->
            <div class="shrink-0">
              <div
                v-if="listingStore.currentListing.owner.avatarPhotoUrl"
                class="size-14 rounded-full overflow-hidden"
              >
                <img
                  :src="listingStore.currentListing.owner.avatarPhotoUrl"
                  :alt="ownerFullName"
                  class="w-full h-full object-cover"
                />
              </div>
              <div
                v-else
                class="size-14 rounded-full bg-accent-500 text-white flex items-center justify-center text-lg font-bold ring-2 ring-accent-200"
              >
                {{ ownerInitials }}
              </div>
            </div>

            <!-- Infos -->
            <div class="flex-1 min-w-0">
              <p
                class="font-semibold text-text-darker group-hover:text-accent-600 transition-colors mb-0.5"
              >
                {{ ownerFullName }}
              </p>
              <div class="flex items-center gap-1 text-primary-500">
                <i class="fa-regular fa-star text-sm"></i>
                <span class="text-text-light text-sm">
                  {{ listingStore.currentListing.owner.averageRating != null ? listingStore.currentListing.owner.averageRating.toFixed(1) : '—' }}
                </span>
              </div>
            </div>

            <!-- Icône -->
            <i
              class="fa-regular fa-chevron-right text-text-light group-hover:text-accent-500 transition-colors"
            ></i>
          </RouterLink>
        </div>

        <ListingAvailabilitySection
          :listing-id="listingId"
          :owner-first-name="listingStore.currentListing.owner.firstName"
          :owner-last-name="listingStore.currentListing.owner.lastName"
          :is-owner="isOwner"
        />
      </div>
    </div>

    <!-- Divider -->
    <div class="w-full h-px bg-text-disabled my-8"></div>

    <!-- Section Annonces similaires -->
    <div v-if="listingStore.similarListings.length > 0" class="mb-8">
      <h2 class="text-2xl font-bold text-text-darker mb-6">Annonces similaires</h2>
      <div class="flex gap-4 overflow-x-auto pb-4" style="scrollbar-width: thin">
        <div
          v-for="similarListing in listingStore.similarListings"
          :key="similarListing.id"
          class="shrink-0 w-72"
        >
          <SimilarProductCard
            :link="`/listings/${similarListing.id}`"
            :title="similarListing.title"
            :product-image-url="similarListing.photos[0]?.url ?? ''"
            :status="similarListing.status === 'ACTIVE' ? 'Disponible' : 'Indisponible'"
            :distance="
              similarListing.distanceKm ? `${similarListing.distanceKm.toFixed(1)} km` : 'N/A'
            "
            :district="'Amiens'"
          />
        </div>
      </div>
    </div>
  </div>
</template>
