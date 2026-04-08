import apiClient from '@/api/axios'
import type { IMessageDAO } from '@/domain/daos/IMessageDAO'
import type { Message } from '@/domain/entities/Message'

export class MessageDAO implements IMessageDAO {
  async getByConversation(conversationId: number): Promise<Message[]> {
    const response = await apiClient.get<Message[]>(`/messages/conversation/${conversationId}`)
    return response.data
  }

  async markAsRead(conversationId: number): Promise<{ markedCount: number }> {
    const response = await apiClient.put<{ markedCount: number }>(
      `/messages/conversation/${conversationId}/mark-as-read`,
    )
    return response.data
  }

  async getUnreadCount(): Promise<{ unreadCount: number }> {
    const response = await apiClient.get<{ unreadCount: number }>('/messages/unread-count')
    return response.data
  }

  async getConversationUnreadCount(conversationId: number): Promise<{ unreadCount: number }> {
    const response = await apiClient.get<{ unreadCount: number }>(
      `/messages/conversation/${conversationId}/unread-count`,
    )
    return response.data
  }
}

export const messageDAO = new MessageDAO()

