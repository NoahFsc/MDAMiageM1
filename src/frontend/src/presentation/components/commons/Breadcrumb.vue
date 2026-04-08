<script setup lang="ts">
export interface BreadcrumbItem {
  label: string
  to?: string
  icon?: string
}

defineProps<{
  items: BreadcrumbItem[]
}>()
</script>

<template>
  <nav aria-label="Breadcrumb">
    <ol class="flex items-center flex-wrap gap-1 text-sm">
      <li v-for="(item, index) in items" :key="index" class="flex items-center gap-1">
        <span v-if="index > 0" class="text-text-lighter select-none px-2" aria-hidden="true">
          <i class="fas fa-chevron-right text-xs" />
        </span>

        <span
          v-if="index === items.length - 1"
          class="flex items-center gap-1 font-medium text-accent-500"
          aria-current="page"
        >
          <i v-if="item.icon" :class="item.icon" class="text-xs" />
          {{ item.label }}
        </span>

        <RouterLink
          v-else-if="item.to"
          :to="item.to"
          class="flex items-center gap-1 text-text-lighter font-medium hover:text-accent-600 transition-colors duration-200"
        >
          <i v-if="item.icon" :class="item.icon" class="text-xs" />
          {{ item.label }}
        </RouterLink>

        <span v-else class="flex items-center gap-1.5 text-text-light">
          <i v-if="item.icon" :class="item.icon" class="text-xs" />
          {{ item.label }}
        </span>
      </li>
    </ol>
  </nav>
</template>
