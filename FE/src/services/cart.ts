// src/services/cart.ts
import axios from './axios'

export interface CartItem {
  mediaId: string
  quantity: number
}

export interface CreateOrderRequest {
  deliveryInfo: Record<string, string>
  selectedMediaIds: string[]
}

export const cartService = {
  getCart: () => 
    axios.get('/Cart'),
    
  clearCart: () =>
    axios.delete('/Cart'),
    
  addToCart: (data: CartItem) =>
    axios.post('/Cart/items', data),
    
  updateCartItem: (mediaId: string, quantity: number) =>
    axios.put(`/Cart/items/${mediaId}`, { quantity }),
    
  removeFromCart: (mediaId: string) =>
    axios.delete(`/Cart/items/${mediaId}`),
    
  createOrder: (data: CreateOrderRequest) =>
    axios.post('/Cart/create-order', data)
}