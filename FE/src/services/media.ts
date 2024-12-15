// src/services/media.ts
import api from './api'
import { ApiResponse, Media, PaginatedResponse } from '@/types/api'

export interface SearchParams {
  searchTerm?: string
  mediaType?: string
  author?: string
  publisher?: string
  page?: number
  pageSize?: number
}

export const mediaService = {
  search: (params: SearchParams) =>
    api.get<ApiResponse<PaginatedResponse<Media>>>('/media/search', { params }),

  getById: (id: string) =>
    api.get<ApiResponse<Media>>(`/media/${id}`)
}