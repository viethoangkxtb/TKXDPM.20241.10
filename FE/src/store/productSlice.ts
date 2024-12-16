// src/store/productSlice.ts
import { createSlice, createAsyncThunk } from '@reduxjs/toolkit'
import { mediaService, SearchParams } from '../services/media'

interface ProductState {
  items: any[]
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

const initialState: ProductState = {
  items: [],
  loading: false,
  error: null,
  pagination: {
    page: 1,
    pageSize: 12,
    total: 0
  },
  filters: {}
}

export const searchProducts = createAsyncThunk(
  'products/search',
  async (params: SearchParams, { rejectWithValue }) => {
    try {
      const response = await mediaService.search(params)
      return response.data
    } catch (error: any) {
      return rejectWithValue(error.response?.data?.message || 'Search failed')
    }
  }
)

export const getProductById = createAsyncThunk(
  'products/getById',
  async (id: string, { rejectWithValue }) => {
    try {
      const response = await mediaService.getById(id)
      return response.data
    } catch (error: any) {
      return rejectWithValue(error.response?.data?.message || 'Failed to get product')
    }
  }
)

const productSlice = createSlice({
  name: 'products',
  initialState,
  reducers: {
    setFilters: (state, action) => {
      state.filters = action.payload
      state.pagination.page = 1 // Reset to first page when filters change
    },
    setPage: (state, action) => {
      state.pagination.page = action.payload
    }
  },
  extraReducers: (builder) => {
    builder
      .addCase(searchProducts.pending, (state) => {
        state.loading = true
        state.error = null
      })
      .addCase(searchProducts.fulfilled, (state, action) => {
        state.loading = false
        state.items = action.payload.data?.items || []
        state.pagination.total = action.payload.data?.totalItems || 0
      })
      .addCase(searchProducts.rejected, (state, action) => {
        state.loading = false
        state.error = action.payload as string
      })
      .addCase(getProductById.pending, (state) => {
        state.loading = true
        state.error = null
      })
      .addCase(getProductById.fulfilled, (state, action) => {
        state.loading = false
        // Add or update product in items array
        const index = state.items.findIndex(item => item.id === action.payload.data?.id)
        if (index !== -1) {
          state.items[index] = action.payload
        } else {
          state.items.push(action.payload)
        }
      })
      .addCase(getProductById.rejected, (state, action) => {
        state.loading = false
        state.error = action.payload as string
      })
  }
})

export const { setFilters, setPage } = productSlice.actions
export default productSlice.reducer