import apiClient from '@/api/axios'
import type { IUserDAO, UpdateUserPayload } from '@/domain/daos/IUserDAO'
import type { User, PublicUser } from '@/domain/entities/User'

export class UserDAO implements IUserDAO {
  async get(_id: number): Promise<User> {
    const response = await apiClient.get<User>('/users/me')
    return response.data
  }

  async update(_id: number, data: UpdateUserPayload): Promise<User> {
    const response = await apiClient.put<User>('/users/me', data)
    return response.data
  }

  async delete(_id: number, password?: string): Promise<void> {
    await apiClient.delete('/users/me', { data: { password } })
  }

  async getById(id: number): Promise<PublicUser> {
    const response = await apiClient.get<PublicUser>(`/users/${id}`)
    return response.data
  }
}

export const userDAO = new UserDAO()
