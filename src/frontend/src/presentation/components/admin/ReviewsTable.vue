<script setup lang="ts">
import type { AdminReviewDto } from '@/domain/daos/IAdminDAO'
import Button from '@/presentation/components/commons/Button.vue'

defineProps<{
  reviews: AdminReviewDto[]
  loading: boolean
}>()

defineEmits<{
  delete: [review: AdminReviewDto]
  view: [review: AdminReviewDto]
}>()

function truncate(text: string | null, maxLength = 80): string {
  if (!text) return '—'
  return text.length > maxLength ? text.slice(0, maxLength) + '...' : text
}
</script>

<template>
  <div class="bg-white rounded-xl border border-text-disabled/20 overflow-hidden">
    <table class="w-full text-sm">
      <thead>
        <tr class="bg-accent-600 text-white">
          <th class="px-4 py-3 text-left font-semibold w-16">ID</th>
          <th class="px-4 py-3 text-left font-semibold">Avis</th>
          <th class="px-4 py-3 text-left font-semibold w-24">Note</th>
          <th class="px-4 py-3 text-left font-semibold w-40">Auteur concerné</th>
          <th class="px-4 py-3 text-left font-semibold w-40">Auteur de l'avis</th>
          <th class="px-4 py-3 text-center font-semibold w-24">Actions</th>
        </tr>
      </thead>
      <tbody>
        <tr v-if="loading">
          <td colspan="6" class="py-16 text-center text-text-lighter">
            <i class="fa-solid fa-spinner fa-spin text-2xl text-accent-500"></i>
          </td>
        </tr>

        <tr v-else-if="reviews.length === 0">
          <td colspan="6" class="py-16 text-center text-text-lighter">
            Aucun avis trouvé.
          </td>
        </tr>

        <template v-else>
          <tr
            v-for="review in reviews"
            :key="review.bookingId"
            class="border-t border-text-disabled/20 hover:bg-bg-500 transition-colors"
          >
            <td class="px-4 py-3 text-text-darker font-medium">{{ review.bookingId }}</td>
            <td class="px-4 py-3 text-text-light max-w-xs">{{ truncate(review.comment) }}</td>
            <td class="px-4 py-3">
              <span class="flex gap-0.5">
                <i
                  v-for="i in 5"
                  :key="i"
                  :class="i <= review.note ? 'fa-solid fa-star text-accent-400' : 'fa-regular fa-star text-text-disabled'"
                  class="text-xs"
                />
              </span>
            </td>
            <td class="px-4 py-3 text-text-darker">
              {{ review.ownerFirstName }} {{ review.ownerLastName }}
            </td>
            <td class="px-4 py-3 text-text-darker">
              {{ review.borrowerFirstName }} {{ review.borrowerLastName }}
            </td>
            <td class="px-4 py-3">
              <div class="flex items-center justify-center gap-2">
                <Button
                  variant="outline"
                  shade="accent"
                  class="size-8 p-0 flex items-center justify-center"
                  title="Voir le détail"
                  @click="$emit('view', review)"
                >
                  <i class="fa-solid fa-eye text-sm" />
                </Button>
                <Button
                  variant="outline"
                  shade="danger"
                  class="size-8 p-0 flex items-center justify-center"
                  title="Supprimer l'avis"
                  @click="$emit('delete', review)"
                >
                  <i class="fa-solid fa-trash text-sm" />
                </Button>
              </div>
            </td>
          </tr>
        </template>
      </tbody>
    </table>
  </div>
</template>
