<script setup lang="ts">
import type { Category } from '@/domain/entities/Category'
import InputText from '@/presentation/components/forms/InputText.vue'
import SelectInput from '@/presentation/components/forms/SelectInput.vue'
import Button from '@/presentation/components/commons/Button.vue'

interface Props {
  categories: Category[]
  modelSearch?: string
  selectedCategoryId?: number | null
  selectedSort?: string
}

interface Emits {
  (e: 'update:modelSearch', value: string): void
  (e: 'update:selectedCategoryId', value: number | null): void
  (e: 'update:selectedSort', value: string): void
}

withDefaults(defineProps<Props>(), {
  modelSearch: '',
  selectedCategoryId: null,
  selectedSort: 'date_desc',
})

const emit = defineEmits<Emits>()

const sortOptions = [
  { value: 'date_desc', label: 'Date d\'ajout (Récent)' },
  { value: 'date_asc', label: 'Date d\'ajout (Ancien)' },
  { value: 'title_asc', label: 'Titre (A-Z)' },
  { value: 'title_desc', label: 'Titre (Z-A)' },
]

const selectCategory = (id: number | null) => {
  emit('update:selectedCategoryId', id)
}
</script>

<template>
  <div class="flex flex-col gap-3 w-full lg:flex-row lg:items-center lg:justify-between lg:gap-6">
    <!-- Barre de recherche -->
    <div class="w-full lg:flex-1 h-12">
      <InputText
        :model-value="modelSearch"
        placeholder="Rechercher du matériel, un service..."
        icon-start="fas fa-search"
        @update:model-value="(v: string) => emit('update:modelSearch', v)"
      />
    </div>

    <!-- Filtres par catégorie  -->
    <div class="flex flex-col gap-3 py-2 px-1 overflow-y-scroll lg:flex-row lg:items-center lg:shrink-0">
      <!-- Boutons catégorie -->
      <div class="flex items-center gap-2 shrink-0">
        <Button
          :variant="selectedCategoryId === null ? 'fill' : 'chip'"
          shade="accent"
          class="rounded-full h-9"
          @click="selectCategory(null)"
        >
          Tout
        </Button>
        <Button
          v-for="category in categories"
          :key="category.id"
          :variant="selectedCategoryId === category.id ? 'fill' : 'chip'"
          shade="accent"
          class="rounded-full h-9"
          @click="selectCategory(category.id)"
        >
          {{ category.label }}
        </Button>
      </div>
    </div>

    <!-- Séparateur vertical -->
    <div class="hidden lg:block w-px bg-text-disabled shrink-0 h-9"></div>

    <!-- Tri -->
    <div class="w-full lg:w-auto lg:shrink-0 lg:min-w-52">
      <SelectInput
        :model-value="selectedSort"
        :options="sortOptions"
        select-class="h-9 py-0"
        @update:model-value="(v: string | number) => emit('update:selectedSort', String(v))"
      />
    </div>

  </div>
</template>
