// src/services/auth.ts
import api from './api'
import { ApiResponse, AuthResponse } from '@/types/api'

export interface LoginRequest {
  username: string
  password: string
}

export interface RegisterRequest extends LoginRequest {
  confirmPassword: string
  email: string
  name: string
}

export const authService = {
  login: (data: LoginRequest) => 
    api.post<ApiResponse<AuthResponse>>('/auth/login', data),
  
  register: (data: RegisterRequest) =>
    api.post<ApiResponse<AuthResponse>>('/auth/register', data, {
      headers: {
        'Content-Type': 'application/json'
      }
    }),
    
  verifyEmail: (token: string) =>
    api.get<ApiResponse<void>>(`/auth/verify-email?token=${token}`)
}