// src/services/media.ts
import axios from './axios'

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
    axios.get('/Media/search', { params }),
    
  getById: (id: string) =>
    axios.get(`/Media/${id}`)
}