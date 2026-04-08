<script setup lang="ts">
import InputText from '@/presentation/components/forms/InputText.vue'
import Pagination from '@/presentation/components/commons/Pagination.vue'

withDefaults(
  defineProps<{
    title: string
    titlePillClass?: string
    showSearch?: boolean
    searchPlaceholder?: string
    searchModel?: string
    emptyIcon?: string
    emptyTitle?: string
    emptySubtitle?: string
    totalPages?: number
    totalCount?: number
    currentPage?: number
    pageSize?: number
    isEmpty?: boolean
  }>(),
  {
    titlePillClass: 'bg-primary-500',
    showSearch: false,
    searchPlaceholder: 'Rechercher...',
    searchModel: '',
    emptyIcon: 'fa-solid fa-plus',
    emptyTitle: 'Aucun élément',
    emptySubtitle: '',
    totalPages: 1,
    totalCount: 0,
    currentPage: 1,
    pageSize: 12,
    isEmpty: true,
  },
)

const emit = defineEmits<{
  'update:currentPage': [page: number]
  'update:searchModel': [value: string]
}>()
</script>

<template>
  <div class="flex flex-col gap-4">
    <!-- En-tête : titre + recherche -->
    <div class="flex flex-col gap-4 md:flex-row md:items-center md:justify-between">
      <h2 class="flex items-center gap-3 text-2xl font-bold text-text-darker md:text-3xl">
        <span class="w-1.5 h-8 rounded-full" :class="titlePillClass" />
        {{ title }}
      </h2>

      <InputText
        v-if="showSearch"
        name="search"
        :model-value="searchModel"
        :placeholder="searchPlaceholder"
        icon-start="fa-solid fa-magnifying-glass"
        class="md:w-72"
        @update:model-value="emit('update:searchModel', $event)"
      />
    </div>

    <!-- Zone de contenu -->
    <div
      v-if="isEmpty"
      class="flex items-center justify-center rounded-2xl border-2 border-dashed border-gray-200 bg-white py-16 px-6"
    >
      <div class="flex flex-col items-center gap-3 text-center">
        <div class="flex size-16 items-center justify-center rounded-full bg-white shadow-md">
          <i :class="[emptyIcon, 'text-xl text-accent-500']" />
        </div>
        <div class="space-y-1">
          <p class="font-bold text-lg text-text-dark">{{ emptyTitle }}</p>
          <p class="text-sm text-text-lighter">{{ emptySubtitle }}</p>
        </div>
      </div>
    </div>

    <!-- Slot pour les éléments quand la liste n'est pas vide -->
    <div v-else>
      <slot />
    </div>

    <!-- Pagination -->
    <Pagination
      :total-pages="totalPages"
      :total-count="totalCount"
      :current-page="currentPage"
      :page-size="pageSize"
      @update:current-page="emit('update:currentPage', $event)"
    />
  </div>
</template>
