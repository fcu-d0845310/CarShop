import http from './http'
import type { FavoriteItem, OfferItem, ReservationItem, TradeInItem } from '@/types'

// 收藏
export async function getFavorites(): Promise<FavoriteItem[]> {
  const res = await http.get<FavoriteItem[]>('/me/favorites')
  return res.data
}
export async function addFavorite(carId: number): Promise<void> {
  await http.put(`/me/favorites/${carId}`)
}
export async function removeFavorite(carId: number): Promise<void> {
  await http.delete(`/me/favorites/${carId}`)
}

// 預約賞車；reservationDate 為 ISO 字串（含時區）
export async function createReservation(carId: number, reservationDate: string): Promise<number> {
  const res = await http.post<number>('/reservations', { carId, reservationDate })
  return res.data
}
export async function getMyReservations(): Promise<ReservationItem[]> {
  const res = await http.get<ReservationItem[]>('/me/reservations')
  return res.data
}

// 議價
export async function createOffer(carId: number, offerPrice: number): Promise<number> {
  const res = await http.post<number>('/offers', { carId, offerPrice })
  return res.data
}
export async function getMyOffers(): Promise<OfferItem[]> {
  const res = await http.get<OfferItem[]>('/me/offers')
  return res.data
}

// 賣車申請：multipart/form-data，文字欄位與圖片一起送出
export async function createTradeIn(form: FormData): Promise<number> {
  const res = await http.post<number>('/trade-ins', form)
  return res.data
}
export async function getMyTradeIns(): Promise<TradeInItem[]> {
  const res = await http.get<TradeInItem[]>('/me/trade-ins')
  return res.data
}
