<script setup lang="ts">
import UserAvatar from '@/presentation/components/commons/UserAvatar.vue'
import type { ConversationPreview } from '@/domain/entities/ConversationPreview'

withDefaults(
  defineProps<{
    conversation: ConversationPreview
    withBorder?: boolean
  }>(),
  {
    withBorder: false,
  },
)

defineEmits<{
  click: [conversationId: number]
}>()
</script>

<template>
  <button
    class="relative flex w-full items-center gap-3 p-4 pl-5 text-left transition-colors duration-200 cursor-pointer hover:bg-bg-500"
    @click="$emit('click', conversation.id)"
  >
    <span v-if="withBorder" class="absolute left-0 top-0 bottom-0 w-1 bg-accent-500" />
    <UserAvatar
      :initials="conversation.userName.charAt(0).toUpperCase()"
      :photo-url="conversation.userPhotoUrl"
      :alt="conversation.userName"
      :badge="'online'"
      :is-online="conversation.isOnline"
      size="md"
      class="shrink-0"
    />

    <!-- Contenu central -->
    <div class="flex min-w-0 flex-1 flex-col">
      <div class="flex items-baseline justify-between gap-2">
        <span class="truncate text-sm font-bold text-text-darker">{{ conversation.userName }}</span>
        <span class="shrink-0 text-xs text-text-lighter">{{ conversation.date }}</span>
      </div>
      <span class="truncate text-xs font-semibold text-text-dark mt-1">{{
        conversation.listingTitle
      }}</span>
      <span
        class="truncate text-xs"
        :class="conversation.hasUnread ? 'font-semibold text-text-darker' : 'text-text-lighter'"
        >{{ conversation.lastMessage }}</span
      >
    </div>
  </button>
</template>
