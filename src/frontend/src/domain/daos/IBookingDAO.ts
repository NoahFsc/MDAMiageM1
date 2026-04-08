import type { Booking, BookingPhoto, BookingStatus, CreateBookingPayload, UserReview } from '@/domain/entities/Booking'

export interface IBookingDAO {
  create(payload: CreateBookingPayload): Promise<Booking>
  getById(id: number): Promise<Booking>
  updateStatus(id: number, status: BookingStatus, photos?: File[]): Promise<Booking>
  getPhotos(id: number): Promise<BookingPhoto[]>
  addReview(bookingId: number, data: { rating: number; comment: string }): Promise<void>
  getUserReviews(userId: number): Promise<UserReview[]>
}
