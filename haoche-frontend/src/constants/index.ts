// 與後端 Data/Constants、database CHECK 約束一致
import type { CarStatus, FuelType, PaymentStatus, PostCategory, Transmission } from '@/types'

export const FUEL_LABEL: Record<FuelType, string> = { Gasoline: '汽油', Diesel: '柴油', Hybrid: '油電', Electric: '電動' }
export const TRANSMISSION_LABEL: Record<Transmission, string> = { Manual: '手排', Automatic: '自排' }
export const CATEGORY_LABEL: Record<PostCategory, string> = { Question: '詢問', Review: '心得', Discussion: '討論', Maintenance: '保養' }
export const CATEGORY_ICON: Record<PostCategory, string> = { Question: 'CircleHelp', Review: 'NotebookPen', Discussion: 'MessagesSquare', Maintenance: 'Wrench' }

export const CAR_STATUS: Record<CarStatus, { label: string; cls: string; dot: string }> = {
  Available: { label: '上架中', cls: 'bg-emerald-50 text-emerald-700 border-emerald-100', dot: 'bg-emerald-400' },
  PendingPayment: { label: '付款中', cls: 'bg-amber-50 text-amber-700 border-amber-100', dot: 'bg-amber-400' },
  Reserved: { label: '已保留', cls: 'bg-sky-50 text-sky-700 border-sky-100', dot: 'bg-sky-400' },
  Sold: { label: '已售出', cls: 'bg-gray-100 text-gray-500 border-gray-200', dot: 'bg-gray-400' },
}

export const PAYMENT_STATUS: Record<PaymentStatus, { label: string; cls: string }> = {
  Pending: { label: '待付款', cls: 'bg-amber-50 text-amber-700 border-amber-100' },
  Paid: { label: '已付款', cls: 'bg-emerald-50 text-emerald-700 border-emerald-100' },
  Failed: { label: '付款失敗', cls: 'bg-red-50 text-red-700 border-red-100' },
  Expired: { label: '已逾期', cls: 'bg-gray-100 text-gray-500 border-gray-200' },
}

export const DEPOSIT_RATE = 0.05 // 實際比例由後端設定檔決定，金額一律由後端計算
export const COMMENT_MAX_LENGTH = 1000
export const TITLE_MAX_LENGTH = 50
export const CONTENT_MAX_LENGTH = 20000

// 價格區間（單位：萬元），空字串代表不限
export const PRICE_PRESETS = [
  { key: 'under50', label: '50 萬以下', min: '', max: '50' },
  { key: '50to100', label: '50–100 萬', min: '50', max: '100' },
  { key: '100to150', label: '100–150 萬', min: '100', max: '150' },
  { key: 'over150', label: '150 萬以上', min: '150', max: '' },
]
// key 與後端 CarQuery.Sort 允許的值一致
export const CAR_SORTS = [
  { key: 'newest', label: '最新上架' },
  { key: 'price_asc', label: '價格：低到高' },
  { key: 'price_desc', label: '價格：高到低' },
  { key: 'year_desc', label: '年份：新到舊' },
  { key: 'mileage_asc', label: '里程：少到多' },
]
export const SEAT_OPTIONS = ['2', '4', '5', '7']
