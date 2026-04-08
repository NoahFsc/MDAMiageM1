# SearchFilter.vue

`SearchFilter.vue` permet de filtrer et trier une liste d'annonces par texte, catégorie et critère de tri.

## Props

- `categories: Category[]` (**obligatoire**) : Liste des catégories à afficher sous forme de boutons.
- `modelSearch?: string` : Valeur du champ de recherche (texte saisi).
- `selectedCategoryId?: number | null` : Catégorie sélectionnée (`null` = toutes).
- `selectedSort?: string` : Critère de tri sélectionné (`date_desc`, `date_asc`, `title_asc`, `title_desc`).

## Exemple d'utilisation

```vue
<script setup lang="ts">
import { ref } from 'vue'
import SearchFilter from '@/presentation/components/catalog/SearchFilter.vue'
import type { Category } from '@/domain/entities/Category'

const categories = ref<Category[]>([
  { id: 1, label: 'Outils' },
  { id: 2, label: 'Services' },
  // ...
])
const search = ref('')
const selectedCategoryId = ref<number | null>(null)
const selectedSort = ref('date_desc')
</script>

<template>
  <SearchFilter
    :categories="categories"
    :model-search="search"
    :selected-category-id="selectedCategoryId"
    :selected-sort="selectedSort"
    @update:model-search="v => search = v"
    @update:selected-category-id="v => selectedCategoryId = v"
    @update:selected-sort="v => selectedSort = v"
  />
</template>
```
