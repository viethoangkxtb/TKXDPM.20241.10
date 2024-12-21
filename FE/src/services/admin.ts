import api from './api'
import { ApiResponse, User } from '@/types/api'

export interface DashboardStats {
  totalOrders: number
  totalRevenue: number
  totalProducts: number
  totalCustomers: number
}

export interface GetUsersResponse {
  users: User[]
  totalItems: number
  currentPage: number
  totalPages: number
}

export const adminService = {
  getDashboard: () =>
    api.get<ApiResponse<DashboardStats>>('/admin/dashboard'),

  getUsers: (page = 1, pageSize = 10) =>
    api.get<ApiResponse<User[]>>('/admin/users', {
      params: { page, pageSize }
    }),

  getUserById: (id: string) =>
    api.get<ApiResponse<User>>(`/admin/users/${id}`),

  lockUser: (id: string) =>
    api.post<ApiResponse<void>>(`/admin/users/${id}/lock`),

  unlockUser: (id: string) =>
    api.post<ApiResponse<void>>(`/admin/users/${id}/unlock`)
}