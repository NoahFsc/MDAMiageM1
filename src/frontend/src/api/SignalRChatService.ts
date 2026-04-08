import {
  HubConnectionBuilder,
  HubConnectionState,
  LogLevel,
  type HubConnection,
} from '@microsoft/signalr'
import type { IChatService, MessageHandler } from '@/domain/services/IChatService'
import type { Message } from '@/domain/entities/Message'

const BASE_URL = import.meta.env.VITE_API_URL || 'http://localhost:5000/api'
const HUB_URL = BASE_URL.replace(/\/api\/?$/, '') + '/chatHub'
const TOKEN_KEY = 'auth_token'

export class SignalRChatService implements IChatService {
  private connection: HubConnection | null = null
  private handlers: Set<MessageHandler> = new Set()

  private buildConnection(): HubConnection {
    return new HubConnectionBuilder()
      .withUrl(HUB_URL, {
        accessTokenFactory: () => localStorage.getItem(TOKEN_KEY) ?? '',
      })
      .withAutomaticReconnect()
      .configureLogging(LogLevel.Warning)
      .build()
  }

  async start(): Promise<void> {
    if (!this.connection || this.connection.state === HubConnectionState.Disconnected) {
      this.connection = this.buildConnection()

      this.connection.on('ReceiveMessage', (message: Message) => {
        this.handlers.forEach((handler) => handler(message))
      })

      await this.connection.start()
    }
  }

  async joinGroup(conversationId: number): Promise<void> {
    if (!this.connection || this.connection.state !== HubConnectionState.Connected) {
      await this.start()
    }
    await this.connection!.invoke('JoinGroup', conversationId.toString())
  }

  async disconnect(): Promise<void> {
    if (this.connection && this.connection.state !== HubConnectionState.Disconnected) {
      await this.connection.stop()
    }
    this.connection = null
  }

  async sendMessage(conversationId: number, content: string): Promise<void> {
    if (!this.connection || this.connection.state !== HubConnectionState.Connected) {
      throw new Error('Not connected to chat hub')
    }
    await this.connection.invoke('SendMessage', conversationId, content)
  }

  onMessageReceived(handler: MessageHandler): void {
    this.handlers.add(handler)
  }

  offMessageReceived(handler: MessageHandler): void {
    this.handlers.delete(handler)
  }
}

export const chatService: IChatService = new SignalRChatService()
