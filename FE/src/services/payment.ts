// src/services/payment.ts
import api from './api'
import { ApiResponse } from '@/types/api'
import { Order } from '@/types/api'
export const paymentService = {
  createPaymentUrl: (orderId: string, gateway?: string) =>
    api.post<ApiResponse<string>>(`/payment/create-payment-url?gateway=${gateway??'momo'}`, { orderId }),

  handleCallback: (callbackData: Record<string, string>) =>
    api.get<ApiResponse<void>>('/payment/callback', { params: callbackData }),
  getOrders: () =>
    api.get<ApiResponse<Order[]>>('/payment/orders'),
  cancelOrder: (orderId: string) =>
    api.get<ApiResponse<void>>(`/placeOrder/cancel?orderId=${orderId}`)
}