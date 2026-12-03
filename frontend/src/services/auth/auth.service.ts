import { apiClient } from '@/services/apiClient'
import type { LoginRequest, LoginResponse, RegisterRequest } from '@/types/auth'
import { saveSession } from './session'

export const authService = {
  async register(request: RegisterRequest) {
    const response = await apiClient.post<LoginResponse>(
      '/api/v1/auth/register',
      request,
      { skipAuth: true },
    )
    return saveSession(response)
  },

  async login(request: LoginRequest) {
    const response = await apiClient.post<LoginResponse>(
      '/api/v1/auth/login',
      request,
      { skipAuth: true },
    )
    return saveSession(response)
  },
}
