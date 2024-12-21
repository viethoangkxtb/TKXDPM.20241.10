// src/store/cartSlice.ts
import { createSlice, createAsyncThunk } from '@reduxjs/toolkit'
import { cartService, PlaceOrderRequest } from '@/services/cart'
import { Cart, Order } from '@/types/api'

interface CartState {
  items: Cart['items']
  total: number
  currentOrder: Order | null
  loading: boolean
  error: string | null
}

const initialState: CartState = {
  items: [],
  total: 0,
  currentOrder: null,
  loading: false,
  error: null
}

export const fetchCart = createAsyncThunk(
  'cart/fetch',
  async (_, { rejectWithValue }) => {
    try {
      const response = await cartService.getCart()
      return response.data.data
    } catch (error: any) {
      return rejectWithValue(error.response?.data?.message || 'Failed to fetch cart')
    }
  }
)

export const addToCart = createAsyncThunk(
  'cart/addItem',
  async (data: { mediaId: string; quantity: number }, { rejectWithValue }) => {
    try {
      const response = await cartService.addToCart(data)
      return response.data.data
    } catch (error: any) {
      return rejectWithValue(error.response?.data?.message || 'Failed to add item')
    }
  }
)

export const updateCartItem = createAsyncThunk(
  'cart/updateItem',
  async ({ mediaId, quantity }: { mediaId: string; quantity: number }, { rejectWithValue }) => {
    try {
      const response = await cartService.updateCartItem(mediaId, quantity)
      return response.data.data
    } catch (error: any) {
      return rejectWithValue(error.response?.data?.message || 'Failed to update item')
    }
  }
)

export const removeFromCart = createAsyncThunk(
  'cart/removeItem',
  async (mediaId: string, { rejectWithValue }) => {
    try {
      const response = await cartService.removeFromCart(mediaId)
      return response.data.data
    } catch (error: any) {
      return rejectWithValue(error.response?.data?.message || 'Failed to remove item')
    }
  }
)

export const clearCart = createAsyncThunk(
  'cart/clear',
  async (_, { rejectWithValue }) => {
    try {
      await cartService.clearCart()
      return true
    } catch (error: any) {
      return rejectWithValue(error.response?.data?.message || 'Failed to clear cart')
    }
  }
)

export const placeOrder = createAsyncThunk(
  'cart/placeOrder',
  async ({ orderData, isRushDelivery }: { orderData: PlaceOrderRequest; isRushDelivery: boolean }, { rejectWithValue }) => {
    try {
      const response = await cartService.placeOrder(orderData, isRushDelivery)
      return response.data.data
    } catch (error: any) {
      return rejectWithValue(error.response?.data?.message || 'Failed to place order')
    }
  }
)

const cartSlice = createSlice({
  name: 'cart',
  initialState,
  reducers: {
    clearOrder: (state) => {
      state.currentOrder = null
    }
  },
  extraReducers: (builder) => {
    builder
      // Fetch Cart
      .addCase(fetchCart.pending, (state) => {
        state.loading = true
        state.error = null
      })
      .addCase(fetchCart.fulfilled, (state, action) => {
        if (action.payload) {
          state.loading = false
          state.items = action.payload.items
          state.total = action.payload.total
        }
      })
      .addCase(fetchCart.rejected, (state, action) => {
        state.loading = false
        state.error = action.payload as string
      })
      // Add to Cart
      .addCase(addToCart.pending, (state) => {
        state.loading = true
        state.error = null
      })
      .addCase(addToCart.fulfilled, (state, action) => {
        if (action.payload) {
          state.loading = false
          state.items = action.payload.items
          state.total = action.payload.total
        }
      })
      .addCase(addToCart.rejected, (state, action) => {
        state.loading = false
        state.error = action.payload as string
      })
      // Update Cart Item
      .addCase(updateCartItem.pending, (state) => {
        state.loading = true
        state.error = null
      })
      .addCase(updateCartItem.fulfilled, (state, action) => {
        if (action.payload) {
          state.loading = false
          state.items = action.payload.items
          state.total = action.payload.total
        }
      })
      .addCase(updateCartItem.rejected, (state, action) => {
        state.loading = false
        state.error = action.payload as string
      })
      // Remove from Cart
      .addCase(removeFromCart.pending, (state) => {
        state.loading = true
        state.error = null
      })
      .addCase(removeFromCart.fulfilled, (state, action) => {
        if (action.payload) {
          state.loading = false
          state.items = action.payload.items
          state.total = action.payload.total
        }
      })
      .addCase(removeFromCart.rejected, (state, action) => {
        state.loading = false
        state.error = action.payload as string
      })
      // Clear Cart
      .addCase(clearCart.pending, (state) => {
        state.loading = true
        state.error = null
      })
      .addCase(clearCart.fulfilled, (state) => {
        state.loading = false
        state.items = []
        state.total = 0
      })
      .addCase(clearCart.rejected, (state, action) => {
        state.loading = false
        state.error = action.payload as string
      })
      // Place Order
      .addCase(placeOrder.pending, (state) => {
        state.loading = true
        state.error = null
      })
      .addCase(placeOrder.fulfilled, (state, action) => {
        state.loading = false
        if (action.payload) {
          state.currentOrder = action.payload
          // Clear cart after successful order
          state.items = []
          state.total = 0
        }
      })
      .addCase(placeOrder.rejected, (state, action) => {
        state.loading = false
        state.error = action.payload as string
      })
  }
})

export const { clearOrder } = cartSlice.actions
export default cartSlice.reducer