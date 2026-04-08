<script setup lang="ts">
import { computed } from 'vue'
import type { Listing, ListingStatus } from '@/domain/entities/Listing'
import Button from '@/presentation/components/commons/Button.vue'
import Tag from '@/presentation/components/commons/Tag.vue'


const props = defineProps<{ listings: Listing[]; loading: boolean }>()

defineEmits<{
  view: [id: number]
  edit: [id: number]
  delete: [id: number]
}>()

const STATUS_LABELS: Record<ListingStatus, string> = {
  ACTIVE: 'VÉRIFIÉE',
  PENDING: 'EN ATTENTE',
}

type TagShade = 'success' | 'primary'

const STATUS_SHADES: Record<ListingStatus, TagShade> = {
  ACTIVE: 'success',
  PENDING: 'primary',
}

function formatDate(dateStr: string): string {
  return new Date(dateStr).toLocaleDateString('fr-FR', {
    day: '2-digit',
    month: '2-digit',
    year: 'numeric',
  })
}

const STATUS_ORDER: Record<ListingStatus, number> = {
  PENDING: 0,
  ACTIVE: 1
}

const sortedListings = computed(() => {
  return [...props.listings]
    .sort((a, b) => {
      const statusA = STATUS_ORDER[a.status]
      const statusB = STATUS_ORDER[b.status]
      if (statusA !== statusB) return statusA - statusB
      return a.id - b.id
    })
})
</script>

<template>
  <div class="bg-white rounded-xl border border-text-disabled/20 overflow-hidden">
    <table class="w-full text-sm">
      <thead>
        <tr class="bg-accent-600 text-white">
          <th class="px-4 py-3 text-left font-semibold w-16">ID</th>
          <th class="px-4 py-3 text-left font-semibold">Titre</th>
          <th class="px-4 py-3 text-left font-semibold">Auteur</th>
          <th class="px-4 py-3 text-left font-semibold">Date</th>
          <th class="px-4 py-3 text-left font-semibold w-36">Statut</th>
          <th class="px-4 py-3 text-center font-semibold w-32">Actions</th>
        </tr>
      </thead>
      <tbody>
        <tr v-if="loading">
          <td colspan="6" class="py-16 text-center text-text-lighter">
            <i class="fa-solid fa-spinner fa-spin text-2xl text-accent-500"></i>
          </td>
        </tr>

        <tr v-else-if="listings.length === 0">
          <td colspan="6" class="py-16 text-center text-text-lighter">
            Aucune annonce trouvée.
          </td>
        </tr>

        <template v-else>
          <tr
            v-for="listing in sortedListings"
            :key="listing.id"
            class="border-t border-text-disabled/20 hover:bg-bg-500 transition-colors"
          >
            <td class="px-4 py-3 text-text-darker font-medium">{{ listing.id }}</td>
            <td class="px-4 py-3 text-text-light">{{ listing.title }}</td>
            <td class="px-4 py-3 text-text-darker">
              {{ listing.owner.firstName }} {{ listing.owner.lastName }}
            </td>
            <td class="px-4 py-3 text-text-light">{{ formatDate(listing.createdAt) }}</td>
            <td class="px-4 py-3">
              <Tag :shade="STATUS_SHADES[listing.status]">
                {{ STATUS_LABELS[listing.status] }}
              </Tag>
            </td>
            <td class="px-4 py-3">
              <div class="flex items-center justify-center gap-2">
                <Button
                  variant="outline"
                  shade="neutral"
                  class="h-8 w-8 p-0 flex items-center justify-center"
                  title="Voir"
                  @click="$emit('view', listing.id)"
                >
                  <i class="fa-solid fa-eye text-sm" />
                </Button>
                <Button
                  variant="fill"
                  shade="primary"
                  class="h-8 w-8 p-0 flex items-center justify-center"
                  title="Modifier"
                  @click="$emit('edit', listing.id)"
                >
                  <i class="fa-solid fa-pen text-sm" />
                </Button>
                <Button
                  variant="outline"
                  shade="danger"
                  class="h-8 w-8 p-0 flex items-center justify-center"
                  title="Supprimer"
                  @click="$emit('delete', listing.id)"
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
