import type { Message } from '@/domain/entities/Message'

export type MessageHandler = (message: Message) => void

export interface IChatService {
  start(): Promise<void>
  joinGroup(conversationId: number): Promise<void>
  disconnect(): Promise<void>
  sendMessage(conversationId: number, content: string): Promise<void>
  onMessageReceived(handler: MessageHandler): void
  offMessageReceived(handler: MessageHandler): void
}
