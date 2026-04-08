<script setup lang="ts">
import { computed } from 'vue'
import Breadcrumb from '@/presentation/components/commons/Breadcrumb.vue'
import type { BreadcrumbItem } from '@/presentation/components/commons/Breadcrumb.vue'
import ProfileEditForm from '@/presentation/components/forms/ProfileEditForm.vue'
import UserAvatar from '@/presentation/components/commons/UserAvatar.vue'
import { useUserStore } from '@/stores/userStore'

const userStore = useUserStore()

const breadcrumbItems: BreadcrumbItem[] = [
  { label: 'Accueil', to: '/', icon: 'fa-regular fa-house' },
  { label: 'Espace personnel', to: '/profile' },
  { label: 'Modification du profil' },
]

const initials = computed(() => {
  if (!userStore.user) return '?'
  return userStore.user.firstName.charAt(0).toUpperCase()
})
</script>

<template>
  <div class="p-6">
      <Breadcrumb :items="breadcrumbItems" />

      <!-- En-tête -->
      <div class="mt-4 md:mt-8 flex items-center gap-5 md:gap-8">
        <!-- Avatar avec bouton d'édition -->
        <UserAvatar
          :initials="initials"
          :photo-url="userStore.user?.avatarPhotoUrl"
          :alt="userStore.fullName"
          badge="edit"
          class="shrink-0"
        />

        <!-- Titre et description -->
        <div>
          <h1 class="text-2xl md:text-4xl font-bold text-text-darker">Modifier mon profil</h1>
          <p class="mt-1 text-xs md:text-lg text-text-light max-w-2xl">
            Mettez à jour vos informations personnelles et gérez vos préférences de confidentialité.
          </p>
        </div>
      </div>

      <!-- Formulaire -->
      <div class="mt-6">
        <ProfileEditForm />
      </div>
  </div>
</template>
