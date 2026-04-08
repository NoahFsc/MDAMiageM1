<script setup lang="ts">
import { useRoute } from 'vue-router'
import Button from '@/presentation/components/commons/Button.vue'

defineProps<{ collapsed: boolean }>()

const route = useRoute()

const navItems = [
  { icon: 'fa-solid fa-house', label: 'Tableau de bord', to: '/admin' },
  { icon: 'fa-solid fa-users', label: 'Utilisateurs', to: '/admin/users' },
  { icon: 'fa-solid fa-rectangle-list', label: 'Annonces', to: '/admin/listings' },
  { icon: 'fa-solid fa-list', label: 'Catégories', to: '/admin/categories' },
  { icon: 'fa-solid fa-quote-right', label: 'Liste des avis', to: '/admin/reviews' },
]

function isActive(to: string) {
  if (to === '/admin') return route.path === '/admin'
  return route.path.startsWith(to)
}
</script>

<template>
  <aside
    class="flex flex-col min-h-screen bg-accent-600 shrink-0 transition-all duration-300 overflow-hidden"
    :class="collapsed ? 'w-16' : 'w-64'"
  >
    <div class="flex justify-center px-4 py-6">
      <RouterLink to="/">
        <img
          v-if="!collapsed"
          src="@/assets/images/logo.svg"
          alt="Logo MDA"
          class="h-10 brightness-0 invert"
        />
        <img
          v-else
          src="@/assets/images/favicon.svg"
          alt="Logo MDA"
          class="size-10 brightness-0 invert"
        />
      </RouterLink>
    </div>

    <nav class="flex flex-col gap-2 px-2">
      <Button
        v-for="item in navItems"
        :key="item.to"
        as="RouterLink"
        :to="item.to"
        :variant="isActive(item.to) ? 'fill' : 'ghost'"
        shade="sidebar"
        :class="collapsed ? 'w-full px-2 justify-center items-center flex size-12' : 'flex w-full justify-start items-center gap-2 py-3'"
      >
        <i :class="item.icon" class="shrink-0"></i>
        <span v-if="!collapsed" class="whitespace-nowrap">{{ item.label }}</span>
      </Button>
    </nav>
  </aside>
</template>
