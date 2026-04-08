<template>
  <div :class="circleClass" />
</template>

<script setup lang="ts">
import { computed } from 'vue'
import { cva, type VariantProps } from 'class-variance-authority'
import { cn } from '@/utils/cn'

const circleVariants = cva('absolute rounded-full -z-10 pointer-events-none', {
  variants: {
    size: {
      md: 'w-[85px] h-[85px]',
      lg: 'w-[100px] h-[100px]',
    },
    shade: {
      beige: 'bg-bg-beige',
      gray: 'bg-text-disabled',
    },
  },
  defaultVariants: {
    size: 'md',
    shade: 'beige',
  },
})

type CircleVariants = VariantProps<typeof circleVariants>

const props = withDefaults(
  defineProps<{
    size?: CircleVariants['size']
    shade?: CircleVariants['shade']
    class?: string
  }>(),
  {
    size: 'md',
    shade: 'beige',
    class: '',
  },
)

const circleClass = computed(() => {
  return cn(circleVariants({ size: props.size, shade: props.shade }), props.class)
})
</script>
