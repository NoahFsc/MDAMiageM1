export interface ConversationPreview {
  id: number
  userName: string
  userPhotoUrl?: string
  isOnline: boolean
  listingTitle: string
  lastMessage: string
  date: string
  hasUnread: boolean
  userPhone?: string
}
