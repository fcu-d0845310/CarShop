import http from './http'
import type { BranchItem, CarDetail, CarQuery, CarListItem, PageResult } from '@/types'

export async function getCars(query: CarQuery): Promise<PageResult<CarListItem>> {
  const res = await http.get<PageResult<CarListItem>>('/cars', { params: query })
  return res.data
}

export async function getCar(id: number): Promise<CarDetail> {
  const res = await http.get<CarDetail>(`/cars/${id}`)
  return res.data
}

// 上架中車輛的品牌
export async function getCarBrands(): Promise<string[]> {
  const res = await http.get<string[]>('/brands')
  return res.data
}

export async function getBranches(): Promise<BranchItem[]> {
  const res = await http.get<BranchItem[]>('/branches')
  return res.data
}
