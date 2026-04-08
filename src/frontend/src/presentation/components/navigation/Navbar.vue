<script setup lang="ts">
import { computed, ref } from 'vue'
import { useRouter } from 'vue-router'
import { useAuthStore } from '@/stores/authStore'
import Button from '@/presentation/components/commons/Button.vue'
import DropdownMenu, { type DropdownItem } from '@/presentation/components/commons/DropdownMenu.vue'
import BurgerMenu from '@/presentation/components/navigation/BurgerMenu.vue'
import NavLink from '@/presentation/components/navigation/NavLink.vue'

const router = useRouter()
const isBurgerMenuOpen = ref(false)
const authStore = useAuthStore()

const userDisplayName = computed(() => {
  return authStore.user?.username || 'Profil'
})

const userInitial = computed(() => userDisplayName.value.charAt(0).toUpperCase())

const profileMenuItems = computed<DropdownItem[]>(() => [
  { icon: 'fa-regular fa-user', label: 'Espace personnel', to: '/profile' },
  { icon: 'fa-regular fa-comments', label: 'Messagerie', to: '/inbox' },
  ...(authStore.user?.isAdmin
    ? [{ icon: 'fa-regular fa-hammer', label: 'Administration', to: '/admin' }]
    : []
  ),
  {
    icon: 'fa-regular fa-arrow-right-from-bracket',
    label: 'Déconnexion',
    variant: 'danger',
    action: () => {
      authStore.clearAuth()
      router.push('/')
    },
  },
])
</script>

<template>
  <nav class="bg-white">
    <div
      class="lg:hidden flex items-center justify-between border-b border-text-disabled/40 px-4 py-3"
    >
      <RouterLink to="/" class="flex items-center min-w-0">
        <img src="@/assets/images/logo.svg" alt="Logo MDA" class="h-8 w-auto" />
      </RouterLink>

      <Button
        variant="ghost"
        shade="neutral"
        class="h-10 w-10"
        aria-label="Ouvrir le menu"
        @click="isBurgerMenuOpen = true"
      >
        <i class="fa-solid fa-bars text-lg"></i>
      </Button>
    </div>

    <div
      class="hidden lg:flex w-full items-center justify-between mx-auto max-w-7xl py-4 px-8 border-b border-text-disabled/20"
    >
      <RouterLink to="/" class="flex items-center">
        <img src="@/assets/images/logo.svg" alt="Logo MDA" class="h-10" />
      </RouterLink>
      <div class="flex items-center gap-8">
        <NavLink to="/" label="Accueil" />
        <NavLink to="/catalog" label="Catalogue" />
        <NavLink to="/contact" label="Contact" />
        <Button
          variant="fill"
          shade="primary"
          class="rounded-full font-semibold"
          @click="$router.push('/listings/new')"
        >
          <i class="fa-regular fa-circle-plus"></i> Déposer une annonce
        </Button>
      </div>
      <div v-if="authStore.isAuthenticated" class="flex items-center gap-6">
        <Button variant="ghost" shade="neutral">
          <i class="fa-regular fa-bell text-xl"></i>
        </Button>
        <DropdownMenu :items="profileMenuItems" align="right">
          <template #trigger>
            <button
              class="flex items-center gap-2 text-text-dark hover:text-text-darker transition-colors cursor-pointer"
            >
              <div
                class="w-10 h-10 bg-accent-10 rounded-full flex items-center justify-center overflow-hidden"
              >
                <span class="font-semibold text-accent-500">{{ userInitial }}</span>
              </div>
              <span class="font-semibold">{{ userDisplayName }}</span>
            </button>
          </template>
        </DropdownMenu>
      </div>
      <Button
        v-else
        variant="fill"
        shade="primary"
        class="font-semibold"
        @click="$router.push('/login')"
      >
        <i class="fa-solid fa-regular fa-arrow-right-to-bracket"></i>
        Se connecter
      </Button>
    </div>

    <BurgerMenu :is-open="isBurgerMenuOpen" @close="isBurgerMenuOpen = false" />
  </nav>
</template>
