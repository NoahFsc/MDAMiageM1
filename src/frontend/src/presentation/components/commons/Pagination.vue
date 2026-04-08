<script setup lang="ts">
import { computed } from 'vue'

const props = withDefaults(
  defineProps<{
    totalPages: number
    totalCount: number
    currentPage?: number
    pageSize?: number
  }>(),
  {
    currentPage: 1,
    pageSize: 12,
  },
)

const emit = defineEmits<{
  'update:currentPage': [page: number]
}>()

const canGoPrev = computed(() => props.currentPage > 1)
const canGoNext = computed(() => props.currentPage < props.totalPages)

function goToPage(page: number) {
  if (page >= 1 && page <= props.totalPages) {
    emit('update:currentPage', page)
  }
}
</script>

<template>
  <div class="flex items-center justify-between w-full">
    <nav class="flex items-center gap-1" aria-label="Pagination">
      <button
        :disabled="!canGoPrev"
        class="flex h-9 w-9 items-center justify-center rounded-lg text-sm transition-colors"
        :class="canGoPrev ? 'text-text-lighter hover:bg-gray-100 cursor-pointer' : 'text-gray-200 cursor-not-allowed'"
        aria-label="Page précédente"
        @click="goToPage(currentPage - 1)"
      >
        <i class="fa-solid fa-chevron-left text-xs" />
      </button>
  
      <button
        v-for="page in totalPages"
        :key="page"
        class="flex h-9 w-9 items-center justify-center rounded-lg text-sm font-medium transition-colors cursor-pointer"
        :class="page === currentPage
          ? 'bg-accent-500 text-white'
          : 'text-text-lighter hover:bg-gray-100'"
        :aria-current="page === currentPage ? 'page' : undefined"
        :aria-label="`Page ${page}`"
        @click="goToPage(page)"
      >
        {{ page }}
      </button>
  
      <button
        :disabled="!canGoNext"
        class="flex h-9 w-9 items-center justify-center rounded-lg text-sm transition-colors"
        :class="canGoNext ? 'text-text-lighter hover:bg-gray-100 cursor-pointer' : 'text-gray-200 cursor-not-allowed'"
        aria-label="Page suivante"
        @click="goToPage(currentPage + 1)"
      >
        <i class="fa-solid fa-chevron-right text-xs" />
      </button>
    </nav>

    <!-- Informations de pagination -->
    <p class="text-sm text-text-lighter">
      Page {{ currentPage }} sur {{ totalPages }} - {{ (currentPage - 1) * pageSize + 1 }} à
      {{ Math.min(currentPage * pageSize, totalCount) }} sur {{ totalCount }} résultats
    </p>
  </div>
</template>
