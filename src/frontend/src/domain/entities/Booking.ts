export type BookingStatus =
  | 'PENDING'
  | 'CONFIRMED'
  | 'CONFIRMED_PHOTO_REQUIRED'
  | 'CONFIRMED_PHOTO_SENT'
  | 'IN_PROGRESS'
  | 'IN_PROGRESS_PHOTO_REQUIRED'
  | 'IN_PROGRESS_PHOTO_SENT'
  | 'FINISHED'
  | 'CANCELED'
  | 'REFUSED'

export interface Booking {
  id: number
  borrowerId: number
  listingId: number
  createdAt: string
  startDate: string
  endDate: string
  status: BookingStatus
  note?: number
  reviewDate?: string
  comment?: string
}

export interface CreateBookingPayload {
  conversationId: number
  borrowerId: number
  startDate: string
  endDate: string
  status?: BookingStatus
}

export interface BookingPhoto {
  id: number
  url: string
  index: number
}

export interface UserReview {
  bookingId: number
  note: number
  comment: string
  reviewDate: string | null
  listingId: number
  borrowerId: number
  borrower?: {
    username: string
    avatarPhotoUrl?: string
  }
}
