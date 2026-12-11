// 暫時的假資料：訂單（後端里程碑 3 綠界尚未完成）。完成 GET /api/me/orders 後刪除這個資料夾
import type { CarBrief, Order } from '@/types'

// 訂單用到的車輛摘要（對應 database/data.sql，圖片用種子資料）
const briefs: Record<number, CarBrief> = {
  8: { id: 8, brand: 'Lexus', model: 'ES 300h', productionYear: 2020, sellingPrice: 1450000, branchName: '台中西屯店', primaryImageUrl: '/images/seed/car-8-1.png' },
  12: { id: 12, brand: 'Ford', model: 'Focus 1.5 EcoBoost', productionYear: 2016, sellingPrice: 328000, branchName: '台中西屯店', primaryImageUrl: '/images/seed/car-12-1.png' },
  14: { id: 14, brand: 'Hyundai', model: 'IONIQ 5', productionYear: 2023, sellingPrice: 1350000, branchName: '台中西屯店', primaryImageUrl: '/images/seed/car-14-1.png' },
}
export const briefById = (id: number): CarBrief => briefs[id]

export const orders: Order[] = [
  { orderNo: 'HC2026112800012', carId: 14, depositAmount: 67500, paymentStatus: 'Pending', paymentMethod: null, createdAt: '2026-11-28T02:00:00Z', expiresAt: '2026-11-28T02:15:00Z', paidAt: null },
  { orderNo: 'HC2026111500007', carId: 8, depositAmount: 72500, paymentStatus: 'Paid', paymentMethod: '信用卡', createdAt: '2026-11-15T07:10:00Z', expiresAt: '2026-11-15T07:25:00Z', paidAt: '2026-11-15T07:16:00Z' },
  { orderNo: 'HC2026110300003', carId: 12, depositAmount: 16400, paymentStatus: 'Expired', paymentMethod: null, createdAt: '2026-11-03T03:02:00Z', expiresAt: '2026-11-03T03:17:00Z', paidAt: null },
]
