// 對應 database/schema.sql；屬性名稱用後端 API 的 camelCase

export type CarStatus = 'Available' | 'PendingPayment' | 'Reserved' | 'Sold'
export type FuelType = 'Gasoline' | 'Diesel' | 'Hybrid' | 'Electric'
export type Transmission = 'Manual' | 'Automatic'
export type PostCategory = 'Question' | 'Review' | 'Discussion' | 'Maintenance'
export type PaymentStatus = 'Pending' | 'Paid' | 'Failed' | 'Expired'

export interface Branch {
  id: number
  name: string
  address: string
  phone: string // 只存數字，顯示時用 formatPhone 加連字號
}

export interface CarImage {
  imageUrl: string
  isPrimary: boolean
}

// 前台 API 絕不回傳 CostPrice
export interface Car {
  id: number
  branchId: number
  brand: string
  model: string
  color: string
  productionYear: number
  mileage: number
  displacement: number // 電動車為 0，顯示「不適用」
  fuelType: FuelType
  transmission: Transmission
  seats: number
  sellingPrice: number
  status: CarStatus
  description: string
  images: CarImage[]
  createdAt: string
}

export interface Member {
  id: number
  email: string
  name: string
  phone: string
  identityNumberMasked: string
  address: string
  authProvider: 'Local' | 'Google'
  createdAt: string
}

export interface Favorite { carId: number; createdAt: string }
export interface Reservation { id: number; carId: number; reservationDate: string; status: 'Pending'; createdAt: string }
export interface Offer { id: number; carId: number; offerPrice: number; status: 'Pending'; createdAt: string }
export interface TradeIn {
  id: number
  brand: string
  model: string
  productionYear: number
  mileage: number
  expectedPrice: number
  status: 'Pending'
  imageUrls: string[]
  createdAt: string
}
export interface Order {
  orderNo: string
  carId: number
  depositAmount: number
  paymentStatus: PaymentStatus
  paymentMethod: string | null
  createdAt: string
  expiresAt: string
  paidAt: string | null
}

// 論壇：對應後端 Dtos/Post
export interface CommentItem {
  id: number
  parentId: number | null
  content: string
  createdAt: string
  authorId: number
  authorName: string
  replies: CommentItem[]
}
export interface PostListItem {
  id: number
  title: string
  category: PostCategory
  createdAt: string
  authorName: string
  carId: number | null
  carName: string | null
  commentCount: number
}
export interface PostDetail {
  id: number
  title: string
  content: string
  category: PostCategory
  createdAt: string
  authorId: number
  authorName: string
  carId: number | null
  carName: string | null
  comments: CommentItem[]
}

export interface PageResult<T>{
  items: T[]
  page: number
  pageSize: number
  totalCount: number
}