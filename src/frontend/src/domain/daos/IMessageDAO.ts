import type { Message } from '@/domain/entities/Message'

export interface IMessageDAO {
  getByConversation(conversationId: number): Promise<Message[]>
  markAsRead(conversationId: number): Promise<{ markedCount: number }>
  getUnreadCount(): Promise<{ unreadCount: number }>
  getConversationUnreadCount(conversationId: number): Promise<{ unreadCount: number }>
}
