import type { IDAO } from '@/domain/daos/IDAO'
import type { User, PublicUser } from '@/domain/entities/User'

export interface UpdateUserPayload {
  firstName?: string
  lastName?: string
  phone?: string
  street?: string
  city?: string
  postalCode?: string
  email?: string
}

export interface IUserDAO extends Pick<IDAO<User>, 'get' | 'delete'> {
  get(id: number): Promise<User>
  update(id: number, data: UpdateUserPayload): Promise<User>
  delete(id: number, password?: string): Promise<void>
  getById(id: number): Promise<PublicUser>
}
