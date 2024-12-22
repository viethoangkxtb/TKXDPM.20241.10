// src/types/api.ts
export interface ApiResponse<T> {
  succeeded: boolean
  message?: string
  data?: T
  errors?: string[]
}

export interface User {
  id: string
  username: string
  email: string
  name: string
  avatar: string | null
  role: string
  createdAt: string
  isLocked?: boolean
}

export interface AuthResponse {
  token: string
  user: User
}

// Base media type from API
export interface Media {
  id: string
  name: string
  author: string
  publisherName: string
  imageUrl: string
  inventoryQuantity: number
  price: number
  mediaType: 'Book' | 'CD' | 'DVD'
}

export interface CartItem {
  mediaId: string
  mediaName: string
  quantity: number
  price: number
  imageUrl?: string
}

export interface Cart {
  id: string
  items: CartItem[]
  total: number
}

export interface DeliveryInfo {
  phoneNumber: string
  username: string
  village: string  // address
  district: string
  province: string
}

export interface Order {
  id: string
  status: string
  createdAt: string
  total: number
  items: CartItem[]
}

export interface PaginatedResponse<T> {
  items: T[]
  totalItems: number
  currentPage: number
  totalPages: number
}

// Admin types
export interface DashboardStats {
  totalOrders: number
  totalRevenue: number
  totalProducts: number
  totalCustomers: number
}

export interface AdminUser extends User {
  isLocked: boolean
}

export interface AdminPaginatedUsers {
  users: AdminUser[]
  totalItems: number
  currentPage: number
  totalPages: number
}