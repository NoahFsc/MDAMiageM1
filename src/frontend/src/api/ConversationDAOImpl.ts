import apiClient from '@/api/axios'
import type { IConversationDAO } from '@/domain/daos/IConversationDAO'
import type { Conversation } from '@/domain/entities/Conversation'

export class ConversationDAO implements IConversationDAO {
  async getAll(): Promise<Conversation[]> {
    const response = await apiClient.get<Conversation[]>('/conversations/user/me')
    return response.data
  }

  async getByListing(listingId: number): Promise<Conversation[]> {
    const response = await apiClient.get<Conversation[]>(`/conversations/listing/${listingId}`)
    return response.data
  }

  async create(listingId: number): Promise<Conversation> {
    const response = await apiClient.post<Conversation>('/conversations', { listingId })
    return response.data
  }
}

export const conversationDAO = new ConversationDAO()
