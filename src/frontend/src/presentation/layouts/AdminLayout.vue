<script setup lang="ts">
import { ref, computed, watch } from 'vue'
import { useRouter, useRoute } from 'vue-router'
import { useAuthStore } from '@/stores/authStore'
import Sidebar from '@/presentation/components/admin/Sidebar.vue'
import Button from '@/presentation/components/commons/Button.vue'

const router = useRouter()
const route = useRoute()
const authStore = useAuthStore()

const collapsed = ref(false)
const mainRef = ref<HTMLElement | null>(null)

watch(route, () => {
  mainRef.value?.scrollTo({ top: 0 })
})

const userDisplayName = computed(() => authStore.user?.username || 'Profil')
const userInitial = computed(() => userDisplayName.value.charAt(0).toUpperCase())
const pageTitle = computed(() => route.meta.adminTitle ?? 'Vue d\'ensemble')
</script>

<template>
  <div class="flex min-h-screen bg-bg-500">
    <Sidebar :collapsed="collapsed" />

    <div class="flex flex-col flex-1 overflow-hidden">
      <header class="flex items-center justify-between px-6 py-4 bg-white border-b border-text-disabled/20">
        <div class="flex items-center gap-3">
          <Button variant="outline" shade="neutral" class="h-9 w-9 p-0 flex items-center justify-center" @click="collapsed = !collapsed">
            <i class="fa-solid text-sm" :class="collapsed ? 'fa-angles-right' : 'fa-angles-left'"></i>
          </Button>
          <h1 class="text-xl font-semibold text-text-darker">Administration - {{ pageTitle }}</h1>
        </div>

        <div class="flex items-center gap-4">
          <Button
            variant="fill"
            shade="primary"
            class="font-semibold rounded-full gap-2"
            @click="router.push('/')"
          >
            <i class="fa-solid fa-globe"></i>
            Retour au site public
          </Button>

          <Button variant="ghost" shade="neutral">
            <i class="fa-regular fa-bell text-xl"></i>
          </Button>

          <div class="flex items-center gap-2 text-text-dark">
            <div class="w-9 h-9 bg-accent-10 rounded-full flex items-center justify-center">
              <span class="font-semibold text-accent-500 text-sm">{{ userInitial }}</span>
            </div>
            <span class="font-semibold">{{ userDisplayName }}</span>
          </div>
        </div>
      </header>

      <main ref="mainRef" class="flex-1 p-8 overflow-auto">
        <RouterView />
      </main>
    </div>
  </div>
</template>
