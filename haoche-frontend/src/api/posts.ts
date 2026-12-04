import http from './http'
import type { PageResult, PostListItem } from '@/types'

export interface PostQuery {
  keyword?: string
  category?: string
  brand?: string
  carId?: number
  sort?: string
  page?: number
  pageSize?: number
}

export async function getPosts(query: PostQuery): Promise<PageResult<PostListItem>> {
  const res = await http.get<PageResult<PostListItem>>('/posts', { params: query })
  return res.data
}