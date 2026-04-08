import { defineStore } from 'pinia'
import { ref } from 'vue'
import { listingDAO } from '@/api/ListingDAOImpl'
import { useUnavailabilityStore } from '@/stores/unavailabilityStore'
import { groupConsecutiveDates, findUnavailabilityIdsForDates } from '@/utils/dateRanges'
import type { Listing, ListingType, DepotType, TimeslotType } from '@/domain/entities/Listing'

export interface ListingDraft {
  title: string
  details: string
  type: ListingType
  photos: File[]
  depots: DepotType[]
  timeslots: TimeslotType[]
  unavailableDates: string[]
}

export const useListingStore = defineStore('listing', () => {
  const listings = ref<Listing[]>([])
  const currentListing = ref<Listing | null>(null)
  const similarListings = ref<Listing[]>([])
  const loading = ref(false)
  const error = ref<string | null>(null)

  // Brouillon temporaire pour le flux de création
  const draft = ref<ListingDraft | null>(null)

  const fetchMyListings = async () => {
    loading.value = true
    error.value = null
    try {
      listings.value = await listingDAO.getMyListings()
    } catch (e: unknown) {
      error.value = e instanceof Error ? e.message : 'Erreur lors de la récupération des annonces'
      listings.value = []
    } finally {
      loading.value = false
    }
  }

  const fetchListing = async (id: number) => {
    loading.value = true
    error.value = null
    try {
      currentListing.value = await listingDAO.get(id)
    } catch (e: unknown) {
      error.value = e instanceof Error ? e.message : "Erreur lors du chargement de l'annonce"
      currentListing.value = null
      throw e
    } finally {
      loading.value = false
    }
  }

  const fetchSimilarListings = async (excludeId: number, limit = 5) => {
    try {
      const results = await listingDAO.search({ pageSize: limit * 2 })
      similarListings.value = results.items.filter((l) => l.id !== excludeId).slice(0, limit)
    } catch (e: unknown) {
      console.error('Erreur lors du chargement des annonces similaires:', e)
      similarListings.value = []
    }
  }

  const deleteListing = async (id: number) => {
    await listingDAO.delete(id)
    listings.value = listings.value.filter((l) => l.id !== id)
  }

  const saveDraft = (data: ListingDraft) => {
    draft.value = data
  }

  const clearDraft = () => {
    draft.value = null
  }

  const publishDraft = async () => {
    if (!draft.value) throw new Error('Aucun brouillon à publier')

    loading.value = true
    error.value = null
    try {
      const newListing = await listingDAO.create({
        title: draft.value.title,
        details: draft.value.details,
        type: draft.value.type,
        photos: draft.value.photos,
        depots: draft.value.depots,
        timeslots: draft.value.timeslots,
      })
      listings.value.unshift(newListing)

      // Créer les indisponibilités si des dates ont été sélectionnées
      if (draft.value.unavailableDates.length > 0) {
        const unavailabilityStore = useUnavailabilityStore()
        const ranges = groupConsecutiveDates(draft.value.unavailableDates)
        await Promise.all(
          ranges.map((range) => unavailabilityStore.createUnavailability(newListing.id, range.start, range.end)),
        )
      }

      clearDraft()
      return newListing
    } catch (e: unknown) {
      error.value = e instanceof Error ? e.message : 'Erreur lors de la publication'
      throw e
    } finally {
      loading.value = false
    }
  }

  const updateListing = async (
    id: number,
    data: {
      title: string
      details: string
      photos?: File[]
      photoIdsToDelete?: number[]
      depots: DepotType[]
      timeslots: TimeslotType[]
    },
    pendingAddDates: Set<string>,
    pendingRemoveDates: Set<string>,
  ) => {
    loading.value = true
    error.value = null
    try {
      await listingDAO.update(id, {
        title: data.title,
        details: data.details,
        photos: data.photos,
        photoIdsToDelete: data.photoIdsToDelete,
        depots: data.depots,
        timeslots: data.timeslots,
      })

      const unavailabilityStore = useUnavailabilityStore()

      if (pendingRemoveDates.size > 0) {
        const manuals = unavailabilityStore.manualUnavailabilities[id] ?? []
        const idsToDelete = findUnavailabilityIdsForDates(pendingRemoveDates, manuals)
        await Promise.all(
          idsToDelete.map((uid) => unavailabilityStore.deleteUnavailability(uid, id)),
        )
      }

      if (pendingAddDates.size > 0) {
        const ranges = groupConsecutiveDates([...pendingAddDates])
        await Promise.all(
          ranges.map((range) => unavailabilityStore.createUnavailability(id, range.start, range.end)),
        )
      }

      await fetchMyListings()
    } catch (e: unknown) {
      error.value = e instanceof Error ? e.message : 'Erreur lors de la mise à jour'
      throw e
    } finally {
      loading.value = false
    }
  }

  const clearListings = () => {
    listings.value = []
    currentListing.value = null
    similarListings.value = []
    error.value = null
  }

  return {
    listings,
    currentListing,
    similarListings,
    loading,
    error,
    draft,
    fetchMyListings,
    fetchListing,
    fetchSimilarListings,
    deleteListing,
    saveDraft,
    clearDraft,
    publishDraft,
    updateListing,
    clearListings,
  }
})
