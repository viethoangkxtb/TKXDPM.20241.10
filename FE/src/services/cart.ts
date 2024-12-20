// src/services/cart.ts
import api from './api'
import { ApiResponse, Cart, Order } from '@/types/api'

export interface AddToCartRequest {
  mediaId: string
  quantity: number
}

export interface PlaceOrderRequest {
  deliveryInfo: {
    village: string  
    district: string
    province: string
    phoneNumber: string
    username: string
    note?: string
    paymentMethod: string
  }
  items: Array<{
    mediaId: string
    quantity: number
  }>
}
// Add new interfaces
export interface ValidationErrors {
  PhoneNumber?: string[]
  Username?: string[]
  Village?: string[]
  Province?: string[]
  District?: string[]
}

export interface ShippingFeeResponse {
  shippingFee: number
  totalWeight: number
  canRushShip: boolean
  subTotal: number
  total: number
}

export interface ShippingFeeRequest {
  village: string
  province: string
  district: string
  name: string
  phoneNumber: string
  isRushShipping: boolean
  items: Array<{
    mediaId: string
    quantity: number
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

  // Update with new endpoints
  placeOrder: (data: PlaceOrderRequest, isRushDelivery: boolean) =>
    api.post<ApiResponse<Order>>(
      isRushDelivery ? '/PlaceOrder/rush' : '/PlaceOrder/standard',
      data
    ),

  calculateShippingFee: (data: ShippingFeeRequest) => 
    api.post<ApiResponse<ShippingFeeResponse>>('/PlaceOrder/calculate-shipping', data),
}

export default cartService