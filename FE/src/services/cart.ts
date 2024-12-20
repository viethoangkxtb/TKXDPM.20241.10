// src/services/cart.ts
import api from './api'
import { ApiResponse, Cart, Order, DeliveryInfo } from '@/types/api'

export interface AddToCartRequest {
  mediaId: string
  quantity: number
}

export interface CreateOrderRequest {
  deliveryInfo: DeliveryInfo
  selectedMediaIds: string[]
}

// Add new interfaces
export interface ValidationErrors {
  phoneNumber?: string[]
  fullName?: string[]
  address?: string[]
  district?: string[]
  city?: string[]
}

export interface ShippingFeeResponse {
  success: boolean
  data?: {
    shippingFee: number
  }
  errors?: ValidationErrors
  message?: string
}
// Thêm interface cho request
export interface ShippingCalculationRequest {
  province: string
  district: string 
  isRushShipping: boolean
  items: Array<{
    mediaId: string
    quantity: number
  }>
}

// Interface cho error response
export interface ValidationErrors {
  Name?: string[]
  Village?: string[]
  PhoneNumber?: string[]
  Items?: Array<{
    Quantity?: string[]
  }>
}
export const cartService = {
  getCart: () => 
    api.get<ApiResponse<Cart>>('/cart'),

  addToCart: (data: AddToCartRequest) =>
    api.post<ApiResponse<Cart>>('/cart/items', data),

  updateCartItem: (mediaId: string, quantity: number) => 
    api.put<ApiResponse<Cart>>(`/cart/items/${mediaId}`, { quantity }),

  removeFromCart: (mediaId: string) =>
    api.delete<ApiResponse<Cart>>(`/cart/items/${mediaId}`),

  clearCart: () =>
    api.delete<ApiResponse<void>>('/cart'),

  createOrder: (data: CreateOrderRequest) =>
    api.post<ApiResponse<Order>>('/cart/create-order', data),

  // Add new method for shipping fee calculation
  // src/services/cart.ts
calculateShippingFee: (data: ShippingCalculationRequest) => 
  api.post<ApiResponse<number>>('/PlaceOrder/calculate-shipping', data),
}

export default cartService