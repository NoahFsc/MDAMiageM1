<script setup lang="ts">
defineProps<{
  label: string
  variant: 'success' | 'warning' | 'danger'
}>()

const variantClasses: Record<'success' | 'warning' | 'danger', { bg: string; text: string }> = {
  success: { bg: 'bg-success-500/20', text: 'text-success-600' },
  warning: { bg: 'bg-warning-500/20', text: 'text-warning-600' },
  danger: { bg: 'bg-danger-500/20', text: 'text-danger-500' },
}
</script>

<template>
  <div :class="[variantClasses[variant].bg, 'px-4 py-3']">
    <p :class="[variantClasses[variant].text, 'text-center text-sm font-semibold']">
      {{ label }}
    </p>
  </div>
</template>
