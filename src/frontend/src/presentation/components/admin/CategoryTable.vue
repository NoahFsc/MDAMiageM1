<script setup lang="ts">
import type { AdminCategoryDto } from '@/domain/daos/IAdminDAO'
import Button from '@/presentation/components/commons/Button.vue'

defineProps<{ categories: AdminCategoryDto[]; loading: boolean }>()

defineEmits<{
  edit: [category: AdminCategoryDto]
  delete: [category: AdminCategoryDto]
}>()
</script>

<template>
  <div class="bg-white rounded-xl border border-text-disabled/20 overflow-hidden">
    <table class="w-full text-sm">
      <thead>
        <tr class="bg-accent-600 text-white">
          <th class="px-4 py-3 text-left font-semibold w-16">ID</th>
          <th class="px-4 py-3 text-left font-semibold">Nom</th>
          <th class="px-4 py-3 text-left font-semibold w-48">Nombre d'annonces</th>
          <th class="px-4 py-3 text-center font-semibold w-28">Actions</th>
        </tr>
      </thead>
      <tbody>
        <tr v-if="loading">
          <td colspan="4" class="py-16 text-center text-text-lighter">
            <i class="fa-solid fa-spinner fa-spin text-2xl text-accent-500" />
          </td>
        </tr>

        <tr v-else-if="categories.length === 0">
          <td colspan="4" class="py-16 text-center text-text-lighter">
            Aucune catégorie trouvée.
          </td>
        </tr>

        <template v-else>
          <tr
            v-for="category in categories"
            :key="category.id"
            class="border-t border-text-disabled/20 hover:bg-bg-500 transition-colors"
          >
            <td class="px-4 py-3 text-text-darker font-medium">{{ category.id }}</td>
            <td class="px-4 py-3 text-text-darker">{{ category.label }}</td>
            <td class="px-4 py-3 text-text-light">{{ category.listingCount }}</td>
            <td class="px-4 py-3">
              <div class="flex items-center justify-center gap-2">
                <Button
                  variant="fill"
                  shade="primary"
                  class="size-8 p-0 flex items-center justify-center"
                  title="Modifier la catégorie"
                  @click="$emit('edit', category)"
                >
                  <i class="fa-solid fa-pen text-sm" />
                </Button>
                <Button
                  variant="outline"
                  shade="danger"
                  class="size-8 p-0 flex items-center justify-center"
                  :title="category.listingCount > 0 ? 'Impossible de supprimer : catégorie utilisée' : 'Supprimer la catégorie'"
                  :disabled="category.listingCount > 0"
                  @click="$emit('delete', category)"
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
