export interface ConversationUser {
  id: number
  username: string
  firstName: string
  lastName: string
  avatarPhotoUrl?: string
  phone?: string
}

export interface ConversationListing {
  id: number
  title: string
  owner: ConversationUser
  photoUrl?: string
  ownerCity?: string
  status?: string
}

export interface Conversation {
  id: number
  listing: ConversationListing
  borrower: ConversationUser
  createdAt: string
  updatedAt: string
}

export interface CreateConversation {
  listingId: number
}
