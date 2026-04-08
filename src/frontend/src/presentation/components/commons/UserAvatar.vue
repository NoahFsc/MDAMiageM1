<script setup lang="ts">
import { computed } from 'vue'
import AvatarBadge from '@/presentation/components/commons/AvatarBadge.vue'

const props = withDefaults(
  defineProps<{
    initials: string
    photoUrl?: string
    alt?: string
    badge?: 'online' | 'edit'
    isOnline?: boolean
    size?: 'sm' | 'md' | 'lg'
  }>(),
  {
    photoUrl: undefined,
    alt: undefined,
    badge: undefined,
    isOnline: false,
    size: 'lg',
  },
)

defineEmits<{
  'badge-click': []
}>()

const sizeClasses = computed(() => {
  switch (props.size) {
    case 'sm':
      return { avatar: 'size-10', text: 'text-sm' }
    case 'md':
      return { avatar: 'size-12', text: 'text-base' }
    case 'lg':
    default:
      return { avatar: 'size-32', text: 'text-4xl' }
  }
})

const showShadow = computed(() => props.size === 'lg')
</script>

<template>
  <div class="relative">
    <img
      v-if="photoUrl"
      :src="photoUrl"
      :alt="alt ?? initials"
      class="rounded-full object-cover"
      :class="sizeClasses.avatar"
      :style="
        showShadow
          ? 'box-shadow: 0 0 0 4px #fff, 0 10px 15px -3px rgb(0 0 0 / 0.1), 0 4px 6px -4px rgb(0 0 0 / 0.1)'
          : undefined
      "
    />
    <div
      v-else
      class="rounded-full bg-warning-500 flex items-center justify-center text-white font-bold"
      :class="[sizeClasses.avatar, sizeClasses.text]"
      :style="
        showShadow
          ? 'box-shadow: 0 0 0 4px #fff, 0 10px 15px -3px rgb(0 0 0 / 0.1), 0 4px 6px -4px rgb(0 0 0 / 0.1)'
          : undefined
      "
    >
      {{ initials }}
    </div>
    <AvatarBadge
      v-if="badge"
      :variant="badge"
      :is-online="isOnline"
      :size="size"
      @click="$emit('badge-click')"
    />
  </div>
</template>
