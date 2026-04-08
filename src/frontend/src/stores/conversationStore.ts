import { defineStore } from 'pinia'
import { ref, computed } from 'vue'
import { conversationDAO } from '@/api/ConversationDAOImpl'
import { messageDAO } from '@/api/MessageDAOImpl'
import type { Conversation } from '@/domain/entities/Conversation'
import type { Message } from '@/domain/entities/Message'
import { useBookingStore } from '@/stores/bookingStore'

export const useConversationStore = defineStore('conversation', () => {
  const conversations = ref<Conversation[]>([])
  const messagesByConversation = ref<Record<number, Message[]>>({})
  const unreadCounts = ref<Record<number, number>>({})
  const loading = ref(false)
  const error = ref<string | null>(null)

  const lastMessages = computed<Record<number, Message | null>>(() => {
    const result: Record<number, Message | null> = {}
    for (const [id, msgs] of Object.entries(messagesByConversation.value)) {
      result[Number(id)] = msgs[msgs.length - 1] ?? null
    }
    return result
  })

  const unreadIds = computed(() => {
    const ids = new Set<number>()
    for (const [id, count] of Object.entries(unreadCounts.value)) {
      if (count > 0) ids.add(Number(id))
    }
    return ids
  })

  const totalUnreadCount = computed(() =>
    Object.values(unreadCounts.value).reduce((sum, count) => sum + count, 0),
  )

  const fetchAll = async () => {
    loading.value = true
    error.value = null
    try {
      conversations.value = await conversationDAO.getAll()

      await Promise.all(
        conversations.value.map(async (c) => {
          try {
            const [messages, { unreadCount }] = await Promise.all([
              messageDAO.getByConversation(c.id),
              messageDAO.getConversationUnreadCount(c.id),
            ])
            messagesByConversation.value[c.id] = messages
            unreadCounts.value[c.id] = unreadCount
          } catch {
            messagesByConversation.value[c.id] = []
            unreadCounts.value[c.id] = 0
          }
        }),
      )
    } catch (e: unknown) {
      error.value =
        e instanceof Error ? e.message : 'Erreur lors de la récupération des conversations'
      conversations.value = []
    } finally {
      loading.value = false
    }
  }

  const onNewMessage = (message: Message, currentConversationId?: number | null) => {
    const msgs = messagesByConversation.value[message.conversationId]
    if (msgs) {
      msgs.push(message)
    } else {
      messagesByConversation.value[message.conversationId] = [message]
    }

    if (message.conversationId !== currentConversationId) {
      unreadCounts.value[message.conversationId] =
        (unreadCounts.value[message.conversationId] ?? 0) + 1
    }

    // Invalider le cache du booking pour forcer un re-fetch avec le nouveau statut
    if (message.bookingId) {
      const bookingStore = useBookingStore()
      bookingStore.invalidate(message.bookingId)
    }
  }

  const markAsRead = async (conversationId: number) => {
    unreadCounts.value[conversationId] = 0

    try {
      await messageDAO.markAsRead(conversationId)
    } catch {
      try {
        const { unreadCount } = await messageDAO.getConversationUnreadCount(conversationId)
        unreadCounts.value[conversationId] = unreadCount
      } catch {
        // Le count sera corrigé au prochain fetchAll
      }
    }
  }

  const getOrCreateByListing = async (listingId: number): Promise<Conversation> => {
    const existing = await conversationDAO.getByListing(listingId)
    if (existing[0]) return existing[0]
    return await conversationDAO.create(listingId)
  }

  const clearConversations = () => {
    conversations.value = []
    messagesByConversation.value = {}
    unreadCounts.value = {}
    error.value = null
  }

  return {
    conversations,
    messagesByConversation,
    lastMessages,
    unreadCounts,
    unreadIds,
    totalUnreadCount,
    loading,
    error,
    fetchAll,
    onNewMessage,
    markAsRead,
    getOrCreateByListing,
    clearConversations,
  }
})

