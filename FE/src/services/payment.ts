// src/services/payment.ts
import axios from './axios'

export const paymentService = {
  createPaymentUrl: (orderId: string) =>
    axios.post('/Payment/create-payment-url', { orderId }),
    
  handleCallback: (callbackData: Record<string, string>) =>
    axios.get('/Payment/callback', { params: callbackData })
}