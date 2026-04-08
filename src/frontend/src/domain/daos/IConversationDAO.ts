import type { Conversation } from '@/domain/entities/Conversation'

export interface IConversationDAO {
  getAll(): Promise<Conversation[]>
}
