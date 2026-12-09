import type { CarBrief, CarDetail } from '@/types'

// 車輛沒有圖片時顯示的灰色底圖
export const NO_IMAGE =
  'data:image/svg+xml;utf8,' +
  encodeURIComponent('<svg xmlns="http://www.w3.org/2000/svg" viewBox="0 0 16 10"><rect width="16" height="10" fill="#e5e7eb"/></svg>')

export const imageOrDefault = (url: string | null | undefined) => url || NO_IMAGE

export const carName = (car: { brand: string; model: string }) => `${car.brand} ${car.model}`

// 車輛詳情轉成摘要（主圖在 images 第一張）
export function briefOfDetail(car: CarDetail): CarBrief {
  return {
    id: car.id,
    brand: car.brand,
    model: car.model,
    productionYear: car.productionYear,
    sellingPrice: car.sellingPrice,
    branchName: car.branchName,
    primaryImageUrl: car.images[0]?.url ?? null,
  }
}

// 列表、收藏、預約、議價的資料轉成摘要；車輛 id 欄位名稱不同（id 或 carId）
export function briefOf(item: { brand: string; model: string; productionYear: number; branchName: string; primaryImageUrl: string | null; sellingPrice?: number }, id: number): CarBrief {
  return {
    id,
    brand: item.brand,
    model: item.model,
    productionYear: item.productionYear,
    sellingPrice: item.sellingPrice,
    branchName: item.branchName,
    primaryImageUrl: item.primaryImageUrl,
  }
}

