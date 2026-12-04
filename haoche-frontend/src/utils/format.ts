import type { Car } from '@/types'
import { DEPOSIT_RATE } from '@/constants'

// 後端回傳 UTC（ISO 8601），一律以台灣時間顯示
const tz = 'Asia/Taipei'
const dateTimeFmt = new Intl.DateTimeFormat('zh-TW', { timeZone: tz, year: 'numeric', month: '2-digit', day: '2-digit', hour: '2-digit', minute: '2-digit', hour12: false })
const dateFmt = new Intl.DateTimeFormat('zh-TW', { timeZone: tz, year: 'numeric', month: '2-digit', day: '2-digit' })

export const formatDateTime = (iso: string | null) => (iso ? dateTimeFmt.format(new Date(iso)) : '—')
export const formatDate = (iso: string | null) => (iso ? dateFmt.format(new Date(iso)) : '—')

export function formatRelative(iso: string, now = new Date()) {
  const m = Math.floor((now.getTime() - new Date(iso).getTime()) / 60000)
  if (m < 1) return '剛剛'
  if (m < 60) return `${m} 分鐘前`
  if (m < 60 * 24) return `${Math.floor(m / 60)} 小時前`
  if (m < 60 * 48) return '昨天'
  return formatDate(iso)
}

export const formatPrice = (n: number) => 'NT$ ' + n.toLocaleString('zh-TW')
export const formatPriceWan = (n: number) => (n / 10000).toFixed(1).replace(/\.0$/, '') + ' 萬'
export const formatMileageWan = (km: number) => (km / 10000).toFixed(1).replace(/\.0$/, '') + ' 萬公里'
export const formatDisplacement = (cc: number) => (cc === 0 ? '不適用' : `${cc.toLocaleString('zh-TW')} cc`)

// 手機 0912345678 → 0912-345-678；市話 0227971688 → 02-2797-1688；075563660 → 07-556-3660
export function formatPhone(d: string) {
  if (/^09\d{8}$/.test(d)) return `${d.slice(0, 4)}-${d.slice(4, 7)}-${d.slice(7)}`
  if (d.length === 10) return `${d.slice(0, 2)}-${d.slice(2, 6)}-${d.slice(6)}`
  if (d.length === 9) return `${d.slice(0, 2)}-${d.slice(2, 5)}-${d.slice(5)}`
  return d
}

export const carTitle = (car: Car) => `${car.brand} ${car.model}`
export const primaryImage = (car: Car) => (car.images.find((i) => i.isPrimary) ?? car.images[0]).imageUrl
export const depositOf = (car: Car) => Math.round(car.sellingPrice * DEPOSIT_RATE) // 只供顯示，實際由後端計算
export const carNo = (id: number) => `#${String(id).padStart(4, '0')}`
