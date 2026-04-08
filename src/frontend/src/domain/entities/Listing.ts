import type { Category } from "./Category"

export interface ListingPhoto {
  id: number
  url: string
  index: number
}

export interface ListingOwner {
  id: number
  username: string
  firstName: string
  lastName: string
  avatarPhotoUrl?: string
  longitude?: number
  latitude?: number
  averageRating?: number
}

export type ListingStatus = 'ACTIVE' | 'PENDING'
export type ListingType = 'CLASSIC' | 'SEARCH'

export type DepotType = 'HOME' | 'PUBLIC_PLACE' | 'DEPOT'
export type TimeslotType = 'MORNING' | 'AFTERNOON' | 'EVENING' | 'WEEKEND'

export interface Listing {
  id: number
  title: string
  details: string
  owner: ListingOwner
  category: Category
  createdAt: string
  status: ListingStatus
  type: ListingType
  photos: ListingPhoto[]
  depots: DepotType[]
  timeslots: TimeslotType[]
  distanceKm?: number
}
