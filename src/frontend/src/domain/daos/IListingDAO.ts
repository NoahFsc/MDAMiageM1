import type { IDAO } from '@/domain/daos/IDAO'
import type { Listing, ListingType, DepotType, TimeslotType } from '@/domain/entities/Listing'
import type { ListingStatus } from '@/domain/entities/Listing'

export interface CreateListingPayload {
  title: string
  details: string
  type: ListingType
  photos?: File[]
  depots: DepotType[]
  timeslots: TimeslotType[]
}

export interface UpdateListingPayload {
  title?: string
  details?: string
  categoryId?: number
  photos?: File[]
  photoIdsToDelete?: number[]
  depots?: DepotType[]
  timeslots?: TimeslotType[]
  status?: ListingStatus
}

export interface ListingSearchParams {
  q?: string
  categoryId?: number
  distance?: number
  sortBy?: string
  page?: number
  pageSize?: number
}

export interface PaginatedResults<T> {
  items: T[]
  totalCount: number
  page: number
  pageSize: number
  totalPages: number
}

export interface IListingDAO extends Pick<IDAO<Listing>, 'get' | 'delete'> {
  getMyListings(): Promise<Listing[]>
  search(params?: ListingSearchParams): Promise<PaginatedResults<Listing>>
  create(payload: CreateListingPayload): Promise<Listing>
  update(id: number, payload: UpdateListingPayload): Promise<Listing>
}
