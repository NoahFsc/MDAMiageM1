<script setup lang="ts">
import { computed } from 'vue'

const props = withDefaults(
  defineProps<{
    variant: 'online' | 'edit'
    isOnline?: boolean
    size?: 'sm' | 'md' | 'lg'
  }>(),
  {
    isOnline: false,
    size: 'lg',
  },
)

defineEmits<{
  click: []
}>()

const badgeClasses = computed(() => {
  switch (props.size) {
    case 'sm':
      return 'size-2.5 border-2 -bottom-0 -right-0'
    case 'md':
      return 'size-3 border-2 bottom-0 right-0'
    case 'lg':
    default:
      return 'size-6 border-4 bottom-1 right-2'
  }
})
</script>

<template>
  <span
    v-if="variant === 'online' && isOnline"
    class="absolute rounded-full bg-success-400 border-white"
    :class="badgeClasses"
  />
  <button
    v-else-if="variant === 'edit'"
    type="button"
    class="absolute rounded-full bg-white shadow-sm flex items-center justify-center text-text-darker hover:text-accent-500 transition-colors cursor-pointer"
    :class="badgeClasses"
    @click="$emit('click')"
  >
    <i class="fas fa-pencil text-xs" />
  </button>
</template>

