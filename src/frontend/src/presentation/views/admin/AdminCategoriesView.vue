<script setup lang="ts">
import { computed, onMounted, ref, watch } from 'vue'
import { adminDAO } from '@/api/AdminDAOImpl'
import { categoryDAO } from '@/api/CategoryDAOImpl'
import type { AdminCategoryDto } from '@/domain/daos/IAdminDAO'
import { useAppToast } from '@/composables/useAppToast'
import InputText from '@/presentation/components/forms/InputText.vue'
import Pagination from '@/presentation/components/commons/Pagination.vue'
import Button from '@/presentation/components/commons/Button.vue'
import CategoryTable from '@/presentation/components/admin/CategoryTable.vue'
import DeleteModal from '@/presentation/components/modals/DeleteModal.vue'
import CategoryDetailModal from '@/presentation/components/admin/CategoryDetailModal.vue'

const toast = useAppToast()

const allCategories = ref<AdminCategoryDto[]>([])
const currentPage = ref(1)
const pageSize = ref(12)
const searchQuery = ref('')
const loading = ref(false)
const error = ref<string | null>(null)

const showDeleteModal = ref(false)
const categoryToDelete = ref<AdminCategoryDto | null>(null)
const deleteLoading = ref(false)

const categoryToEdit = ref<AdminCategoryDto | null>(null)

const showCategoryDetailModal = ref(false)

const filteredCategories = computed(() => {
	const q = searchQuery.value.trim().toLowerCase()
	if (!q) return allCategories.value
	return allCategories.value.filter((category: AdminCategoryDto) => category.label.toLowerCase().includes(q))
})

const totalPages = computed(() => Math.ceil(filteredCategories.value.length / pageSize.value))

const paginatedCategories = computed(() => {
	const start = (currentPage.value - 1) * pageSize.value
	return filteredCategories.value.slice(start, start + pageSize.value)
})

async function fetchCategories() {
	loading.value = true
	error.value = null
	try {
		const categories = await categoryDAO.getAll()
		const normalizedCategories: AdminCategoryDto[] = categories.map((category) => ({
			...category,
			listingCount: Number((category as { listingCount?: number }).listingCount ?? 0),
		}))
		allCategories.value = [...normalizedCategories].sort((a, b) => a.id - b.id)
	} catch {
		error.value = 'Impossible de charger les catégories.'
	} finally {
		loading.value = false
	}
}

function openCreateModal() {
	categoryToEdit.value = null
	showCategoryDetailModal.value = true
}

function openEditModal(category: AdminCategoryDto) {
	categoryToEdit.value = category
	showCategoryDetailModal.value = true
}

function onCategorySaved(category: AdminCategoryDto) {
	const categoryExists = allCategories.value.some((c: AdminCategoryDto) => c.id === category.id)
	if (categoryExists) {
		allCategories.value = allCategories.value.map((c: AdminCategoryDto) =>
			c.id === category.id ? { ...category, listingCount: c.listingCount } : c,
		)
		return
	}

	allCategories.value = [...allCategories.value, category].sort((a, b) => a.id - b.id)
}

function closeCategoryDetailModal() {
	showCategoryDetailModal.value = false
	categoryToEdit.value = null
}

function openDeleteModal(category: AdminCategoryDto) {
	categoryToDelete.value = category
	showDeleteModal.value = true
}

async function confirmDelete() {
	if (!categoryToDelete.value) return
	deleteLoading.value = true
	try {
		await adminDAO.deleteCategory(categoryToDelete.value.id)
		allCategories.value = allCategories.value.filter(
			(category: AdminCategoryDto) => category.id !== categoryToDelete.value?.id,
		)
		showDeleteModal.value = false
		toast.success('Succès !', 'La catégorie a bien été supprimée.')
	} catch {
		error.value = 'Impossible de supprimer la catégorie.'
	} finally {
		categoryToDelete.value = null
		deleteLoading.value = false
	}
}

watch(searchQuery, () => {
	currentPage.value = 1
})

onMounted(fetchCategories)
</script>

<template>
	<div>
		<div class="flex items-center justify-between mb-6 gap-4">
			<h2 class="text-2xl font-bold text-text-darker">Liste des catégories</h2>
			<div class="flex items-center gap-3">
				<Button variant="ghost" shade="accent" class="font-bold text-base" @click="openCreateModal">
					<i class="fa-solid fa-plus" />
					Ajouter une nouvelle catégorie
				</Button>
				<div class="w-72">
					<InputText
						v-model="searchQuery"
						placeholder="Rechercher une catégorie"
						icon-start="fa-solid fa-magnifying-glass"
					/>
				</div>
			</div>
		</div>

		<div v-if="error" class="text-danger-500 font-medium mb-4">{{ error }}</div>

		<CategoryTable
			:categories="paginatedCategories"
			:loading="loading"
			@edit="openEditModal"
			@delete="openDeleteModal"
		/>

		<div v-if="totalPages > 1" class="mt-4">
			<Pagination
				:total-pages="totalPages"
				:total-count="filteredCategories.length"
				:current-page="currentPage"
				:page-size="pageSize"
				@update:current-page="currentPage = $event"
			/>
		</div>

		<CategoryDetailModal
			:is-open="showCategoryDetailModal"
			:category="categoryToEdit"
			@close="closeCategoryDetailModal"
			@saved="onCategorySaved"
		/>

		<DeleteModal
			:is-open="showDeleteModal"
			:title="categoryToDelete?.label ?? ''"
			:loading="deleteLoading"
			@close="showDeleteModal = false"
			@confirm="confirmDelete"
		/>
	</div>
</template>
