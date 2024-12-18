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
    avatar: string
    role: string
  }
  
  export interface AuthResponse {
    token: string
    user: User
  }
  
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
  
  export interface Order {
    id: string
    status: string
    createdAt: string
    total: number
    items: CartItem[]
  }
  
  export interface DeliveryInfo {
    phoneNumber: string
    username: string
    village: string
    district: string
    province: string
  }
  
  export interface PaginatedResponse<T> {
    items: T[]
    totalItems: number
    currentPage: number
    totalPages: number
  }
  