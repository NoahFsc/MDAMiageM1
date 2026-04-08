<script setup lang="ts">
import { ref, watch, onMounted } from 'vue'
import type { AdminUserDto } from '@/domain/daos/IAdminDAO'
import { adminDAO } from '@/api/AdminDAOImpl'
import { useAppToast } from '@/composables/useAppToast'
import InputText from '@/presentation/components/forms/InputText.vue'
import Pagination from '@/presentation/components/commons/Pagination.vue'
import UserTable from '@/presentation/components/admin/UserTable.vue'
import EditUserModal from '@/presentation/components/admin/EditUserModal.vue'
import DeleteModal from '@/presentation/components/modals/DeleteModal.vue'

const USER_DELETE_REASONS = [
  { value: 'user_request', label: 'Demande utilisateur' },
  { value: 'inactivity',   label: 'Inactivité' },
  { value: 'other',        label: 'Autre' },
]

const users = ref<AdminUserDto[]>([])
const totalCount = ref(0)
const totalPages = ref(0)
const currentPage = ref(1)
const pageSize = ref(12)
const searchQuery = ref('')
const loading = ref(false)
const error = ref<string | null>(null)

const selectedUser = ref<AdminUserDto | null>(null)
const showEditModal = ref(false)
const showDeleteModal = ref(false)
const editLoading = ref(false)
const deleteLoading = ref(false)
const editError = ref<string | null>(null)
const toast = useAppToast()

async function fetchUsers() {
  loading.value = true
  error.value = null
  try {
    const result = await adminDAO.getUsers({
      q: searchQuery.value || undefined,
      page: currentPage.value,
      pageSize: pageSize.value,
    })
    users.value = result.items
    totalCount.value = result.totalCount
    totalPages.value = result.totalPages
  } catch {
    error.value = 'Impossible de charger les utilisateurs.'
  } finally {
    loading.value = false
  }
}

function openEdit(user: AdminUserDto) {
  selectedUser.value = user
  editError.value = null
  showEditModal.value = true
}

function openDelete(user: AdminUserDto) {
  selectedUser.value = user
  showDeleteModal.value = true
}

async function confirmEdit(payload: { firstName: string; lastName: string; email: string }) {
  if (!selectedUser.value) return
  editLoading.value = true
  try {
    await adminDAO.updateUser(selectedUser.value.id, payload)
    showEditModal.value = false
    selectedUser.value = null
    await fetchUsers()
  } catch (e) {
    const message = (e as { response?: { data?: { message?: string } } })?.response?.data?.message
    editError.value = message ?? 'Impossible de modifier l\'utilisateur.'
  } finally {
    editLoading.value = false
  }
}

async function confirmDelete(reason: string) {
  if (!selectedUser.value) return
  deleteLoading.value = true
  try {
    const name = `${selectedUser.value.firstName} ${selectedUser.value.lastName}`
    await adminDAO.deleteUser(selectedUser.value.id, reason)
    showDeleteModal.value = false
    selectedUser.value = null
    await fetchUsers()
    toast.success('Succès !', `L'utilisateur ${name} a bien été supprimé.`)
  } catch {
    error.value = 'Impossible de supprimer l\'utilisateur.'
  } finally {
    deleteLoading.value = false
  }
}

function onUserActivated() {
  fetchUsers()
}

let debounceTimer: ReturnType<typeof setTimeout> | null = null

watch(searchQuery, () => {
  if (debounceTimer) clearTimeout(debounceTimer)
  debounceTimer = setTimeout(() => {
    currentPage.value = 1
    fetchUsers()
  }, 300)
})

watch(currentPage, fetchUsers)

onMounted(fetchUsers)
</script>

<template>
  <div>
    <div class="flex items-center justify-between mb-6">
      <h2 class="text-2xl font-bold text-accent-600">Liste des utilisateurs</h2>
      <div class="w-72">
        <InputText
          v-model="searchQuery"
          placeholder="Rechercher un utilisateur"
          icon-start="fa-solid fa-magnifying-glass"
        />
      </div>
    </div>

    <div v-if="error" class="text-danger-500 font-medium mb-4">{{ error }}</div>

    <UserTable
      :users="users"
      :loading="loading"
      @edit="openEdit"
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

    <EditUserModal
      :is-open="showEditModal"
      :user="selectedUser"
      :loading="editLoading"
      :error="editError"
      @close="showEditModal = false"
      @confirm="confirmEdit"
      @user-activated="onUserActivated"
    />

    <DeleteModal
      :is-open="showDeleteModal"
      :title="`${selectedUser?.lastName} ${selectedUser?.firstName}`"
      :loading="deleteLoading"
      :reasons="USER_DELETE_REASONS"
      :require-reason="true"
      @close="showDeleteModal = false"
      @confirm="confirmDelete($event as string)"
    />
  </div>
</template>
