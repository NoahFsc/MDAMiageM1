import apiClient from '@/api/axios'
import type { IAuthDAO, LoginPayload, RegisterPayload, AuthResponse, UpdatePasswordPayload, ForgotPasswordPayload } from '@/domain/daos/IAuthDAO'

export class AuthDAO implements IAuthDAO {
  async login(payload: LoginPayload): Promise<AuthResponse> {
    const response = await apiClient.post<AuthResponse>('/auth/login', payload)
    return response.data
  }

  async register(
    payload: RegisterPayload,
  ): Promise<{ id: number; username: string; email: string }> {
    const response = await apiClient.post<{ id: number; username: string; email: string }>(
      '/auth/register',
      payload,
    )
    return response.data
  }

  async forgotPassword(payload: ForgotPasswordPayload): Promise<void> {
    await apiClient.post('/auth/forgot-password', payload)
  }

  async resetPassword(payload: UpdatePasswordPayload): Promise<void> {
    await apiClient.put('/auth/update-password', payload)
  }
}

export const authDAO = new AuthDAO()
