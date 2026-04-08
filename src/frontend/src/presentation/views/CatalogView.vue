<script setup lang="ts">
import { ref, computed, watch, onMounted } from 'vue'
import { useRoute, useRouter } from 'vue-router'
import SearchFilter from '@/presentation/components/catalog/SearchFilter.vue'
import ProductCard from '@/presentation/components/cards/ProductCard.vue'
import Pagination from '@/presentation/components/commons/Pagination.vue'
import { listingDAO } from '@/api/ListingDAOImpl'
import { categoryDAO } from '@/api/CategoryDAOImpl'
import type { Listing } from '@/domain/entities/Listing'
import type { Category } from '@/domain/entities/Category'

const route = useRoute()
const router = useRouter()

const categories = ref<Category[]>([])

async function fetchCategories() {
  try {
    categories.value = await categoryDAO.getAll()
  } catch {
    categories.value = []
  }
}

const search = computed({
  get: () => (route.query.q as string) ?? '',
  set: (v) => updateQuery({ q: v || undefined }),
})

const categoryId = computed({
  get: () => (route.query.categorie ? Number(route.query.categorie) : null),
  set: (v) => updateQuery({ categorie: v ?? undefined }),
})

const sort = computed({
  get: () => (route.query.tri as string) ?? 'date_desc',
  set: (v) => updateQuery({ tri: v === 'date_desc' ? undefined : v }),
})

function updateQuery(patch: Record<string, string | number | undefined>) {
  router.replace({ query: { ...route.query, ...patch } })
}

const listings = ref<Listing[]>([])
const loading = ref(false)
const error = ref<string | null>(null)

const currentPage = ref(1)
const totalPages  = ref(1)
const totalCount  = ref(0)
const PAGE_SIZE   = 12
async function fetchListings() {
  loading.value = true
  error.value = null
  try {
    const result = await listingDAO.search({
      q: search.value || undefined,
      categoryId: categoryId.value ?? undefined,
      sortBy: sort.value,
      page: currentPage.value,
      pageSize: PAGE_SIZE,
    })
    listings.value   = result.items
    totalPages.value  = result.totalPages
    totalCount.value  = result.totalCount
  } catch {
    error.value = 'Erreur lors de la récupération des annonces.'
    listings.value   = []
    totalPages.value  = 1
    totalCount.value  = 0
  } finally {
    loading.value = false
  }
}

function getTags(listing: Listing): { label: string; shade?: 'primary' | 'accent' | 'danger' | 'success' | 'neutral' | 'transparent' }[] {
  const tags: { label: string; shade?: 'primary' | 'accent' | 'danger' | 'success' | 'neutral' | 'transparent' }[] = []
  if (listing.type === 'SEARCH') {
    tags.push({ label: 'SERVICE', shade: 'accent' })
  } else {
    tags.push({ label: 'DISPONIBLE', shade: 'primary' })
  }
  if (listing.type === 'CLASSIC' && listing.category.label === 'Service') {
    tags.push({ label: 'SERVICE', shade: 'accent' })
  }
  return tags
}

function getFirstPhotoUrl(listing: Listing): string {
  if (!listing.photos || listing.photos.length === 0) return ''
  const sorted = [...listing.photos].sort((a, b) => a.index - b.index)
  return sorted[0]?.url ?? ''
}

function getOwnerName(listing: Listing): string {
  return `${listing.owner.firstName} ${listing.owner.lastName}`
}

function getDistance(listing: Listing): string {
  if (listing.distanceKm == null) return ''
  const meters = Math.round(listing.distanceKm * 1000)
  if (meters === 0) return 'Proche'
  return listing.distanceKm < 1
    ? `${meters} m`
    : `${listing.distanceKm.toFixed(1)} km`
}

let searchTimer: ReturnType<typeof setTimeout>

watch(search, () => {
  clearTimeout(searchTimer)
  searchTimer = setTimeout(() => {
    currentPage.value = 1
    fetchListings()
  }, 350)
})

watch(categoryId, () => {
  currentPage.value = 1
  fetchListings()
})

watch(sort, () => {
  currentPage.value = 1
  fetchListings()
})

watch(currentPage, () => {
  fetchListings()
})

onMounted(() => {
  fetchCategories()
  fetchListings()
})
</script>

<template>
  <div class="mx-auto max-w-7xl px-6 py-6 flex flex-col gap-6">
    <!-- Filtres -->
    <SearchFilter
      :model-search="search"
      :selected-category-id="categoryId"
      :selected-sort="sort"
      :categories="categories"
      @update:model-search="(v) => (search = v)"
      @update:selected-category-id="(v) => (categoryId = v)"
      @update:selected-sort="(v) => (sort = v)"
    />

    <!-- État de chargement -->
    <div v-if="loading" class="grid grid-cols-1 sm:grid-cols-2 md:grid-cols-3 xl:grid-cols-4 gap-5">
      <div
        v-for="n in 8"
        :key="n"
        class="bg-white rounded-2xl h-64 animate-pulse"
      />
    </div>

    <!-- Erreur -->
    <div
      v-else-if="error"
      class="flex flex-col items-center justify-center py-20 gap-3 text-center"
    >
      <i class="fa-regular fa-circle-exclamation text-4xl text-danger-400" />
      <p class="text-text-dark font-medium">{{ error }}</p>
      <button class="text-sm text-accent-500 hover:underline cursor-pointer" @click="fetchListings">
        Réessayer
      </button>
    </div>

    <!-- Résultats vides -->
    <div
      v-else-if="listings.length === 0"
      class="flex flex-col items-center justify-center py-24 gap-4 text-center"
    >
      <i class="fa-regular fa-magnifying-glass text-5xl text-text-disabled" />
      <p class="text-lg font-semibold text-text-darker">Aucune annonce trouvée</p>
      <p class="text-sm text-text-lighter max-w-sm">
        Essayez de modifier vos filtres ou votre recherche.
      </p>
    </div>

    <!-- Grille de résultats -->
    <div v-else class="flex flex-col gap-4">
      <div class="grid grid-cols-1 sm:grid-cols-2 md:grid-cols-3 xl:grid-cols-4 gap-5">
        <ProductCard
          v-for="listing in listings"
          :key="listing.id"
          :link="`/listings/${listing.id}`"
          :title="listing.title"
          :description="listing.details"
          :product-image-url="getFirstPhotoUrl(listing)"
          :tags="getTags(listing)"
          :user-name="getOwnerName(listing)"
          :user-profile-picture-url="listing.owner.avatarPhotoUrl"
          :distance="getDistance(listing)"
        />
      </div>
    </div>
    <Pagination
      :total-pages="totalPages"
      :total-count="totalCount"
      :current-page="currentPage"
      :page-size="PAGE_SIZE"
      class="mt-4"
      @update:current-page="(p) => (currentPage = p)"
    />
  </div>
</template>
