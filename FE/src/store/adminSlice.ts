import { createSlice, createAsyncThunk } from '@reduxjs/toolkit'
import { adminService, DashboardStats } from '@/services/admin'
import { User } from '@/types/api'

interface AdminState {
  dashboardStats: DashboardStats | null
  users: User[]
  selectedUser: User | null
  loading: boolean
  error: string | null
  pagination: {
    currentPage: number
    totalPages: number
    totalItems: number
    pageSize: number
  }
}

const initialState: AdminState = {
  dashboardStats: null,
  users: [],
  selectedUser: null,
  loading: false,
  error: null,
  pagination: {
    currentPage: 1,
    totalPages: 1,
    totalItems: 0,
    pageSize: 10
  }
}

export const fetchDashboardStats = createAsyncThunk(
  'admin/fetchDashboardStats',
  async (_, { rejectWithValue }) => {
    try {
      const response = await adminService.getDashboard()
      return response.data.data || null
    } catch (error: any) {
      return rejectWithValue(error.response?.data?.message || 'Failed to fetch dashboard stats')
    }
  }
)

export const fetchUsers = createAsyncThunk(
  'admin/fetchUsers',
  async ({ page, pageSize }: { page: number; pageSize: number }, { rejectWithValue }) => {
    try {
      const response = await adminService.getUsers(page, pageSize)
      return response.data.data || []
    } catch (error: any) {
      return rejectWithValue(error.response?.data?.message || 'Failed to fetch users')
    }
  }
)

export const toggleUserLock = createAsyncThunk(
  'admin/toggleUserLock',
  async ({ userId, isLocked }: { userId: string; isLocked: boolean }, { rejectWithValue }) => {
    try {
      if (isLocked) {
        await adminService.unlockUser(userId)
      } else {
        await adminService.lockUser(userId)
      }
      return { userId, isLocked: !isLocked }
    } catch (error: any) {
      return rejectWithValue(error.response?.data?.message || 'Failed to toggle user lock')
    }
  }
)

const adminSlice = createSlice({
  name: 'admin',
  initialState,
  reducers: {},
  extraReducers: (builder) => {
    builder
      // Dashboard Stats
      .addCase(fetchDashboardStats.pending, (state) => {
        state.loading = true
        state.error = null
      })
      .addCase(fetchDashboardStats.fulfilled, (state, action) => {
        state.loading = false
        state.dashboardStats = action.payload
      })
      .addCase(fetchDashboardStats.rejected, (state, action) => {
        state.loading = false
        state.error = action.payload as string
      })
      // Users
      .addCase(fetchUsers.pending, (state) => {
        state.loading = true
        state.error = null
      })
      .addCase(fetchUsers.fulfilled, (state, action) => {
        state.loading = false
        if (action.payload) {
          state.users = action.payload
          state.pagination = {
            ...state.pagination,
            totalItems: action.payload.length
          }
        }
      })
      .addCase(fetchUsers.rejected, (state, action) => {
        state.loading = false
        state.error = action.payload as string
      })
      // Toggle User Lock
      .addCase(toggleUserLock.fulfilled, (state, action) => {
        if (action.payload) {
          const userIndex = state.users.findIndex(user => user.id === action.payload?.userId)
          if (userIndex !== -1) {
            state.users[userIndex] = {
              ...state.users[userIndex],
              isLocked: action.payload.isLocked
            }
          }
        }
      })
  }
})

export default adminSlice.reducer