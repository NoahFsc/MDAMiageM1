<script setup lang="ts">
import { computed } from 'vue'
import { useRoute, useRouter } from 'vue-router'
import { useAuthStore } from '@/stores/authStore'
import Button from '@/presentation/components/commons/Button.vue'

type MenuItem = {
  label: string
  to: string
  icon: string
}

defineProps<{
  isOpen: boolean
}>()

const emit = defineEmits<{
  close: []
}>()

const route = useRoute()
const router = useRouter()
const authStore = useAuthStore()

const menuItems: MenuItem[] = [
  { label: 'Accueil', to: '/', icon: 'fa-regular fa-house' },
  { label: 'Catalogue', to: '/catalog', icon: 'fa-regular fa-briefcase' },
  { label: 'Contact', to: '/contact', icon: 'fa-regular fa-envelope' },
  { label: 'Messagerie', to: '/inbox', icon: 'fa-regular fa-messages' },
]

const goToDeposit = () => {
  emit('close')
  router.push('/listings/new')
}

const userDisplayName = computed(() => {
  return authStore.user?.username || 'Profil'
})

const userInitial = computed(() => userDisplayName.value.charAt(0).toUpperCase())

const logout = () => {
  authStore.clearAuth()
  emit('close')
  router.push('/')
}
</script>

<template>
  <Transition name="fade">
    <div v-if="isOpen" class="fixed inset-0 z-40 bg-black/30" @click="emit('close')"></div>
  </Transition>

  <Transition name="slide-right">
    <aside v-if="isOpen" class="lg:hidden fixed inset-0 z-50 flex flex-col bg-white px-4 py-4">
      <div class="flex items-center justify-between">
        <div class="flex items-center gap-2 min-w-0">
          <img src="@/assets/images/logo.svg" alt="Logo MDA" class="h-8 w-auto" />
        </div>

        <Button
          variant="ghost"
          shade="neutral"
          class="h-10 w-10"
          aria-label="Fermer le menu"
          @click="emit('close')"
        >
          <i class="fa-solid fa-xmark text-lg" />
        </Button>
      </div>

      <nav class="mt-6 space-y-2">
        <RouterLink
          v-for="item in menuItems"
          :key="item.to"
          :to="item.to"
          class="group flex items-center gap-3 rounded-md px-2 py-2 text-base transition-colors duration-200"
          :class="route.path === item.to ? 'font-semibold' : ''"
          @click="emit('close')"
        >
          <i :class="item.icon + ' text-text-darker'" />
          <span
            :class="
              route.path === item.to
                ? 'text-text-darker'
                : 'text-text-light group-hover:text-text-darker'
            "
          >
            {{ item.label }}
          </span>
        </RouterLink>
      </nav>

      <div class="mt-auto border-t border-text-disabled/50 pt-3">
        <Button
          variant="fill"
          shade="primary"
          class="w-full rounded-lg font-semibold h-12"
          @click="goToDeposit"
        >
          <i class="fa-regular fa-circle-plus"></i>
          Déposer une annonce
        </Button>

        <div
          v-if="authStore.isAuthenticated"
          class="mt-3 flex items-center justify-between rounded-lg bg-accent-10 p-3 h-17"
        >
          <RouterLink to="/profile" class="flex items-center gap-2 min-w-0" @click="emit('close')">
            <div
              class="flex h-8 w-8 shrink-0 items-center justify-center rounded-full bg-warning-500 text-white overflow-hidden"
            >
              <p class="text-sm">{{ userInitial }}</p>
            </div>
            <div>
              <p class="text-sm font-medium text-text-dark">{{ userDisplayName }}</p>
              <p class="text-xs text-text-lighter">Connecté</p>
            </div>
          </RouterLink>
          <button
            class="cursor-pointer text-text-lighter hover:text-text-darker transition-colors p-1"
            aria-label="Se déconnecter"
            @click="logout"
          >
            <i class="fa-regular fa-arrow-right-from-bracket text-lg"></i>
          </button>
        </div>

        <RouterLink
          v-else
          to="/login"
          class="mt-3 flex items-center justify-between rounded-lg bg-accent-10 p-3 h-17"
          @click="emit('close')"
        >
          <div class="flex items-center gap-2">
            <div
              class="flex h-8 w-8 items-center justify-center rounded-full bg-text-disabled text-white"
            >
              <p class="text-sm">I</p>
            </div>
            <div>
              <p class="text-sm font-medium text-text-dark">Invité</p>
              <p class="text-xs text-text-lighter">Non connecté</p>
            </div>
          </div>
          <i class="fa-solid fa-arrow-right-to-bracket text-text-lighter"></i>
        </RouterLink>
      </div>
    </aside>
  </Transition>
</template>

<style scoped>
.fade-enter-active,
.fade-leave-active {
  transition: opacity 0.35s ease;
}

.fade-enter-from,
.fade-leave-to {
  opacity: 0;
}

.slide-right-enter-active,
.slide-right-leave-active {
  transition: transform 0.4s ease;
}

.slide-right-enter-from,
.slide-right-leave-to {
  transform: translateX(100%);
}
</style>
