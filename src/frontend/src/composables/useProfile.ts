import { computed, ref, onMounted } from 'vue'
import { useRoute, useRouter } from 'vue-router'
import type { BreadcrumbItem } from '@/presentation/components/commons/Breadcrumb.vue'
import type { PublicUser } from '@/domain/entities/User'
import type { Listing } from '@/domain/entities/Listing'
import type { UserReview } from '@/domain/entities/Booking'
import { useUserStore } from '@/stores/userStore'
import { useListingStore } from '@/stores/listingStore'
import { useBookingStore } from '@/stores/bookingStore'
import { useAuthStore } from '@/stores/authStore'
import { useConversationStore } from '@/stores/conversationStore'
import { useAppToast } from '@/composables/useAppToast'
import { userDAO } from '@/api/UserDAOImpl'
import { listingDAO } from '@/api/ListingDAOImpl'
import { bookingDAO } from '@/api/BookingDAOImpl'

export function useProfile() {
  const route = useRoute()
  const router = useRouter()
  const userStore = useUserStore()
  const listingStore = useListingStore()
  const bookingStore = useBookingStore()
  const authStore = useAuthStore()
  const conversationStore = useConversationStore()
  const toast = useAppToast()

  // Mode : propre profil vs profil public
  const routeId = computed(() => (route.params.id ? Number(route.params.id) : null))
  const isOwnProfile = computed(
    () => !routeId.value || routeId.value === Number(authStore.user?.userId),
  )

  // Données du profil public
  const publicUser = ref<PublicUser | null>(null)
  const publicListings = ref<Listing[]>([])
  const publicReviews = ref<UserReview[]>([])
  const publicLoading = ref(false)
  const publicError = ref<string | null>(null)

  // Données unifiées
  const displayUser = computed<PublicUser | null>(() =>
    isOwnProfile.value ? (userStore.user as PublicUser | null) : publicUser.value,
  )
  const allListings = computed<Listing[]>(() =>
    isOwnProfile.value ? listingStore.listings : publicListings.value,
  )
  const allReviews = computed<UserReview[]>(() =>
    isOwnProfile.value ? bookingStore.userReviews : publicReviews.value,
  )

  const breadcrumbItems = computed<BreadcrumbItem[]>(() => {
    const label = isOwnProfile.value
      ? 'Espace personnel'
      : displayUser.value
        ? `${displayUser.value.firstName} ${displayUser.value.lastName}`
        : 'Profil'
    return [{ label: 'Accueil', to: '/', icon: 'fa-regular fa-house' }, { label }]
  })

  const initials = computed(() => displayUser.value?.firstName.charAt(0).toUpperCase() ?? '?')

  // Bouton Contacter
  const contactLoading = ref(false)
  async function contactUser() {
    const firstListing = allListings.value[0]
    if (!firstListing) return
    contactLoading.value = true
    try {
      const conv = await conversationStore.getOrCreateByListing(firstListing.id)
      router.push({ path: '/inbox', query: { conversation: String(conv.id) } })
    } catch {
      toast.error('Erreur', "Impossible d'ouvrir la conversation.")
    } finally {
      contactLoading.value = false
    }
  }

  onMounted(async () => {
    // Rediriger vers /profile si on consulte son propre id
    if (routeId.value && isOwnProfile.value) {
      router.replace({ name: 'profile' })
      return
    }

    if (isOwnProfile.value) {
      listingStore.fetchMyListings()
      if (userStore.user) bookingStore.fetchUserReviews(userStore.user.id)
    } else {
      const id = routeId.value!
      publicLoading.value = true
      publicError.value = null
      try {
        const [u, l, r] = await Promise.all([
          userDAO.getById(id),
          listingDAO.getByUserId(id),
          bookingDAO.getUserReviews(id),
        ])
        publicUser.value = u
        publicListings.value = l
        publicReviews.value = r
      } catch {
        publicError.value = 'Impossible de charger ce profil.'
      } finally {
        publicLoading.value = false
      }
    }
  })

  return {
    isOwnProfile,
    displayUser,
    allListings,
    allReviews,
    breadcrumbItems,
    initials,
    contactLoading,
    contactUser,
    publicLoading,
    publicError,
    userStoreError: computed(() => userStore.error),
    authStore,
  }
}
