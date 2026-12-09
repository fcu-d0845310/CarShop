import http from './http'
import type { PageResult, PostDetail, PostListItem, SavePostRequest } from '@/types'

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

export async function getBrands(): Promise<string[]> {
  const res = await http.get<string[]>('/posts/brands')
  return res.data
}

export async function getPost(id:number): Promise<PostDetail>{
  const res = await http.get<PostDetail>(`/posts/${id}`);
  return res.data;
}

export async function createComment(postId: number, content: string, parentId?: number): Promise<number>{
  const res = await http.post<number>(`/posts/${postId}/comments`, { content, parentId })
  return res.data
}

export async function updateComment(postId: number, commentId: number, content: string): Promise<void>{
  await http.put(`/posts/${postId}/comments/${commentId}`,{content});
}

export async function deleteComment(postId: number, commentId: number): Promise<void>{
   await http.delete(`/posts/${postId}/comments/${commentId}`);
}
// 新增文章，回傳文章 id
export async function createPost(req: SavePostRequest): Promise<number> {
  const res = await http.post<number>('/posts', req)
  return res.data
}

export async function updatePost(id: number, req: SavePostRequest): Promise<void> {
  await http.put(`/posts/${id}`, req)
}

export async function deletePost(id: number): Promise<void> {
  await http.delete(`/posts/${id}`)
}

export async function getMyPosts(page: number, pageSize = 20): Promise<PageResult<PostListItem>> {
  const res = await http.get<PageResult<PostListItem>>('/me/posts', { params: { page, pageSize } })
  return res.data
}
