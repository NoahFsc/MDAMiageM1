import type {
  Unavailability,
  CreateUnavailabilityPayload,
  UpdateUnavailabilityPayload,
  AllUnavailabilitiesResponse,
} from '@/domain/entities/Unavailability'

export interface IUnavailabilityDAO {
  getAllUnavailabilities(listingId: number): Promise<AllUnavailabilitiesResponse>
  getManualUnavailabilities(listingId: number): Promise<Unavailability[]>
  create(payload: CreateUnavailabilityPayload): Promise<Unavailability>
  update(id: number, payload: UpdateUnavailabilityPayload): Promise<Unavailability>
  delete(id: number): Promise<void>
}
