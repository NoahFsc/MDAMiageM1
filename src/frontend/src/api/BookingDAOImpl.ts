import apiClient from '@/api/axios'
import type { IBookingDAO } from '@/domain/daos/IBookingDAO'
import type { Booking, BookingPhoto, BookingStatus, CreateBookingPayload, UserReview } from '@/domain/entities/Booking'

export class BookingDAO implements IBookingDAO {
  async create(payload: CreateBookingPayload): Promise<Booking> {
    const response = await apiClient.post<Booking>('/bookings', payload)
    return response.data
  }

  async getById(id: number): Promise<Booking> {
    const response = await apiClient.get<Booking>(`/bookings/${id}`)
    return response.data
  }

  async updateStatus(id: number, status: BookingStatus, photos?: File[]): Promise<Booking> {
    const formData = new FormData()
    formData.append('Status', status)

    if (photos) {
      for (const photo of photos) {
        formData.append('photos', photo)
      }
    }

    const response = await apiClient.patch<Booking>(`/bookings/${id}/status`, formData, {
      headers: { 'Content-Type': 'multipart/form-data' },
    })
    return response.data
  }

  async getPhotos(id: number): Promise<BookingPhoto[]> {
    const response = await apiClient.get<BookingPhoto[]>(`/bookings/${id}/photos`)
    return response.data
  }

  async addReview(bookingId: number, data: { rating: number; comment: string }): Promise<void> {
    await apiClient.post(`/bookings/${bookingId}/review`, { Note: data.rating, Comment: data.comment })
  }

  async getUserReviews(userId: number): Promise<UserReview[]> {
    const response = await apiClient.get<UserReview[]>(`/bookings/users/${userId}`)
    return (response.data ?? []).map((r) => ({
      ...r,
      borrower: r.borrower
        ? { username: r.borrower.username, avatarPhotoUrl: r.borrower.avatarPhotoUrl }
        : undefined,
    }))
  }
}

export const bookingDAO = new BookingDAO()
