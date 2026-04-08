<script setup lang="ts">
defineProps<{
  label: string
  value: number | string
  icon: string
}>()
</script>

<template>
  <div class="bg-white rounded-xl border border-text-disabled/20 p-5 flex flex-col gap-3">
    <p class="text-text-light font-medium">{{ label }}</p>
    <p class="text-4xl font-bold text-text-darker">{{ value }}</p>
    <div class="flex items-center gap-2 text-sm text-text-lighter">
      <i :class="icon" class="text-base"></i>
      <slot />
    </div>
  </div>
</template>
