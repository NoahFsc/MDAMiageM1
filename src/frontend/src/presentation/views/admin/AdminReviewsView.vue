<script setup lang="ts">
import { ref, watch, onMounted } from 'vue'
import type { AdminReviewDto } from '@/domain/daos/IAdminDAO'
import { adminDAO } from '@/api/AdminDAOImpl'
import { useAppToast } from '@/composables/useAppToast'
import InputText from '@/presentation/components/forms/InputText.vue'
import Pagination from '@/presentation/components/commons/Pagination.vue'
import ReviewsTable from '@/presentation/components/admin/ReviewsTable.vue'
import ReviewDetailModal from '@/presentation/components/admin/ReviewDetailModal.vue'
import DeleteModal from '@/presentation/components/modals/DeleteModal.vue'

const REVIEW_DELETE_REASONS = [
  { value: 'inappropriate', label: 'Contenu inapproprié' },
  { value: 'spam',          label: 'Spam ou contenu non pertinent' },
  { value: 'fake',          label: 'Avis frauduleux' },
  { value: 'offensive',     label: 'Langage offensant' },
  { value: 'other',         label: 'Autre raison' },
]

const toast = useAppToast()

const reviews = ref<AdminReviewDto[]>([])
const totalCount = ref(0)
const totalPages = ref(0)
const currentPage = ref(1)
const pageSize = ref(12)
const searchQuery = ref('')
const loading = ref(false)
const error = ref<string | null>(null)

const selectedReview = ref<AdminReviewDto | null>(null)
const showDetailModal = ref(false)
const showDeleteModal = ref(false)
const deleteLoading = ref(false)

async function fetchReviews() {
  loading.value = true
  error.value = null
  try {
    const result = await adminDAO.getReviews({
      query: searchQuery.value || undefined,
      page: currentPage.value,
      pageSize: pageSize.value,
    })
    reviews.value = result.items
    totalCount.value = result.totalCount
    totalPages.value = result.totalPages
  } catch {
    error.value = 'Impossible de charger les avis.'
  } finally {
    loading.value = false
  }
}

function openDetail(review: AdminReviewDto) {
  selectedReview.value = review
  showDetailModal.value = true
}

function openDelete(review: AdminReviewDto) {
  selectedReview.value = review
  showDeleteModal.value = true
}

async function confirmDelete(reason: string) {
  if (!selectedReview.value) return
  deleteLoading.value = true
  try {
    await adminDAO.deleteReview(selectedReview.value.bookingId, reason)
    showDeleteModal.value = false
    selectedReview.value = null
    await fetchReviews()
    toast.success('Succès !', "L'avis a bien été supprimé.")
  } catch {
    error.value = 'Impossible de supprimer l\'avis.'
  } finally {
    deleteLoading.value = false
  }
}

let debounceTimer: ReturnType<typeof setTimeout> | null = null

watch(searchQuery, () => {
  if (debounceTimer) clearTimeout(debounceTimer)
  debounceTimer = setTimeout(() => {
    currentPage.value = 1
    fetchReviews()
  }, 300)
})

watch(currentPage, fetchReviews)

onMounted(fetchReviews)
</script>

<template>
  <div>
    <div class="flex items-center justify-between mb-6">
      <h2 class="text-2xl font-bold text-text-darker">Liste des avis</h2>
      <div class="w-72">
        <InputText
          v-model="searchQuery"
          placeholder="Rechercher un avis"
          icon-start="fa-solid fa-magnifying-glass"
        />
      </div>
    </div>

    <div v-if="error" class="text-danger-500 font-medium mb-4">{{ error }}</div>

    <ReviewsTable
      :reviews="reviews"
      :loading="loading"
      @view="openDetail"
      @delete="openDelete"
    />

    <div v-if="totalPages > 1" class="mt-4">
      <Pagination
        :total-pages="totalPages"
        :total-count="totalCount"
        :current-page="currentPage"
        :page-size="pageSize"
        @update:current-page="currentPage = $event"
      />
    </div>

    <ReviewDetailModal
      :is-open="showDetailModal"
      :review="selectedReview"
      @close="showDetailModal = false"
    />

    <DeleteModal
      :is-open="showDeleteModal"
      :title="`Avis #${selectedReview?.bookingId}`"
      :loading="deleteLoading"
      :reasons="REVIEW_DELETE_REASONS"
      :require-reason="true"
      @close="showDeleteModal = false"
      @confirm="confirmDelete($event as string)"
    />
  </div>
</template>
