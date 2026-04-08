import { defineStore } from 'pinia'
import { ref } from 'vue'
import { unavailabilityDAO } from '@/api/UnavailabilityDAOImpl'
import type { Unavailability } from '@/domain/entities/Unavailability'

export const useUnavailabilityStore = defineStore('unavailability', () => {
  const unavailableDatesByListing = ref<Record<number, string[]>>({})
  const manualUnavailabilities = ref<Record<number, Unavailability[]>>({})
  const loading = ref(false)
  const error = ref<string | null>(null)

  const fetchAllUnavailabilities = async (listingId: number) => {
    loading.value = true
    error.value = null
    try {
      const response = await unavailabilityDAO.getAllUnavailabilities(listingId)
      unavailableDatesByListing.value[listingId] = (response.unavailableDates ?? []).map((date) =>
        date.substring(0, 10),
      )
    } catch (e: unknown) {
      error.value =
        e instanceof Error ? e.message : 'Erreur lors du chargement des indisponibilités'
    } finally {
      loading.value = false
    }
  }

  const fetchManualUnavailabilities = async (listingId: number) => {
    loading.value = true
    error.value = null
    try {
      manualUnavailabilities.value[listingId] =
        await unavailabilityDAO.getManualUnavailabilities(listingId)
    } catch (e: unknown) {
      error.value =
        e instanceof Error ? e.message : 'Erreur lors du chargement des indisponibilités'
    } finally {
      loading.value = false
    }
  }

  const createUnavailability = async (listingId: number, startDate: string, endDate: string) => {
    const unavailability = await unavailabilityDAO.create({
      listingId,
      startDate: `${startDate}T00:00:00`,
      endDate: `${endDate}T23:59:59`,
    })
    if (!manualUnavailabilities.value[listingId]) {
      manualUnavailabilities.value[listingId] = []
    }
    manualUnavailabilities.value[listingId].push(unavailability)
    await fetchAllUnavailabilities(listingId)
    return unavailability
  }

  const deleteUnavailability = async (id: number, listingId: number) => {
    await unavailabilityDAO.delete(id)
    if (manualUnavailabilities.value[listingId]) {
      manualUnavailabilities.value[listingId] = manualUnavailabilities.value[listingId].filter(
        ({ id }) => id !== id,
      )
    }
    await fetchAllUnavailabilities(listingId)
  }

  return {
    unavailableDatesByListing,
    manualUnavailabilities,
    loading,
    error,
    fetchAllUnavailabilities,
    fetchManualUnavailabilities,
    createUnavailability,
    deleteUnavailability,
  }
})
