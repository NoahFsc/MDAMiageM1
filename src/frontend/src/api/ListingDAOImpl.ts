import apiClient from '@/api/axios'
import type { IListingDAO, CreateListingPayload, UpdateListingPayload, ListingSearchParams, PaginatedResults } from '@/domain/daos/IListingDAO'
import type { Listing } from '@/domain/entities/Listing'

export class ListingDAO implements IListingDAO {
  async get(id: number): Promise<Listing> {
    const response = await apiClient.get<Listing>(`/listings/${id}`)
    return response.data
  }

  async getMyListings(): Promise<Listing[]> {
    const response = await apiClient.get<Listing[]>('/listings/user/me')
    return response.data
  }

  async search(params?: ListingSearchParams): Promise<PaginatedResults<Listing>> {
    const response = await apiClient.get<PaginatedResults<Listing>>('/listings/search', {
      params: {
        q: params?.q || undefined,
        categoryId: params?.categoryId || undefined,
        distance: params?.distance || undefined,
        sortBy: params?.sortBy || undefined,
        page: params?.page ?? 1,
        pageSize: params?.pageSize ?? 12,
      },
    })
    return response.data
  }

  async create(payload: CreateListingPayload): Promise<Listing> {
    const formData = new FormData()
    formData.append('Title', payload.title)
    formData.append('Details', payload.details)
    formData.append('Type', payload.type)
    // CategoryId par défaut = 1 (Outils), sera ajouté plus tard car pas prévu initialement sur le Figma
    formData.append('CategoryId', '1')

    // Ajouter les depots
    payload.depots.forEach((depot, index) => {
      formData.append(`Depots[${index}]`, depot)
    })

    // Ajouter les timeslots
    payload.timeslots.forEach((timeslot, index) => {
      formData.append(`Timeslots[${index}]`, timeslot)
    })

    if (payload.photos) {
      payload.photos.forEach((photo) => {
        formData.append('Photos', photo)
      })
    }

    const response = await apiClient.post<Listing>('/listings', formData, {
      headers: {
        'Content-Type': 'multipart/form-data',
      },
    })
    return response.data
  }

  async update(id: number, payload: UpdateListingPayload): Promise<Listing> {
    const formData = new FormData()
    
    if (payload.title !== undefined) {
      formData.append('Title', payload.title)
    }
    
    if (payload.details !== undefined) {
      formData.append('Details', payload.details)
    }

    if (payload.categoryId !== undefined) {
      formData.append('CategoryId', payload.categoryId.toString())
    }

    if (payload.depots !== undefined) {
      payload.depots.forEach((depot, index) => {
        formData.append(`Depots[${index}]`, depot)
      })
    }

    if (payload.timeslots !== undefined) {
      payload.timeslots.forEach((timeslot, index) => {
        formData.append(`Timeslots[${index}]`, timeslot)
      })
    }

    if (payload.photoIdsToDelete && payload.photoIdsToDelete.length > 0) {
      payload.photoIdsToDelete.forEach((id) => {
        formData.append('PhotoIdsToDelete', id.toString())
      })
    }

    if (payload.photos && payload.photos.length > 0) {
      payload.photos.forEach((photo) => {
        formData.append('Photos', photo)
      })
    }

    if(payload.status) {
      formData.append('Status', payload.status)
    }

    const response = await apiClient.put<Listing>(`/listings/${id}`, formData, {
      headers: {
        'Content-Type': 'multipart/form-data',
      },
    })
    return response.data
  }

  async delete(id: number): Promise<void> {
    await apiClient.delete(`/listings/${id}`)
  }

  async getByUserId(userId: number): Promise<Listing[]> {
    const { data } = await apiClient.get<Listing[]>(`/listings/user/${userId}`)
    return data
  }

}

export const listingDAO = new ListingDAO()
