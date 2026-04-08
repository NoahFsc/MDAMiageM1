<script setup lang="ts">
defineProps<{
  icon: string
  text: string
}>()
</script>

<template>
  <div class="flex items-center gap-3">
    <div
      class="flex items-center justify-center size-10 rounded-full bg-primary-500/10 text-accent-500 shrink-0"
    >
      <i :class="icon" />
    </div>
    <span class="text-text-dark font-medium">{{ text }}</span>
  </div>
</template>
