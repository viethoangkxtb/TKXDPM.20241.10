// src/store/mediaSlice.ts
import { createSlice, createAsyncThunk } from '@reduxjs/toolkit'
import { mediaService, SearchParams } from '@/services/media'
import { Media } from '@/types/api'

interface MediaState {
  items: Media[]
  selectedItem: Media | null
  loading: boolean
  error: string | null
  pagination: {
    currentPage: number
    totalPages: number
    totalItems: number
    pageSize: number
  }
  filters: {
    searchTerm?: string
    mediaType?: string
    author?: string
    publisher?: string
  }
}

const initialState: MediaState = {
  items: [],
  selectedItem: null,
  loading: false,
  error: null,
  pagination: {
    currentPage: 1,
    totalPages: 1,
    totalItems: 0,
    pageSize: 10
  },
  filters: {}
}

export const searchMedia = createAsyncThunk(
  'media/search',
  async (params: SearchParams, { rejectWithValue }) => {
    try {
      const response = await mediaService.search(params)
      return response.data.data
    } catch (error: any) {
      return rejectWithValue(error.response?.data?.message || 'Search failed')
    }
  }
)

export const getMediaById = createAsyncThunk(
  'media/getById',
  async (id: string, { rejectWithValue }) => {
    try {
      const response = await mediaService.getById(id)
      return response.data.data
    } catch (error: any) {
      return rejectWithValue(error.response?.data?.message || 'Failed to get media')
    }
  }
)

const mediaSlice = createSlice({
  name: 'media',
  initialState,
  reducers: {
    setFilters: (state, action) => {
      state.filters = action.payload
      state.pagination.currentPage = 1 // Reset to first page when filters change
    },
    setPage: (state, action) => {
      state.pagination.currentPage = action.payload
    },
    setPageSize: (state, action) => {
      state.pagination.pageSize = action.payload
      state.pagination.currentPage = 1 // Reset to first page when page size changes
    },
    clearSelectedItem: (state) => {
      state.selectedItem = null
    }
  },
  extraReducers: (builder) => {
    builder
      // Search Media
      .addCase(searchMedia.pending, (state) => {
        state.loading = true
        state.error = null
      })
      .addCase(searchMedia.fulfilled, (state, action) => {
        state.loading = false
        state.items = action.payload!.items
        state.pagination = {
          currentPage: action.payload!.currentPage,
          totalPages: action.payload!.totalPages,
          totalItems: action.payload!.totalItems,
          pageSize: state.pagination.pageSize
        }
      })
      .addCase(searchMedia.rejected, (state, action) => {
        state.loading = false
        state.error = action.payload as string
      })
      // Get Media By Id
      .addCase(getMediaById.pending, (state) => {
        state.loading = true
        state.error = null
      })
      .addCase(getMediaById.fulfilled, (state, action) => {
        state.loading = false
        state.selectedItem = action.payload!
      })
      .addCase(getMediaById.rejected, (state, action) => {
        state.loading = false
        state.error = action.payload as string
      })
  }
})

export const { setFilters, setPage, setPageSize, clearSelectedItem } = mediaSlice.actions
export default mediaSlice.reducer