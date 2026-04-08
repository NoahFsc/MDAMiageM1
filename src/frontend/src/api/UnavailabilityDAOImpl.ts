import apiClient from '@/api/axios'
import type { IUnavailabilityDAO } from '@/domain/daos/IUnavailabilityDAO'
import type {
  Unavailability,
  CreateUnavailabilityPayload,
  UpdateUnavailabilityPayload,
  AllUnavailabilitiesResponse,
} from '@/domain/entities/Unavailability'

export class UnavailabilityDAO implements IUnavailabilityDAO {
  async getAllUnavailabilities(listingId: number): Promise<AllUnavailabilitiesResponse> {
    const { data } = await apiClient.get<AllUnavailabilitiesResponse>(
      `/unavailabilities/listings/${listingId}/allUnavailabilities`,
    )
    return data
  }

  async getManualUnavailabilities(listingId: number): Promise<Unavailability[]> {
    const { data } = await apiClient.get<Unavailability[]>(
      `/unavailabilities/listings/${listingId}/manualUnavailabilities`,
    )
    return data
  }

  async create(payload: CreateUnavailabilityPayload): Promise<Unavailability> {
    const { data } = await apiClient.post<Unavailability>('/unavailabilities', payload)
    return data
  }

  async update(id: number, payload: UpdateUnavailabilityPayload): Promise<Unavailability> {
    const { data } = await apiClient.put<Unavailability>(`/unavailabilities/${id}`, payload)
    return data
  }

  async delete(id: number): Promise<void> {
    await apiClient.delete(`/unavailabilities/${id}`)
  }
}

export const unavailabilityDAO = new UnavailabilityDAO()
