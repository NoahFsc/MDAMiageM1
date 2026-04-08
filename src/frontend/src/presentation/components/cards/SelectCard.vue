<script setup lang="ts">
import { computed } from 'vue'
import { cva, type VariantProps } from 'class-variance-authority'
import { cn } from '@/utils/cn'

const selectCardVariants = cva(
  'w-full bg-white rounded-2xl p-4 gap-2.5 shadow-[0_1px_2px_0_rgba(0,0,0,0.05),inset_0_0_0_0px_transparent] transition-[background-color,box-shadow] duration-500 focus:outline-none flex flex-col',
  {
    variants: {
      shade: {
        accent:
          'hover:bg-accent-10 hover:shadow-[0_1px_2px_0_rgba(0,0,0,0.05),inset_0_0_0_2px_#2d4f2b] focus:shadow-[0_1px_2px_0_rgba(0,0,0,0.05),inset_0_0_0_4px_#2d4f2b]',
        primary:
          'hover:bg-primary-10 hover:shadow-[0_1px_2px_0_rgba(0,0,0,0.05),inset_0_0_0_2px_#ffb823] focus:shadow-[0_1px_2px_0_rgba(0,0,0,0.05),inset_0_0_0_4px_#ffb823]',
      },
    },
    defaultVariants: {
      shade: 'accent',
    },
  },
)

type SelectCardVariants = VariantProps<typeof selectCardVariants>

const props = withDefaults(
  defineProps<{
    icon: string
    link: string
    title: string
    description: string
    buttonText: string
    shade?: SelectCardVariants['shade']
  }>(),
  {
    shade: 'accent',
  },
)

const cardClass = computed(() => cn(selectCardVariants({ shade: props.shade })))

const iconBgClass = computed(() =>
  props.shade === 'primary' ? 'bg-primary-10' : 'bg-accent-10',
)

const colorClass = computed(() =>
  props.shade === 'primary' ? 'text-primary-500' : 'text-accent-500',
)
</script>

<template>
  <RouterLink :to="`${link}`" :class="cardClass">
    <!-- Header avec icon et title -->
    <div class="flex items-center gap-4">
      <div :class="`p-2 rounded-lg flex items-center justify-center ${iconBgClass}`">
        <i :class="`fa-regular ${icon} text-xl ${colorClass}`"></i>
      </div>
      <h3 class="text-2xl font-semibold text-text-darker">
        {{ title }}
      </h3>
    </div>

    <!-- Description -->
    <p class="text-text-light">
      {{ description }}
    </p>

    <!-- Button -->
    <div>
      <span :class="`px-0 py-0 flex items-center gap-2 font-bold ${colorClass}`">
        {{ buttonText }}
        <i class="fa-solid fa-arrow-right"></i>
      </span>
    </div>
  </RouterLink>
</template>