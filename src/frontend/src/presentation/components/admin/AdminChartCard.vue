<script setup lang="ts">
defineProps<{ title: string }>()
</script>

<template>
  <div class="bg-white rounded-xl border border-text-disabled/20 p-6">
    <h3 class="text-lg font-semibold text-text-darker mb-4">{{ title }}</h3>
    <div class="flex justify-center max-h-64">
      <slot />
    </div>
  </div>
</template>
