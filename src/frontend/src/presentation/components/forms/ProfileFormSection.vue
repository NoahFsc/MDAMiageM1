<script setup lang="ts">
defineProps<{
  title: string
  icon: string
}>()
</script>

<template>
  <div class="bg-white rounded-2xl border border-gray-100 p-6 md:p-8">
    <div class="flex items-center gap-3 mb-6">
      <div class="size-8 rounded-lg bg-accent-500/10 flex items-center justify-center shrink-0">
        <i :class="[icon, 'text-accent-600 text-lg']" />
      </div>
      <h2 class="font-semibold text-text-darker">{{ title }}</h2>
    </div>
    <slot />
  </div>
</template>
