<script setup lang="ts">
import { computed } from 'vue'
import { RouterLink, type RouteLocationRaw } from 'vue-router'
import { cva, type VariantProps } from 'class-variance-authority'
import { cn } from '@/utils/cn'

defineEmits<{
  click: [event: MouseEvent]
}>()

const buttonVariants = cva(
  'px-4 py-2 font-medium text-sm cursor-pointer transition-all duration-200 ease-in-out rounded-lg disabled:cursor-not-allowed disabled:opacity-50',
  {
    variants: {
      variant: {
        fill: 'border-none focus:outline-none focus:ring-2 focus:ring-offset-2 focus:ring-offset-white active:scale-95 disabled:bg-gray-disabled disabled:text-text-darker disabled:hover:bg-gray-disabled',
        outline:
          'bg-transparent border-2 focus:outline-none focus:ring-2 focus:ring-offset-2 active:scale-95 disabled:border-gray-disabled disabled:hover:bg-transparent disabled:hover:border-gray-disabled',
        ghost:
          'bg-transparent border-none focus:outline-none focus:ring-2 focus:ring-offset-2 active:scale-95 disabled:hover:bg-transparent',
        select:
          'bg-transparent border-2 rounded-full focus:outline-none focus:ring-2 focus:ring-offset-2 active:scale-95 disabled:hover:bg-transparent',
        chip:
          'bg-white border border-gray-200 rounded-full focus:outline-none focus:ring-2 focus:ring-offset-2 active:scale-95 disabled:hover:bg-transparent',
      },
      shade: {
        primary: 'focus:ring-primary-500',
        accent: 'focus:ring-accent-500',
        danger: 'focus:ring-danger-500',
        neutral: 'focus:ring-text-light',
        sidebar: 'focus:ring-primary-500',
      },
    },
    compoundVariants: [
      // Fill
      {
        variant: 'fill',
        shade: 'primary',
        class: 'text-text-darker bg-primary-500 hover:bg-primary-600 active:bg-primary-600',
      },
      {
        variant: 'fill',
        shade: 'accent',
        class: 'text-white bg-accent-500 hover:bg-accent-600 active:bg-accent-600',
      },
      {
        variant: 'fill',
        shade: 'danger',
        class: 'text-white bg-danger-500 hover:bg-danger-500/90 active:bg-danger-500/80',
      },
      {
        variant: 'fill',
        shade: 'neutral',
        class: 'text-white bg-text-light hover:bg-text-dark active:bg-text-darker',
      },

      // Outline
      {
        variant: 'outline',
        shade: 'primary',
        class:
          'text-primary-500 border-primary-500 hover:bg-primary-10 hover:border-primary-600 hover:text-primary-600 active:border-primary-600 disabled:text-text-darker disabled:hover:text-text-darker',
      },
      {
        variant: 'outline',
        shade: 'accent',
        class:
          'text-accent-500 border-accent-500 hover:bg-accent-10 hover:border-accent-600 hover:text-accent-600 active:border-accent-600 disabled:text-text-darker disabled:hover:text-text-darker',
      },
      {
        variant: 'outline',
        shade: 'danger',
        class:
          'text-danger-500 border-danger-500 hover:bg-danger-500/10 hover:border-danger-500/90 active:border-danger-500/80 disabled:text-text-darker disabled:hover:text-text-darker',
      },
      {
        variant: 'outline',
        shade: 'neutral',
        class:
          'text-text-dark border-text-light hover:bg-text-lighter/10 hover:border-text-dark active:border-text-darker disabled:text-text-disabled disabled:hover:text-text-disabled',
      },

      // Ghost
      {
        variant: 'ghost',
        shade: 'primary',
        class:
          'text-primary-500 hover:bg-primary-10 active:bg-primary-10 disabled:text-primary-400 disabled:hover:text-primary-400',
      },
      {
        variant: 'ghost',
        shade: 'accent',
        class:
          'text-accent-500 hover:bg-accent-10 active:bg-accent-10 disabled:text-accent-400 disabled:hover:text-accent-400',
      },
      {
        variant: 'ghost',
        shade: 'danger',
        class:
          'text-danger-500 hover:bg-danger-500/10 active:bg-danger-500/10 disabled:text-danger-500/50 disabled:hover:text-danger-500/50',
      },
      {
        variant: 'ghost',
        shade: 'neutral',
        class:
          'text-text-dark hover:bg-text-lighter/10 active:bg-text-lighter/20 disabled:text-text-disabled disabled:hover:text-text-disabled',
      },

      // Select
      {
        variant: 'select',
        shade: 'primary',
        class:
          'text-primary-500 border-primary-500 hover:bg-primary-10 hover:border-primary-600 hover:text-primary-600 active:border-primary-600 disabled:text-primary-400 disabled:border-primary-400 disabled:hover:border-primary-400 disabled:hover:text-primary-400',
      },
      {
        variant: 'select',
        shade: 'accent',
        class:
          'text-accent-500 border-accent-500 hover:bg-accent-10 hover:border-accent-600 hover:text-accent-600 active:border-accent-600 disabled:text-accent-400 disabled:border-accent-400 disabled:hover:border-accent-400 disabled:hover:text-accent-400',
      },
      {
        variant: 'select',
        shade: 'danger',
        class:
          'text-danger-500 border-danger-500 hover:bg-danger-500/10 hover:border-danger-500/90 active:border-danger-500/80 disabled:text-danger-500/50 disabled:border-danger-500/50 disabled:hover:border-danger-500/50 disabled:hover:text-danger-500/50',
      },
      {
        variant: 'select',
        shade: 'neutral',
        class:
          'text-text-dark border-text-light hover:bg-text-lighter/10 hover:border-text-dark active:border-text-darker disabled:text-text-disabled disabled:border-text-disabled disabled:hover:border-text-disabled disabled:hover:text-text-disabled',
      },

      // Sidebar
      {
        variant: 'fill',
        shade: 'sidebar',
        class: 'text-text-darker bg-primary-500 hover:bg-primary-600 active:bg-primary-600',
      },
      {
        variant: 'ghost',
        shade: 'sidebar',
        class: 'text-white hover:bg-white/10 hover:text-primary-500 active:bg-white/10 disabled:text-white/50 disabled:hover:text-white/50',
      },

      // Chip
      {
        variant: 'chip',
        shade: 'primary',
        class:
          'text-text-dark font-medium border-gray-200 hover:bg-gray-50 hover:border-gray-300 active:bg-gray-100',
      },
      {
        variant: 'chip',
        shade: 'accent',
        class:
          'text-text-dark font-medium border-gray-200 hover:bg-gray-50 hover:border-gray-300 active:bg-gray-100',
      },
      {
        variant: 'chip',
        shade: 'danger',
        class:
          'text-text-dark font-medium border-gray-200 hover:bg-gray-50 hover:border-gray-300 active:bg-gray-100',
      },
      {
        variant: 'chip',
        shade: 'neutral',
        class:
          'text-text-dark font-medium border-gray-200 hover:bg-gray-50 hover:border-gray-300 active:bg-gray-100',
      },
    ],
    defaultVariants: {
      variant: 'fill',
      shade: 'accent',
    },
  },
)

type ButtonVariants = VariantProps<typeof buttonVariants>

const props = withDefaults(
  defineProps<{
    variant: ButtonVariants['variant']
    shade: ButtonVariants['shade']
    as?: 'button' | 'a' | 'RouterLink'
    to?: RouteLocationRaw
    href?: string
    class?: string
  }>(),
  {
    as: 'button',
    class: '',
    to: undefined,
    href: undefined,
  },
)

const tag = computed(() => {
  if (props.as === 'RouterLink') return RouterLink
  return props.as
})

const linkProps = computed(() => {
  if (props.as === 'RouterLink') return { to: props.to }
  if (props.as === 'a') return { href: props.href }
  return {}
})

const buttonClass = computed(() => {
  return cn(buttonVariants({ variant: props.variant, shade: props.shade }), props.class)
})
</script>

<template>
  <component :is="tag" :class="buttonClass" v-bind="linkProps" @click.stop="$emit('click', $event)">
    <slot />
  </component>
</template>