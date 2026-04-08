export interface Message {
  id: number
  conversationId: number
  senderId: number
  content: string
  createdAt: Date
  isRead: boolean
  bookingId?: number
}

export interface CreateMessage {
  conversationId: number
  content: string
}
