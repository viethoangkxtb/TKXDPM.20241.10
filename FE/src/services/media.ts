// src/services/media.ts
import api from './api'
import { ApiResponse, Media, PaginatedResponse } from '@/types/api'

export interface SearchParams {
  mediaType?: string
  page?: number
  pageSize?: number
  searchTerm?: string
  author?: string
  publisher?: string
  sortBy?: string
  categoryId?: string  // Thêm categoryId vào interface
}

export const mediaService = {
  search: (params: SearchParams) =>
    api.get<ApiResponse<PaginatedResponse<Media>>>('/media/search', { params }),

  getById: (id: string) =>
    api.get<ApiResponse<Media>>(`/media/${id}`)
}