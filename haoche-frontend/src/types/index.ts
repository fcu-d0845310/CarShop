// 對應 database/schema.sql；屬性名稱用後端 API 的 camelCase

export type CarStatus = 'Available' | 'PendingPayment' | 'Reserved' | 'Sold'
export type FuelType = 'Gasoline' | 'Diesel' | 'Hybrid' | 'Electric'
export type Transmission = 'Manual' | 'Automatic'
export type PostCategory = 'Question' | 'Review' | 'Discussion' | 'Maintenance'
export type PaymentStatus = 'Pending' | 'Paid' | 'Failed' | 'Expired'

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

export interface LoginRequest{
  email:string
  password:string
}

export interface RegisterRequest{
  email:string
  password:string
  name:string
  phone:string
  identityNumber:string
  address:string
  agreePrivacy:boolean
}

export interface GoogleCallbackRequest{
  code:string
  state:string
}

// 對應後端 CompleteProfileRequest
export interface CompleteProfileRequest{
  name:string
  phone:string
  identityNumber:string
  address:string
  agreePrivacy:boolean
}

export interface TokenResult{
  accessToken:string
  // json裡日期是字串
  expiresAt:string
}

export interface MeProfile{
  id:number
  email:string
  name:string
  phone:string | null
  address:string | null
  identityNumber:string | null
  authProvider:string
  isProfileCompleted:boolean
}

// ---- 車輛：對應後端 Dtos/Car ----
export interface CarListItem {
  id: number
  brand: string
  model: string
  productionYear: number
  mileage: number
  sellingPrice: number
  fuelType: FuelType
  transmission: Transmission
  seats: number
  branchName: string
  primaryImageUrl: string | null
}
export interface CarImageItem {
  url: string
  isPrimary: boolean
}
export interface CarDetail {
  id: number
  brand: string
  model: string
  color: string
  productionYear: number
  mileage: number
  displacement: number
  fuelType: FuelType
  transmission: Transmission
  seats: number
  sellingPrice: number
  status: CarStatus
  description: string
  branchName: string
  branchAddress: string
  branchPhone: string
  images: CarImageItem[]
}
export interface CarQuery {
  branchId?: number
  brand?: string
  keyword?: string
  minPrice?: number
  maxPrice?: number
  fuelType?: string
  transmission?: string
  seats?: number
  sort?: string
  page?: number
  pageSize?: number
}
export interface BranchItem {
  id: number
  name: string
  address: string
  phone: string
}

// 車輛摘要：CarCell、CarSummary、彈窗共用，各種 API 回應都轉成這個形狀
export interface CarBrief {
  id: number
  brand: string
  model: string
  productionYear: number
  sellingPrice?: number      // 預約紀錄沒有售價
  branchName: string
  primaryImageUrl: string | null
}

// ---- 會員中心：對應後端 Dtos/Favorite、Reservation、Offer、TradeIn ----
export interface FavoriteItem extends CarListItem {
  status: CarStatus
  favoritedAt: string
}
export interface ReservationItem {
  id: number
  reservationDate: string
  status: string
  createdAt: string
  carId: number
  brand: string
  model: string
  productionYear: number
  carStatus: CarStatus
  primaryImageUrl: string | null
  branchName: string
  branchAddress: string
}
export interface OfferItem {
  id: number
  offerPrice: number
  status: string
  createdAt: string
  carId: number
  brand: string
  model: string
  productionYear: number
  sellingPrice: number
  carStatus: CarStatus
  primaryImageUrl: string | null
  branchName: string
}
export interface TradeInItem {
  id: number
  brand: string
  model: string
  productionYear: number
  mileage: number
  expectedPrice: number
  status: string
  createdAt: string
  images: string[]
}
export interface UpdateMeRequest {
  name: string
  phone: string
  address: string
}

// ---- 論壇發文：對應後端 CreatePostRequest（新增、編輯共用）----
export interface SavePostRequest {
  carId: number | null
  title: string
  content: string
  category: PostCategory
}
