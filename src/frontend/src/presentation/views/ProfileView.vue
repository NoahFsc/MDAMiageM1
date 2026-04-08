<script setup lang="ts">
import { computed, ref } from 'vue'
import { useProfile } from '@/composables/useProfile'
import Breadcrumb from '@/presentation/components/commons/Breadcrumb.vue'
import ProfileHeader from '@/presentation/components/profile/ProfileHeader.vue'
import ProfileListSection from '@/presentation/components/commons/ProfileListSection.vue'
import ProductCard from '@/presentation/components/cards/ProductCard.vue'
import ReviewCard from '@/presentation/components/cards/ReviewCard.vue'
import DeleteModal from '@/presentation/components/modals/DeleteModal.vue'
import type { Listing } from '@/domain/entities/Listing'
import type { DropdownItem } from '@/presentation/components/commons/DropdownMenu.vue'
import { useListingStore } from '@/stores/listingStore'
import { useAppToast } from '@/composables/useAppToast'
import { formatRelativeDate } from '@/utils/formatDate'

const {
  isOwnProfile, displayUser, allListings, allReviews,
  breadcrumbItems, contactLoading, contactUser,
  publicLoading, publicError, userStoreError, authStore,
} = useProfile()

const listingStore = useListingStore()
const toast = useAppToast()

// Recherche & pagination annonces
const annonceSearch = ref('')
const PAGE_SIZE = 6
const annoncePage = ref(1)
const avisPage = ref(1)

const filteredListings = computed(() => {
  const q = annonceSearch.value.toLowerCase().trim()
  return q
    ? allListings.value.filter((l) => l.title.toLowerCase().includes(q) || l.details.toLowerCase().includes(q))
    : allListings.value
})
const paginatedListings = computed(() =>
  filteredListings.value.slice((annoncePage.value - 1) * PAGE_SIZE, annoncePage.value * PAGE_SIZE),
)
const totalListingPages = computed(() => Math.max(1, Math.ceil(filteredListings.value.length / PAGE_SIZE)))

function onSearchChange(val: string) {
  annonceSearch.value = val
  annoncePage.value = 1
}

// Tags & menu
const statusMap: Record<string, { label: string; shade: 'primary' | 'danger' | 'neutral' }> = {
  ACTIVE: { label: 'DISPONIBLE', shade: 'primary' },
  PENDING: { label: 'EN ATTENTE', shade: 'neutral' },
  BLOCKED: { label: 'BLOQUEE', shade: 'danger' },
}

const deleteReasons = [
  { value: 'no_longer_available', label: 'Fin de partage' },
  { value: 'error', label: 'Erreur' },
  { value: 'other', label: 'Autre' },
]
type Tag = { label: string; shade?: 'primary' | 'success' | 'danger' | 'neutral' | 'accent' | 'transparent' }

function getListingTags(listing: Listing): Tag[] {
  const tags: Tag[] = []
  const s = listing.status ? statusMap[listing.status] : undefined
  if (s) tags.push(s)
  else if (listing.status) tags.push({ label: listing.status, shade: 'neutral' })
  if (listing.type === 'CLASSIC' && listing.category?.label === 'Service')
    tags.push({ label: 'SERVICE', shade: 'accent' })
  return tags
}

function getListingMenuItems(listingId: number): DropdownItem[] {
  return [
    { label: 'Modifier', icon: 'fa-regular fa-pencil', to: `/listings/${listingId}/edit` },
    { label: 'Supprimer', icon: 'fa-regular fa-trash', variant: 'danger', action: () => openDelete(listingId) },
  ]
}

// Modale suppression
const showDelete = ref(false)
const deleteId = ref<number | null>(null)
const deleteLoading = ref(false)

function openDelete(id: number) { deleteId.value = id; showDelete.value = true }
function closeDelete() { showDelete.value = false; deleteId.value = null }

async function confirmDelete() {
  if (!deleteId.value) return
  deleteLoading.value = true
  try {
    const title = listingStore.listings.find((l) => l.id === deleteId.value)?.title ?? ''
    await listingStore.deleteListing(deleteId.value)
    toast.success('Succès !', `L'annonce ${title} a été supprimée avec succès.`)
    closeDelete()
  } catch {
    toast.error('Erreur', "Impossible de supprimer l'annonce.")
  } finally {
    deleteLoading.value = false
  }
}
</script>

