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
    api.post<ApiResponse<Order>>('/cart/create-order', data)
}