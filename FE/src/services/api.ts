// src/services/api.ts
import axios from 'axios'

const api = axios.create({
  baseURL: 'https://aims.maiminhhoang.id.vn/api/v1',
  // baseURL: 'https://localhost:55555/api/v1',
  headers: {
    'Content-Type': 'application/json'
  }
})

// Add token or sessionId to requests
api.interceptors.request.use(
  (config) => {
    const token = localStorage.getItem('token')
    const sessionId = localStorage.getItem('sessionId')

    // Nếu có token thì dùng token, không thì dùng sessionId
    if (token) {
      config.headers.Authorization = `Bearer ${token}`
    } else if (sessionId) {
      config.headers['X-Session-Id'] = sessionId
    }

    return config
  },
  (error) => {
    return Promise.reject(error)
  }
)

// Handle response errors
api.interceptors.response.use(
  response => response,
  error => {
    if (error.response?.status === 401 && localStorage.getItem('token')) {
      localStorage.removeItem('token')
      window.location.href = '/login'
    }
    return Promise.reject(error)
  }
)

export default api