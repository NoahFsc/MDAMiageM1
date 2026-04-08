export interface LoginPayload {
  email: string
  password: string
}

export interface RegisterPayload {
  username: string
  email: string
  password: string
  firstName: string
  lastName: string
  phone?: string
  street?: string
  city?: string
  postalCode?: string
}

export interface AuthResponse {
  token: string
  expiration: string
}

export interface UpdatePasswordPayload {
  email: string
  token: string
  newPassword: string
  confirmPassword: string
}

export interface ForgotPasswordPayload {
  email: string
}

export interface IAuthDAO {
  login(payload: LoginPayload): Promise<AuthResponse>
  register(payload: RegisterPayload): Promise<{ id: number; username: string; email: string }>
  forgotPassword(payload: ForgotPasswordPayload): Promise<void>
  resetPassword(payload: UpdatePasswordPayload): Promise<void>
}
