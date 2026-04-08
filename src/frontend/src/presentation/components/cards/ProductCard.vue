<script setup lang="ts">
import { RouterLink } from 'vue-router'
import Tag from '@/presentation/components/commons/Tag.vue'
import DropdownMenu from '@/presentation/components/commons/DropdownMenu.vue'
import type { DropdownItem } from '@/presentation/components/commons/DropdownMenu.vue'

withDefaults(
  defineProps<{
    link: string
    title: string
    description: string
    productImageUrl: string
    userName: string
    distance: string
    tags: Array<{
      label: string
      shade?: 'primary' | 'accent' | 'danger' | 'success' | 'neutral' | 'transparent'
    }>
    userProfilePictureUrl?: string
    menuItems?: DropdownItem[]
  }>(),
  {
    userProfilePictureUrl: undefined,
    menuItems: undefined,
  },
)
</script>

<template>
  <RouterLink
    :to="`${link}`"
    class="bg-white rounded-2xl gap-3 shadow-[0_1px_2px_0_rgba(0,0,0,0.05)] hover:shadow-[0_4px_6px_0_rgba(0,0,0,0.1)] transition-shadow duration-300 focus:outline-none flex flex-col w-full"
  >
    <!-- Image du produit avec tag superposé -->
    <div class="relative flex items-center justify-center">
      <div class="absolute top-3 left-3 z-10 flex flex-row gap-1 flex-wrap">
        <Tag v-for="(tag, idx) in tags" :key="idx" :shade="tag.shade ?? 'primary'">{{ tag.label }}</Tag>
      </div>

      <div v-if="menuItems" class="absolute top-3 right-3 z-10" @click.prevent.stop>
        <DropdownMenu :items="menuItems" align="right">
          <template #trigger>
            <button
              class="flex size-10 items-center justify-center rounded-full bg-white/90 shadow-sm backdrop-blur-sm transition-colors hover:bg-white cursor-pointer border border-gray-200"
            >
              <i class="fa-solid fa-ellipsis text-sm text-text-placeholder" />
            </button>
          </template>
        </DropdownMenu>
      </div>

      <img
        v-if="productImageUrl"
        :src="productImageUrl"
        :alt="title"
        loading="lazy"
        class="w-full h-32 object-cover rounded-t-2xl"
      />
      <div v-else class="w-full h-32 bg-gray-100 rounded-lg flex items-center justify-center">
        <i :class="`fa-regular fa-cube text-4xl text-text-light`" />
      </div>
    </div>

    <div class="py-5">
      <!-- Titre -->
      <h3 class="mx-4 mb-2 text-xl font-semibold text-text-darker line-clamp-1">
        {{ title }}
      </h3>

      <!-- Description -->
      <p class="mx-4 mb-4 text-text-lighter text-sm line-clamp-3 overflow-hidden">
        {{ description }}
      </p>

      <!-- Footer avec user et distance -->
      <div class="mx-4 pt-4 flex items-center justify-between border-t border-gray-100">
        <div class="flex items-center gap-2">
          <div class="w-6 h-6 bg-accent-500 rounded-full flex items-center justify-center">
            <img
              v-if="userProfilePictureUrl"
              :src="userProfilePictureUrl"
              :alt="userName"
              class="w-full h-full object-cover rounded-full"
              loading="lazy"
            />
            <span v-else class="text-white text-xs">{{ userName.charAt(0).toUpperCase() }}</span>
          </div>
          <span class="text-sm text-text-lighter">{{ userName }}</span>
        </div>
        <span class="text-sm text-accent-500">{{ distance }}</span>
      </div>
    </div>
  </RouterLink>
</template>
