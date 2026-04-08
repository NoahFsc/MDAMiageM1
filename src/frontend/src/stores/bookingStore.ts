import { defineStore } from 'pinia'
import { ref } from 'vue'
import { bookingDAO } from '@/api/BookingDAOImpl'
import type { Booking, BookingPhoto, BookingStatus, CreateBookingPayload, UserReview } from '@/domain/entities/Booking'

export const useBookingStore = defineStore('booking', () => {
  const bookingsById = ref<Record<number, Booking>>({})
  const photosByBookingId = ref<Record<number, BookingPhoto[]>>({})
  const loadingBookings = ref<Set<number>>(new Set())
  const userReviews = ref<UserReview[]>([])

  const createBooking = async (payload: CreateBookingPayload) => {
    const booking = await bookingDAO.create(payload)
    bookingsById.value[booking.id] = booking
    return booking
  }

  const fetchBooking = async (id: number) => {
    if (loadingBookings.value.has(id)) return bookingsById.value[id]

    loadingBookings.value.add(id)
    try {
      const booking = await bookingDAO.getById(id)
      bookingsById.value[id] = booking
      return booking
    } finally {
      loadingBookings.value.delete(id)
    }
  }

  const fetchPhotos = async (bookingId: number) => {
    const photos = await bookingDAO.getPhotos(bookingId)
    photosByBookingId.value[bookingId] = photos
    return photos
  }

  const updateStatus = async (bookingId: number, newStatus: BookingStatus, photos?: File[]) => {
    const booking = await bookingDAO.updateStatus(bookingId, newStatus, photos)
    bookingsById.value[bookingId] = booking
    // Invalider les photos en cache (elles ont pu changer)
    delete photosByBookingId.value[bookingId]
    return booking
  }

  const submitReview = async (bookingId: number, data: { rating: number; comment: string }) => {
    await bookingDAO.addReview(bookingId, data)
    await fetchBooking(bookingId)
  }

  const fetchUserReviews = async (userId: number) => {
    userReviews.value = await bookingDAO.getUserReviews(userId)
  }

  const invalidate = (bookingId: number) => {
    delete bookingsById.value[bookingId]
    delete photosByBookingId.value[bookingId]
  }

  return {
    bookingsById,
    photosByBookingId,
    loadingBookings,
    userReviews,
    createBooking,
    fetchBooking,
    fetchPhotos,
    updateStatus,
    submitReview,
    fetchUserReviews,
    invalidate,
  }
})
