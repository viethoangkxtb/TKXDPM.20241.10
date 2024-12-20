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
  shippingFee: number
  totalWeight: number
  canRushShip: boolean
  subTotal: number
  total: number
}
// Thêm interface cho request
export // Interface cho request (đã được sử dụng)
interface ShippingCalculationRequest {
  Name: string
  PhoneNumber: string
  Village: string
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

  // src/services/cart.ts
// Trong cartService:
calculateShippingFee: (data: {
  Name: string
  PhoneNumber: string
  Village: string
  province: string
  district: string
  isRushShipping: boolean
  items: Array<{
    mediaId: string
    quantity: number
  }>
}) => api.post<ApiResponse<ShippingFeeResponse>>('/PlaceOrder/calculate-shipping', data),
}

export default cartService