// src/types/index.ts
export interface Product {
    id: string
    title: string
    author: string
    price: number
    originalPrice: number
    imageUrl?: string
    publisher: string
    description?: string
    discount?: number
  }
  
  export interface CartItem {
    productId: string
    quantity: number
    product: Product
  }
  
  export interface CartState {
    items: CartItem[]
    total: number
  }
  
  export interface ProductState {
    items: Product[]
    loading: boolean
    error: string | null
    pagination: {
      page: number
      pageSize: number
      total: number
    }
    filters: {
      searchTerm?: string
      mediaType?: string
      author?: string
      publisher?: string
    }
  }
  
  export interface AuthState {
    user: any | null
    token: string | null
    loading: boolean
    error: string | null
  }
  
  export interface RootState {
    cart: CartState
    products: ProductState
    auth: AuthState
  }