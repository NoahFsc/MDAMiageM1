<script setup lang="ts">
import type { AdminUserDto } from '@/domain/daos/IAdminDAO'
import type { UserStatus } from '@/domain/entities/User'
import Button from '@/presentation/components/commons/Button.vue'
import Tag from '@/presentation/components/commons/Tag.vue'

type TagShade = 'primary' | 'accent' | 'danger' | 'success' | 'neutral' | 'transparent'

const STATUS_CONFIG: Record<UserStatus, { label: string; shade: TagShade }> = {
  ACTIVE:    { label: 'ACTIF',      shade: 'success' },
  PENDING:   { label: 'EN ATTENTE', shade: 'transparent' },
  SUSPENDED: { label: 'SUSPENDU',   shade: 'neutral' },
  BLOCKED:   { label: 'BLOQUÉ',     shade: 'danger' },
}

defineProps<{
  users: AdminUserDto[]
  loading: boolean
}>()

defineEmits<{
  edit: [user: AdminUserDto]
  delete: [user: AdminUserDto]
}>()
</script>

<template>
  <div class="bg-white rounded-xl border border-text-disabled/20 overflow-hidden">
    <table class="w-full text-sm">
      <thead>
        <tr class="bg-accent-600 text-white">
          <th class="px-4 py-3 text-left font-semibold w-16">ID</th>
          <th class="px-4 py-3 text-left font-semibold">Nom</th>
          <th class="px-4 py-3 text-left font-semibold">Prénom</th>
          <th class="px-4 py-3 text-left font-semibold">Email</th>
          <th class="px-4 py-3 text-left font-semibold w-36">Statut</th>
          <th class="px-4 py-3 text-center font-semibold w-24">Actions</th>
        </tr>
      </thead>
      <tbody>
        <tr v-if="loading">
          <td colspan="6" class="py-16 text-center text-text-lighter">
            <i class="fa-solid fa-spinner fa-spin text-2xl text-accent-500" />
          </td>
        </tr>

        <tr v-else-if="users.length === 0">
          <td colspan="6" class="py-16 text-center text-text-lighter">
            Aucun utilisateur trouvé.
          </td>
        </tr>

        <template v-else>
          <tr
            v-for="user in users"
            :key="user.id"
            class="border-t border-text-disabled/20 hover:bg-bg-500 transition-colors"
          >
            <td class="px-4 py-3 text-text-darker font-medium">{{ user.id }}</td>
            <td class="px-4 py-3 text-text-darker">{{ user.lastName }}</td>
            <td class="px-4 py-3 text-text-darker">{{ user.firstName }}</td>
            <td class="px-4 py-3 text-text-light">{{ user.email }}</td>
            <td class="px-4 py-3">
              <Tag :shade="STATUS_CONFIG[user.status]?.shade ?? 'neutral'">
                {{ STATUS_CONFIG[user.status]?.label ?? user.status }}
              </Tag>
            </td>
            <td class="px-4 py-3">
              <div class="flex items-center justify-center gap-2">
                <Button
                  variant="fill"
                  shade="primary"
                  class="size-8 p-0 flex items-center justify-center"
                  title="Modifier l'utilisateur"
                  @click="$emit('edit', user)"
                >
                  <i class="fa-solid fa-pen text-sm" />
                </Button>
                <Button
                  variant="outline"
                  shade="danger"
                  class="size-8 p-0 flex items-center justify-center"
                  title="Supprimer l'utilisateur"
                  @click="$emit('delete', user)"
                >
                  <i class="fa-solid fa-trash text-sm" />
                </Button>
              </div>
            </td>
          </tr>
        </template>
      </tbody>
    </table>
  </div>
</template>
