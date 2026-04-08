<script setup lang="ts">
import { ref, computed, onMounted } from 'vue'
import { useRouter } from 'vue-router'
import Button from '@/presentation/components/commons/Button.vue'
import HeroSearchBar from '@/presentation/components/commons/HeroSearchBar.vue'
import ProductCard from '@/presentation/components/cards/ProductCard.vue'
import { listingDAO } from '@/api/ListingDAOImpl'
import type { Listing } from '@/domain/entities/Listing'
import AmiensImg from '@/assets/images/Amiens.webp'

const router = useRouter()
const recentListings = ref<Listing[]>([])
const loadingListings = ref(false)
type Tab = 'all' | 'material' | 'service'
const activeTab = ref<Tab>('all')

const tabs: { key: Tab; label: string }[] = [
  { key: 'all', label: 'Tout' },
  { key: 'material', label: 'Matériel' },
  { key: 'service', label: 'Services' },
]

const displayedListings = computed(() => {
  let filtered = recentListings.value
  if (activeTab.value === 'material') filtered = filtered.filter((l) => l.type === 'CLASSIC')
  if (activeTab.value === 'service') filtered = filtered.filter((l) => l.type === 'SEARCH')
  return filtered.slice(0, 3)
})

async function fetchRecentListings() {
  loadingListings.value = true
  try {
    const result = await listingDAO.search({ pageSize: 50, sortBy: 'date_desc' })
    recentListings.value = result.items
  } catch {
    recentListings.value = []
  } finally {
    loadingListings.value = false
  }
}

function handleSearch(query: string) {
  router.push({ name: 'catalog', query: query ? { q: query } : {} })
}

function getTags(listing: Listing): { label: string; shade?: 'primary' | 'accent' | 'danger' | 'success' | 'neutral' | 'transparent' }[] {
  if (listing.type === 'SEARCH') return [{ label: 'SERVICE', shade: 'accent' }]
  return [{ label: 'DISPONIBLE', shade: 'primary' }]
}

function getFirstPhotoUrl(listing: Listing): string {
  if (!listing.photos || listing.photos.length === 0) return ''
  return [...listing.photos].sort((a, b) => a.index - b.index)[0]?.url ?? ''
}

function getOwnerName(listing: Listing): string {
  return `${listing.owner.firstName} ${listing.owner.lastName.charAt(0)}.`
}

function getDistance(listing: Listing): string {
  if (listing.distanceKm == null) return ''
  const meters = Math.round(listing.distanceKm * 1000)
  if (meters === 0) return 'Proche'
  return listing.distanceKm < 1 ? `${meters} m` : `${listing.distanceKm.toFixed(1)} km`
}

onMounted(() => {
  fetchRecentListings()
})
</script>