<template>
  <div class="p-6">
    <!-- Erreur -->
    <div
      v-if="(isOwnProfile && userStoreError) || (!isOwnProfile && publicError)"
      class="mt-4 md:mt-6 bg-white rounded-2xl border border-danger-500/30 p-8 text-center text-danger-500"
    >
      <i class="fas fa-circle-exclamation text-3xl mb-3" />
      <p class="font-medium">Impossible de charger le profil.</p>
      <p class="text-sm text-text-light mt-1">{{ isOwnProfile ? userStoreError : publicError }}</p>
    </div>

    <!-- Skeleton -->
    <div v-else-if="!isOwnProfile && publicLoading" class="mt-4 md:mt-8 flex flex-col gap-6">
      <div class="bg-white rounded-2xl h-40 animate-pulse" />
      <div class="bg-white rounded-2xl h-64 animate-pulse" />
    </div>

    <template v-else-if="displayUser">
      <Breadcrumb :items="breadcrumbItems" />

      <ProfileHeader
        :user="displayUser"
        :is-own-profile="isOwnProfile"
        :has-listings="authStore.isAuthenticated && allListings.length > 0"
        :contact-loading="contactLoading"
        class="mt-4 md:mt-8"
        @contact="contactUser"
      />

      <!-- Annonces -->
      <ProfileListSection
        v-model:current-page="annoncePage"
        :search-model="annonceSearch"
        :title="isOwnProfile ? 'Mes annonces' : 'Annonces'"
        :show-search="true"
        search-placeholder="Rechercher une annonce"
        empty-icon="fa-solid fa-plus"
        empty-title="Aucune annonce"
        empty-subtitle="Aucune annonce pour le moment."
        :is-empty="filteredListings.length === 0"
        :total-pages="totalListingPages"
        :total-count="filteredListings.length"
        :page-size="PAGE_SIZE"
        class="mt-8"
        @update:search-model="onSearchChange"
      >
        <div class="grid grid-cols-1 sm:grid-cols-2 lg:grid-cols-3 gap-4">
          <ProductCard
            v-for="listing in paginatedListings"
            :key="listing.id"
            :link="`/listings/${listing.id}`"
            :title="listing.title"
            :description="listing.details"
            :product-image-url="listing.photos[0]?.url ?? ''"
            :tags="getListingTags(listing)"
            :user-name="`${listing.owner.firstName} ${listing.owner.lastName.charAt(0)}.`"
            :user-profile-picture-url="listing.owner.avatarPhotoUrl"
            :menu-items="isOwnProfile ? getListingMenuItems(listing.id) : undefined"
            :distance="listing.category.label"
          />
        </div>
      </ProfileListSection>

      <!-- Avis -->
      <ProfileListSection
        v-model:current-page="avisPage"
        title="Avis"
        :show-search="false"
        empty-icon="fa-regular fa-face-frown"
        empty-title="Aucun avis pour le moment"
        empty-subtitle="Complétez avec succès votre première prestation pour recevoir un avis."
        :is-empty="allReviews.length === 0"
        :total-pages="1"
        :total-count="allReviews.length"
        title-pill-class="bg-accent-500"
        class="mt-8"
      >
        <div class="grid grid-cols-1 sm:grid-cols-2 lg:grid-cols-3 gap-4">
          <ReviewCard
            v-for="review in allReviews"
            :key="review.bookingId"
            :rating="review.note ?? 0"
            :review="review.comment ?? ''"
            :user-name="review.borrower?.username || '...'"
            :user-profile-picture-url="review.borrower?.avatarPhotoUrl || ''"
            :time-ago="review.reviewDate ? formatRelativeDate(review.reviewDate) : ''"
            :link="`/listings/${review.listingId}`"
          />
        </div>
      </ProfileListSection>
    </template>

    <DeleteModal
      v-if="isOwnProfile"
      :is-open="showDelete"
      :title="listingStore.listings.find((l) => l.id === deleteId)?.title ?? ''"
      :loading="deleteLoading"
      :reasons="deleteReasons"
      :require-reason="true"
      @close="closeDelete"
      @confirm="confirmDelete"
    />
  </div>
</template>
