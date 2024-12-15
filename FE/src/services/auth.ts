// src/services/auth.ts
import axios from './axios'

export interface LoginRequest {
  username: string
  password: string
}

export interface RegisterRequest {
  username: string
  password: string
  confirmPassword: string
  email: string
  name: string
}

export const authService = {
  login: (data: LoginRequest) => 
    axios.post('/Auth/login', data),
  
  register: (data: RegisterRequest) =>
    axios.post('/Auth/register', data),
    
  verifyEmail: (token: string) =>
    axios.get(`/Auth/verify-email?token=${token}`)
}