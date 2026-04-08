<script setup lang="ts">
import { ref, computed, onMounted, onUnmounted } from 'vue'
import { useRoute } from 'vue-router'
import Breadcrumb from '@/presentation/components/commons/Breadcrumb.vue'
import type { BreadcrumbItem } from '@/presentation/components/commons/Breadcrumb.vue'
import ConversationSidebar from '@/presentation/components/messaging/ConversationSidebar.vue'
import ChatWindow from '@/presentation/components/messaging/ChatWindow.vue'
import { useConversationStore } from '@/stores/conversationStore'
import { useAuthStore } from '@/stores/authStore'
import { chatService } from '@/api/SignalRChatService'
import type { Message } from '@/domain/entities/Message'
import type { ConversationPreview } from '@/domain/entities/ConversationPreview'
import { parseUtcDate } from '@/utils/formatDate'

const breadcrumbItems: BreadcrumbItem[] = [
  { label: 'Accueil', to: '/', icon: 'fa-regular fa-house' },
  { label: 'Conversations' },
]

const route = useRoute()
const conversationStore = useConversationStore()
const authStore = useAuthStore()
const selectedId = ref<number | null>(null)

function toTimestamp(value: string | Date | undefined): number {
  if (!value) return 0
  const date = parseUtcDate(value instanceof Date ? value : String(value))
  const timestamp = date.getTime()
  return Number.isNaN(timestamp) ? 0 : timestamp
}

const sidebarConversations = computed<ConversationPreview[]>(() =>
  conversationStore.conversations
    .map((c) => {
      const lastMsg = conversationStore.lastMessages[c.id]
      const currentUserId = authStore.user?.userId
      const isBorrower = c.borrower && String(c.borrower.id) === String(currentUserId)
      const otherUser = isBorrower ? c.listing?.owner : c.borrower
      const lastActivityAt = lastMsg?.createdAt ?? c.updatedAt ?? c.createdAt
      return {
        id: c.id,
        userName: otherUser
          ? `${otherUser.firstName} ${otherUser.lastName.charAt(0)}.`
          : 'Utilisateur inconnu',
        userPhotoUrl: otherUser?.avatarPhotoUrl,
        isOnline: false,
        listingTitle: c.listing?.title ?? 'Annonce inconnue',
        lastMessage: lastMsg?.content ?? 'Aucun message',
        date: lastMsg
          ? parseUtcDate(lastMsg.createdAt as unknown as string).toLocaleDateString('fr-FR', {
              day: 'numeric',
              month: 'short',
            })
          : '',
        hasUnread: conversationStore.unreadIds.has(c.id),
        userPhone: otherUser?.phone,
        lastActivityTs: toTimestamp(lastActivityAt),
      }
    })
    .sort((a, b) => b.lastActivityTs - a.lastActivityTs)
    .map(({ lastActivityTs: _, ...conversation }) => conversation),
)

const selectedConversation = computed(() =>
  conversationStore.conversations.find((c) => c.id === selectedId.value),
)

async function selectConversation(id: number) {
  selectedId.value = id
  await conversationStore.markAsRead(id)
}

function goBackToList() {
  selectedId.value = null
}

/**
 * Gestion des messages reçus globalement pour mettre à jour les conversations en temps réel
 * @param message Le message reçu
 */
const onGlobalMessage = (message: Message) => {
  conversationStore.onNewMessage(message, selectedId.value)
}

/**
 * Connecte l'utilisateur à tous les groupes de conversation pour recevoir les messages en temps réel
 */
async function connectToAllGroups() {
  await chatService.start()
  await Promise.all(conversationStore.conversations.map((c) => chatService.joinGroup(c.id)))
}

onMounted(async () => {
  chatService.onMessageReceived(onGlobalMessage)
  await conversationStore.fetchAll()
  await connectToAllGroups()

  const convId = route.query.conversation
  if (convId) {
    await selectConversation(Number(convId))
  }
})

onUnmounted(() => {
  chatService.offMessageReceived(onGlobalMessage)
  chatService.disconnect()
})
</script>

<template>
  <div class="flex flex-col gap-4 p-4 md:p-6">
    <Breadcrumb :items="breadcrumbItems" />
    <h1 class="text-2xl font-bold text-accent-600 md:text-3xl">Messagerie</h1>

    <div
      class="grid grid-cols-1 grid-rows-[auto_1fr] overflow-hidden rounded-2xl border border-gray-200 md:grid-cols-[20rem_1fr]"
      style="height: calc(100vh - 220px)"
    >
      <ConversationSidebar
        :conversations="sidebarConversations"
        :selected-id="selectedId ?? -1"
        :loading="conversationStore.loading"
        :mobile-hidden="selectedId != null"
        @select="selectConversation"
      />

      <ChatWindow
        v-if="selectedConversation"
        :key="selectedConversation.id"
        :conversation="selectedConversation"
        @back="goBackToList"
      />
      <div
        v-else
        class="row-start-1 row-span-2 hidden items-center justify-center bg-white md:col-start-2 md:flex"
      >
        <p class="text-sm text-text-light">Sélectionnez une conversation</p>
      </div>
    </div>
  </div>
</template>
