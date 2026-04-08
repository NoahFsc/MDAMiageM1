import type { UserDocument } from '@/domain/entities/Document'

export type UserStatus = 'PENDING' | 'ACTIVE' | 'SUSPENDED' | 'BLOCKED'

export interface User {
  id: number
  username: string
  email: string
  firstName: string
  lastName: string
  phone?: string
  street?: string
  city?: string
  postalCode?: string
  status: UserStatus
  avatarPhotoUrl?: string
  averageRating?: number
  createdAt?: string
  documents?: UserDocument[]
}

export interface PublicUser {
  id: number
  username: string
  firstName: string
  lastName: string
  avatarPhotoUrl?: string
  city?: string
  createdAt?: string
  averageRating?: number
}
