export interface Unavailability {
  id: number
  listingId: number
  startDate: string
  endDate: string
}

export interface CreateUnavailabilityPayload {
  listingId: number
  startDate: string
  endDate: string
}

export interface UpdateUnavailabilityPayload {
  startDate: string
  endDate: string
}

export interface AllUnavailabilitiesResponse {
  listingId: number
  startDate: string
  endDate: string
  unavailableDates: string[]
}
