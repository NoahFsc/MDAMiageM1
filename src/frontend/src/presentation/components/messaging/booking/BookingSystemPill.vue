<script setup lang="ts">
withDefaults(
  defineProps<{
    label: string
    variant?: 'info' | 'success' | 'danger'
  }>(),
  { variant: 'info' },
)

const variantClasses: Record<'info' | 'success' | 'danger', { bg: string; text: string }> = {
  info: { bg: 'bg-gray-100', text: 'text-text-lighter' },
  success: { bg: 'bg-success-500/20', text: 'text-success-600' },
  danger: { bg: 'bg-danger-500/20', text: 'text-danger-500' },
}
</script>

<template>
  <div class="flex justify-center">
    <div
      class="rounded-full px-4 py-1.5 text-xs font-medium"
      :class="[variantClasses[variant].bg, variantClasses[variant].text]"
    >
      {{ label }}
    </div>
  </div>
</template>
