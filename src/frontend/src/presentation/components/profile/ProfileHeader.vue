<script setup lang="ts">
import Button from '@/presentation/components/commons/Button.vue'
import UserAvatar from '@/presentation/components/commons/UserAvatar.vue'
import type { PublicUser } from '@/domain/entities/User'

const props = defineProps<{
  user: PublicUser
  isOwnProfile: boolean
  hasListings: boolean
  contactLoading?: boolean
}>()

const emit = defineEmits<{
  contact: []
}>()

function formatJoinDate(dateStr?: string): string {
  if (!dateStr) return '—'
  return new Date(dateStr).toLocaleDateString('fr-FR', { day: 'numeric', month: 'long', year: 'numeric' })
}

const initials = props.user.firstName.charAt(0).toUpperCase()
</script>

<template>
  <div class="bg-white rounded-2xl border border-gray-100 p-6 md:p-8">
    <div class="grid grid-cols-[auto_1fr] items-center md:items-start gap-x-5 md:gap-x-8 gap-y-4">
      <UserAvatar
        :initials="initials"
        :photo-url="user.avatarPhotoUrl"
        :alt="`${user.firstName} ${user.lastName}`"
        badge="online"
        :is-online="isOwnProfile"
        class="md:row-span-2 self-center md:self-auto"
      />

      <!-- Nom + bouton desktop -->
      <div class="flex items-start justify-between gap-4 min-w-0">
        <div class="min-w-0">
          <h1 class="text-2xl font-bold text-text-darker md:text-4xl">
            {{ user.firstName }} {{ user.lastName }}
          </h1>
          <p class="mt-1 text-xs text-text-dark md:text-lg">Décrivez-vous en quelques mots !</p>
        </div>
        <Button
          v-if="isOwnProfile"
          as="RouterLink"
          variant="fill"
          shade="accent"
          class="hidden md:inline-flex items-center gap-1.5 shrink-0 h-10 rounded-lg"
          to="/profile/edit"
        >
          <i class="fas fa-pencil text-sm" />
          Modifier mon profil
        </Button>
        <Button
          v-else-if="hasListings"
          variant="fill"
          shade="accent"
          class="hidden md:inline-flex items-center gap-1.5 shrink-0 h-10 rounded-lg"
          :disabled="contactLoading"
          @click="emit('contact')"
        >
          <i class="fas fa-envelope text-sm" />
          Contacter
        </Button>
      </div>

      <!-- Méta-infos -->
      <div class="col-span-2 md:col-span-1 md:self-end flex flex-col md:flex-row md:items-center gap-1.5 md:gap-6 text-sm text-text-lighter">
        <span class="flex items-center gap-1">
          <i class="fa-regular fa-location-dot fa-fw text-lg" />
          {{ user.city ?? 'Amiens, France' }}
        </span>
        <div class="flex items-center justify-between md:contents">
          <span class="flex items-center gap-1">
            <i class="fa-regular fa-calendar fa-fw text-lg" />
            A rejoint le {{ formatJoinDate(user.createdAt) }}
          </span>
          <span class="flex items-center gap-1 font-medium text-text-darker">
            <i class="fa-regular fa-star fa-fw text-lg text-primary-500" />
            {{ user.averageRating != null ? user.averageRating.toFixed(1) : '—' }}
          </span>
        </div>
      </div>
    </div>

    <!-- Bouton mobile -->
    <Button
      v-if="isOwnProfile"
      as="RouterLink"
      variant="fill"
      shade="accent"
      class="md:hidden mt-5 w-full inline-flex items-center justify-center gap-1.5 h-10 rounded-lg"
      to="/profile/edit"
    >
      <i class="fas fa-pencil text-sm" />
      Modifier mon profil
    </Button>
    <Button
      v-else-if="hasListings"
      variant="fill"
      shade="accent"
      class="md:hidden mt-5 w-full inline-flex items-center justify-center gap-1.5 h-10 rounded-lg"
      :disabled="contactLoading"
      @click="emit('contact')"
    >
      <i class="fas fa-envelope text-sm" />
      Contacter
    </Button>
  </div>
</template>
