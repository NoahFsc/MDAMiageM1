<script setup lang="ts">
import { ref, computed, watch, onMounted } from 'vue'
import { useRouter } from 'vue-router'
import { adminDAO } from '@/api/AdminDAOImpl'
import type { Listing } from '@/domain/entities/Listing'

const LISTING_DELETE_REASONS = [
  { value: 'inappropriate', label: 'Contenu inapproprié' },
  { value: 'spam',          label: 'Spam ou annonce non pertinente' },
  { value: 'fake',          label: 'Annonce frauduleuse' },
  { value: 'rules',         label: 'Non-respect des règles' },
  { value: 'other',         label: 'Autre raison' },
]
import { useAppToast } from '@/composables/useAppToast'
import ListingTable from '@/presentation/components/admin/ListingTable.vue'
import ListingEditModal from '@/presentation/components/admin/ListingEditModal.vue'
import DeleteModal from '@/presentation/components/modals/DeleteModal.vue'
import Pagination from '@/presentation/components/commons/Pagination.vue'
import InputText from '@/presentation/components/forms/InputText.vue'

const router = useRouter()
const toast = useAppToast()

const allListings = ref<Listing[]>([])
const currentPage = ref(1)
const pageSize = ref(12)
const searchQuery = ref('')
const loading = ref(false)
const error = ref<string | null>(null)

const editModalOpen = ref(false)
const listingToEdit = ref<Listing | null>(null)

const showDeleteModal = ref(false)
const listingIdToDelete = ref<number | null>(null)
const deleteLoading = ref(false)

const filteredListings = computed(() => {
  const q = searchQuery.value.trim().toLowerCase()
  if (!q) return allListings.value
  return allListings.value.filter(
    (l) =>
      l.title.toLowerCase().includes(q) ||
      l.owner.firstName.toLowerCase().includes(q) ||
      l.owner.lastName.toLowerCase().includes(q),
  )
})

const totalPages = computed(() => Math.ceil(filteredListings.value.length / pageSize.value))

const paginatedListings = computed(() => {
  const start = (currentPage.value - 1) * pageSize.value
  return filteredListings.value.slice(start, start + pageSize.value)
})

async function fetchListings() {
  loading.value = true
  error.value = null
  try {
    allListings.value = await adminDAO.getListings()
  } catch {
    error.value = 'Impossible de charger les annonces.'
  } finally {
    loading.value = false
  }
}

function onView(id: number) {
  router.push({ name: 'listing-details', params: { id } })
}

function onEdit(id: number) {
  listingToEdit.value = allListings.value.find((l) => l.id === id) ?? null
  editModalOpen.value = true
}

function onEditSaved(updated: Listing) {
  const index = allListings.value.findIndex((l) => l.id === updated.id)
  if (index !== -1) {
    allListings.value[index] = updated
  }
}

function onDelete(id: number) {
  listingIdToDelete.value = id
  showDeleteModal.value = true
}

async function confirmDelete(reason: string) {
  if (!listingIdToDelete.value) return
  const reasonLabel = LISTING_DELETE_REASONS.find((r) => r.value === reason)?.label ?? reason
  deleteLoading.value = true
  try {
    await adminDAO.deleteListing(listingIdToDelete.value, reasonLabel)
    allListings.value = allListings.value.filter((l) => l.id !== listingIdToDelete.value)
    showDeleteModal.value = false
    listingIdToDelete.value = null
    toast.success('Succès !', "L'annonce a bien été supprimée.")
  } catch {
    error.value = "Impossible de supprimer l'annonce."
  } finally {
    deleteLoading.value = false
  }
}

watch(searchQuery, () => {
  currentPage.value = 1
})

onMounted(fetchListings)
</script>

<template>
  <div>
    <div class="flex items-center justify-between mb-6">
      <h2 class="text-2xl font-bold text-text-darker">Liste des annonces</h2>
      <div class="w-72">
        <InputText
          v-model="searchQuery"
          placeholder="Rechercher une annonce"
          icon-start="fa-solid fa-magnifying-glass"
        />
      </div>
    </div>

    <div v-if="error" class="text-danger-500 font-medium mb-4">{{ error }}</div>

    <ListingTable
      :listings="paginatedListings"
      :loading="loading"
      @view="onView"
      @edit="onEdit"
      @delete="onDelete"
    />

    <div v-if="totalPages > 1" class="mt-4">
      <Pagination
        :total-pages="totalPages"
        :total-count="filteredListings.length"
        :current-page="currentPage"
        :page-size="pageSize"
        @update:current-page="currentPage = $event"
      />
    </div>

    <ListingEditModal
      :is-open="editModalOpen"
      :listing="listingToEdit"
      @close="editModalOpen = false"
      @saved="onEditSaved"
    />

    <DeleteModal
      :is-open="showDeleteModal"
      :title="`Annonce #${listingIdToDelete}`"
      :loading="deleteLoading"
      :reasons="LISTING_DELETE_REASONS"
      :require-reason="true"
      @close="showDeleteModal = false"
      @confirm="confirmDelete($event as string)"
    />
  </div>
</template>