<template>
  <!-- ========== HERO + CTA ========== -->
  <section class="w-screen relative left-1/2 -translate-x-1/2 overflow-hidden bg-radial-[at_75%_10%] from-primary-600/10 via-white to-accent-600/5">
    <div class="mx-auto max-w-7xl px-6 pt-14 md:pt-20 pb-10 flex flex-col gap-16">

      <div class="flex flex-col md:flex-row items-center gap-10 md:gap-16">
        <!-- Texte + searchbar -->
        <div class="flex-1 flex flex-col gap-5">
          <h1 class="text-4xl md:text-5xl font-bold leading-tight">
            <span class="text-accent-600">Partagez plus,</span><br />
            <span class="text-accent-400">Vivez mieux à Amiens.</span>
          </h1>
          <p class="text-text-darker font-medium text-base max-w-md">
            La plateforme solidaire pour prêter des outils, échanger des compétences et renforcer le lien social entre voisins amiénois.
          </p>
          <HeroSearchBar class="mt-1" @search="handleSearch" />
        </div>

        <!-- Image Amiens — masquée sur mobile -->
        <div class="hidden md:flex flex-1 relative justify-end">
          <div class="relative w-full max-w-md">
            <img
              :src="AmiensImg"
              alt="Cathédrale d'Amiens"
              class="w-full rounded-2xl object-cover object-bottom shadow-lg aspect-4/3 ring-4 ring-white"
            />
            <!-- Badge flottant -->
            <div class="absolute -bottom-4 left-4 bg-white rounded-xl shadow-md px-4 py-2 flex items-center gap-2">
              <div class="w-8 h-8 bg-primary-10 rounded-full flex items-center justify-center">
                <i class="fa-regular fa-handshake text-primary-600" />
              </div>
              <div class="flex flex-col">
                <span class="text-xs font-semibold text-text-darker">100% Gratuit</span>
                <span class="text-xs text-text-lighter">Entre particuliers</span>
              </div>
            </div>
          </div>
        </div>
      </div>

      <!-- CTA dépôt d'annonce -->
      <div class="bg-accent-600 rounded-3xl px-8 py-6 flex flex-col sm:flex-row items-start sm:items-center justify-between gap-4">
        <div class="flex flex-col gap-1">
          <p class="text-white font-bold text-xl">Vous avez un objet qui dort dans un placard ?</p>
          <p class="text-white/70">Donnez-lui une seconde vie en le prêtant à un voisin.</p>
        </div>
        <Button variant="fill" shade="primary" as="RouterLink" :to="{ name: 'listing-type' }" class="whitespace-nowrap shrink-0 font-bold h-12 flex items-center">
          Déposer une annonce rapide
        </Button>
      </div>
    </div>
  </section>

  <!-- ========== IMPACT À AMIENS ========== -->
  <section class="mx-auto px-6 py-8 flex flex-col gap-6 my-16">
    <!-- Titre -->
    <div class="flex items-center gap-3">
      <div class="w-1.5 h-7 bg-primary-500 rounded-full" />
      <h2 class="text-2xl font-bold text-text-darker">Impact à Amiens</h2>
    </div>

    <!-- Bento grid -->
    <div class="grid grid-cols-1 md:grid-cols-2 gap-4">
      <!-- Colonne gauche : 2 stat cards -->
      <div class="flex flex-col gap-4">
        <div class="bg-bg-beige rounded-2xl p-8 flex flex-col items-center justify-center gap-2 flex-1">
          <i class="fa-regular fa-people-group text-3xl text-accent-500" />
          <span class="text-4xl font-bold text-text-darker">1 240</span>
          <span class="text-xs font-semibold text-text-lighter tracking-widest uppercase">Voisins inscrits</span>
        </div>
        <div class="bg-bg-beige/30 rounded-2xl p-8 flex flex-col items-center justify-center gap-2 flex-1">
          <i class="fa-regular fa-cube text-3xl text-primary-500" />
          <span class="text-4xl font-bold text-text-darker">850+</span>
          <span class="text-xs font-semibold text-text-lighter tracking-widest uppercase">Objets partagés</span>
        </div>
      </div>

      <!-- Colonne droite : card verte -->
      <div class="bg-accent-500 rounded-2xl p-8 flex flex-col justify-end gap-4 relative overflow-hidden min-h-65">
        <div class="absolute -top-10 -right-10 w-48 h-48 rounded-full bg-white/20" />
        <span class="relative bg-white/20 text-white text-xs font-medium px-3 py-1 rounded-full self-start">
          Économie circulaire
        </span>
        <h3 class="relative text-2xl md:text-3xl font-bold text-white leading-snug">
          Ensemble, nous avons économisé environ 45&nbsp;000€
        </h3>
        <p class="relative text-white/70 text-sm max-w-sm">
          En empruntant au lieu d'acheter neuf, la communauté d'Amiens réduit les déchets et préserve le pouvoir d'achat.
        </p>
        <a href="#" class="relative text-primary-500 font-medium text-sm flex items-center gap-1 hover:text-primary-400 transition-colors w-fit">
          Voir les détails de l'impact
          <i class="fa-solid fa-arrow-right text-xs" />
        </a>
      </div>
    </div>
  </section>

  <!-- ========== AJOUTS RÉCENTS ========== -->
  <section class="mx-auto px-6 pb-16 flex flex-col gap-6">
    <!-- En-tête + onglets -->
    <div class="flex flex-col sm:flex-row sm:items-end justify-between gap-4">
      <div class="flex flex-col gap-1">
        <div class="flex items-center gap-3">
          <div class="w-1.5 h-7 bg-accent-500 rounded-full" />
          <h2 class="text-2xl font-bold text-text-darker">Ajouts récents</h2>
        </div>
        <p class="text-text-lighter text-sm pl-4">Découvrez ce que vos voisins proposent près de chez vous</p>
      </div>

      <div class="flex items-center gap-2">
        <Button
          v-for="tab in tabs"
          :key="tab.key"
          variant="chip"
          shade="neutral"
          :class="activeTab === tab.key ? 'bg-accent-500! text-white! border-accent-500!' : ''"
          @click="activeTab = tab.key"
        >
          {{ tab.label }}
        </Button>
      </div>
    </div>

    <div v-if="loadingListings" class="grid grid-cols-1 sm:grid-cols-2 md:grid-cols-4 gap-4">
      <div v-for="n in 4" :key="n" class="bg-white rounded-2xl h-64 animate-pulse" />
    </div>

    <!-- Grille : résultats + card voir plus -->
    <div v-else class="grid grid-cols-1 sm:grid-cols-2 md:grid-cols-4 gap-4">
      <ProductCard
        v-for="listing in displayedListings"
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

      <RouterLink
        :to="{ name: 'catalog' }"
        class="bg-gray-100 border-2 border-dashed border-text-disabled rounded-2xl flex flex-col items-center justify-center gap-3 p-6 hover:brightness-95 transition-all min-h-50"
      >
        <div class="size-16 rounded-full bg-white flex items-center justify-center">
          <i class="fa-solid fa-plus text-text-darker text-xl" />
        </div>
        <div class="flex flex-col items-center gap-1 text-center">
          <span class="font-semibold text-text-darker">Voir plus</span>
          <span class="text-xs text-text-lighter">Parcourir toutes les annonces à Amiens</span>
        </div>
      </RouterLink>
    </div>
  </section>
</template>
