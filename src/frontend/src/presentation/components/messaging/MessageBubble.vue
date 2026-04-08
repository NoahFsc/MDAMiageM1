<script setup lang="ts">
import { computed } from 'vue'
import UserAvatar from '@/presentation/components/commons/UserAvatar.vue'
import type { Message } from '@/domain/entities/Message'
import { parseUtcDate } from '@/utils/formatDate'

const props = withDefaults(
  defineProps<{
    message: Message
    currentUserId: string
    senderInitial?: string
    senderPhotoUrl?: string
  }>(),
  {
    senderInitial: '?',
    senderPhotoUrl: undefined,
  },
)

const isMine = computed(() => String(props.message.senderId) === props.currentUserId)

const formattedTime = computed(() => {
  const date = parseUtcDate(props.message.createdAt as unknown as string)
  return date.toLocaleTimeString('fr-FR', { hour: '2-digit', minute: '2-digit' })
})
</script>

<template>
  <div class="flex" :class="isMine ? 'justify-end' : 'justify-start'">
    <div v-if="!isMine" class="mr-2 flex shrink-0 items-end self-end">
      <UserAvatar :initials="senderInitial" :photo-url="senderPhotoUrl" size="sm" />
    </div>

    <div class="flex max-w-3/4 flex-col" :class="isMine ? 'items-end' : 'items-start'">
      <div
        class="rounded-2xl px-4 py-3"
        :class="
          isMine
            ? 'rounded-2xl rounded-br-none bg-accent-500 text-white'
            : 'rounded-2xl rounded-bl-none bg-gray-100 text-text-darker'
        "
      >
        <p class="whitespace-pre-wrap wrap-break-word text-sm leading-relaxed">
          {{ message.content }}
        </p>
      </div>

      <div
        class="mt-1 flex items-center gap-1 text-xs text-text-lighter"
        :class="isMine ? 'pr-1' : ''"
      >
        <span>{{ formattedTime }}</span>
        <i
          v-if="isMine"
          class="fas fa-check-double text-xs"
          :class="message.isRead ? 'text-accent-500' : 'text-text-lighter'"
        />
      </div>
    </div>
  </div>
</template>
