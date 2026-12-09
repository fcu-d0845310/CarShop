// 暫時的假資料：對應 database/data.sql（不含 CostPrice）。串接 API 後刪除這個資料夾。
// 車輛照片先用網路示意圖；正式資料是 CarImages 的 /images/seed/car-{Id}-{序號}.png
import type { Branch, Car, CarBrief, CarStatus, FuelType, Favorite, Member, Offer, Order, PostDetail, PostListItem, Reservation, TradeIn, Transmission, CommentItem } from '@/types'

export const branches: Branch[] = [
  { id: 1, name: '台北內湖店', address: '台北市內湖區瑞光路 168 號', phone: '0227971688' },
  { id: 2, name: '台中西屯店', address: '台中市西屯區台灣大道三段 520 號', phone: '0423585200' },
  { id: 3, name: '高雄左營店', address: '高雄市左營區博愛二路 366 號', phone: '075563660' },
]

const PHOTOS = [
  'photo-1606664515524-ed2f786a0bd6', 'photo-1619767886558-efdc259cde1a', 'photo-1617788138017-80ad40651399', 'photo-1618843479313-40f8afb4b4d8',
  'photo-1503376780353-7e6692767b70', 'photo-1555215695-3004980ad54e', 'photo-1556189250-72ba954cfc2b', 'photo-1609521263047-f8f205293f24',
  'photo-1580274455191-1c62238fa333', 'photo-1603584173870-7f23fdae1b7a', 'photo-1542362567-b07e54358753', 'photo-1549317661-bd32c8ce0db2',
  'photo-1553440569-bcc63803a83d', 'photo-1617531653332-bd46c24f2068', 'photo-1607853554439-0069ec0f29b6',
]
export const photo = (i: number, w = 1200) => `https://images.unsplash.com/${PHOTOS[i % PHOTOS.length]}?auto=format&fit=crop&w=${w}&q=80`

type Row = [number, number, string, string, string, number, number, number, FuelType, Transmission, number, number, CarStatus, string, number, string]
const rows: Row[] = [
  [1, 1, 'Toyota', '白色', 'Corolla Altis 1.8', 2019, 62000, 1798, 'Gasoline', 'Automatic', 5, 465000, 'Available', '一手車，原廠定期保養紀錄完整。內裝乾淨無異味，輪胎於去年更換。適合通勤與家庭使用。', 3, '2026-11-02'],
  [2, 2, 'Toyota', '銀色', 'RAV4 2.5 Hybrid', 2021, 38000, 2487, 'Hybrid', 'Automatic', 5, 958000, 'Available', '油電版本，市區油耗表現優異。配備 TSS 主動安全系統、電動尾門，原廠保固尚有剩餘。', 3, '2026-11-05'],
  [3, 3, 'Toyota', '珍珠白', 'Sienta 1.5 Hybrid', 2023, 18000, 1496, 'Hybrid', 'Automatic', 7, 728000, 'Available', '七人座油電小休旅，雙側電動滑門方便接送小孩。里程低、車況近新。', 2, '2026-11-08'],
  [4, 1, 'Honda', '黑色', 'Civic Type R 2.0', 2018, 45000, 1996, 'Gasoline', 'Manual', 4, 1380000, 'Available', 'FK8 世代，六速手排。全車原漆，無賽道使用紀錄，原廠保養。', 3, '2026-11-10'],
  [5, 2, 'Honda', '灰色', 'CR-V 1.5 VTi-S', 2020, 55000, 1498, 'Gasoline', 'Automatic', 5, 798000, 'Available', '渦輪增壓引擎，後座與行李廂空間寬敞。配備 Honda SENSING，已完成第三方認證檢測。', 2, '2026-11-12'],
  [6, 3, 'Mazda', '紅色', 'MX-5 2.0', 2017, 41000, 1998, 'Gasoline', 'Manual', 2, 788000, 'Available', '雙門敞篷跑車，經典魂動紅。軟頂無破損，六速手排換檔手感佳。', 3, '2026-11-13'],
  [7, 1, 'Mazda', '深灰色', 'CX-5 2.2 SKYACTIV-D', 2019, 72000, 2191, 'Diesel', 'Automatic', 5, 698000, 'Available', '柴油版本，扭力充沛、長途油耗表現好。配備 BOSE 音響與 360 度環景影像。', 2, '2026-11-15'],
  [8, 2, 'Lexus', '黑色', 'ES 300h', 2020, 48000, 2487, 'Hybrid', 'Automatic', 5, 1450000, 'Reserved', '油電豪華房車，車內安靜舒適。原廠保養，配備電動椅記憶、Mark Levinson 音響。', 3, '2026-11-16'],
  [9, 1, 'BMW', '藍色', '320i M Sport', 2021, 30000, 1998, 'Gasoline', 'Automatic', 5, 1580000, 'Available', 'G20 世代 M Sport 套件，操控靈活。原廠保固內，配備數位儀表與抬頭顯示器。', 3, '2026-11-18'],
  [10, 3, 'Mercedes-Benz', '黑色', 'V250d', 2019, 85000, 2143, 'Diesel', 'Automatic', 7, 2280000, 'Available', '七人座商旅，雙側電動滑門、獨立座椅。適合商務接送與大家庭出遊。', 2, '2026-11-20'],
  [11, 1, 'Tesla', '白色', 'Model 3 Long Range', 2022, 28000, 0, 'Electric', 'Automatic', 5, 1290000, 'Available', '雙馬達四輪驅動長程版，電池健康度良好。附原廠家用充電座。', 3, '2026-11-21'],
  [12, 2, 'Ford', '白色', 'Focus 1.5 EcoBoost', 2016, 98000, 1497, 'Gasoline', 'Automatic', 5, 328000, 'Available', '入門代步首選，價格親民。已更換電瓶與煞車來令片，車況穩定。', 2, '2026-11-22'],
  [13, 3, 'Volkswagen', '灰色', 'Golf 280 TSI', 2018, 67000, 1395, 'Gasoline', 'Automatic', 5, 528000, 'Available', '經典掀背車，底盤紮實。DSG 變速箱已完成保養，附完整保養紀錄。', 3, '2026-11-24'],
  [14, 2, 'Hyundai', '銀色', 'IONIQ 5', 2023, 15000, 0, 'Electric', 'Automatic', 5, 1350000, 'PendingPayment', '純電跨界休旅，支援 800V 快充。車內空間寬敞，配備 V2L 對外供電功能。', 3, '2026-11-25'],
  [15, 3, 'Suzuki', '綠色', 'Jimny 1.5', 2020, 33000, 1462, 'Gasoline', 'Manual', 4, 868000, 'Available', '硬派越野小車，五速手排、分時四驅。無涉水紀錄，原廠配件齊全。', 2, '2026-11-26'],
]

export const cars: Car[] = rows.map((r) => ({
  id: r[0], branchId: r[1], brand: r[2], color: r[3], model: r[4], productionYear: r[5], mileage: r[6], displacement: r[7],
  fuelType: r[8], transmission: r[9], seats: r[10], sellingPrice: r[11], status: r[12], description: r[13],
  images: Array.from({ length: r[14] }, (_, i) => ({ imageUrl: photo(r[0] * 3 + i), isPrimary: i === 0 })),
  createdAt: `${r[15]}T02:00:00Z`,
}))

export const carById = (id: number) => cars.find((c) => c.id === id)!
export const branchById = (id: number) => branches.find((b) => b.id === id)!

// ---- 會員 ----
export const me: Member = {
  id: 900, email: 'jianmin@example.com', name: '王建民', phone: '0912345678', identityNumberMasked: 'A12****789',
  address: '台北市內湖區瑞光路 100 號 5 樓', authProvider: 'Local', createdAt: '2026-10-02T01:00:00Z',
}
export const favorites: Favorite[] = [
  { carId: 11, createdAt: '2026-11-24T13:10:00Z' },
  { carId: 8, createdAt: '2026-11-20T00:30:00Z' },
  { carId: 1, createdAt: '2026-11-12T11:45:00Z' },
]
export const reservations: Reservation[] = [
  { id: 3, carId: 5, reservationDate: '2026-12-02T06:00:00Z', status: 'Pending', createdAt: '2026-11-26T02:12:00Z' },
  { id: 1, carId: 13, reservationDate: '2026-11-30T02:30:00Z', status: 'Pending', createdAt: '2026-11-22T10:40:00Z' },
]
export const offers: Offer[] = [{ id: 2, carId: 9, offerPrice: 1480000, status: 'Pending', createdAt: '2026-11-25T12:30:00Z' }]
export const tradeIns: TradeIn[] = [
  { id: 1, brand: 'Toyota', model: 'Yaris 1.5', productionYear: 2016, mileage: 88000, expectedPrice: 280000, status: 'Pending', imageUrls: [photo(5, 300), photo(6, 300), photo(7, 300)], createdAt: '2026-11-20T01:00:00Z' },
]
export const orders: Order[] = [
  { orderNo: 'HC2026112800012', carId: 14, depositAmount: 67500, paymentStatus: 'Pending', paymentMethod: null, createdAt: '2026-11-28T02:00:00Z', expiresAt: '2026-11-28T02:15:00Z', paidAt: null },
  { orderNo: 'HC2026111500007', carId: 8, depositAmount: 72500, paymentStatus: 'Paid', paymentMethod: '信用卡', createdAt: '2026-11-15T07:10:00Z', expiresAt: '2026-11-15T07:25:00Z', paidAt: '2026-11-15T07:16:00Z' },
  { orderNo: 'HC2026110300003', carId: 12, depositAmount: 16400, paymentStatus: 'Expired', paymentMethod: null, createdAt: '2026-11-03T03:02:00Z', expiresAt: '2026-11-03T03:17:00Z', paidAt: null },
]

// ---- 論壇 ----
const c = (id: number, parentId: number | null, authorId: number, authorName: string, createdAt: string, content: string, replies: CommentItem[] = []): CommentItem =>
  ({ id, parentId, authorId, authorName, createdAt, content, replies })

export const postDetail: PostDetail = {
  id: 128, title: '2019 Altis 跑到 6 萬公里，大保養花了多少？', category: 'Maintenance', authorId: 1001, authorName: '林志豪',
  carId: 1, carName: 'Toyota Corolla Altis 1.8', createdAt: '2026-11-26T01:42:00Z',
  content: `<p>上個月剛好跑到 6 萬公里，回原廠做大保養。之前在論壇問過大家行情，這次把單據整理出來，給同車款的車主參考。</p>
<h2>這次更換的項目</h2>
<figure class="table"><table><thead><tr><th>項目</th><th>金額（元）</th></tr></thead><tbody>
<tr><td>機油＋機油芯（0W-20）</td><td>1,850</td></tr><tr><td>火星塞 ×4</td><td>2,400</td></tr><tr><td>變速箱油</td><td>3,200</td></tr>
<tr><td>煞車油、水箱精</td><td>2,100</td></tr><tr><td>空氣芯、冷氣芯</td><td>1,300</td></tr><tr><td><strong>合計</strong></td><td><strong>10,850</strong></td></tr>
</tbody></table></figure>
<p>整體比預期便宜一點。技師說皮帶還很新，可以等到 8 萬公里再一起換。下次保養我再來更新。</p>`,
  comments: [
    c(12801, null, 1002, '陳怡君', '2026-11-26T04:30:00Z', '請問變速箱油是整個換掉，還是只有排放一部分？\n我的車也快 6 萬公里了。', [
      c(12804, 12801, 1001, '林志豪', '2026-11-26T04:41:00Z', '原廠說是用循環機換的，大概換掉 8 成。'),
      c(12805, 12801, 1004, '張雅婷', '2026-11-26T05:20:00Z', '@林志豪 循環機的話這個價格算合理，外面保養廠大約也是 3,000 上下。'),
    ]),
    c(12802, null, 900, '王建民', '2026-11-26T05:35:00Z', '火星塞是換銥合金的嗎？2,400 感覺很划算。', [
      c(12806, 12802, 1001, '林志豪', '2026-11-26T05:55:00Z', '對，原廠的銥合金。'),
      c(12807, 12802, 1005, '黃冠宇', '2026-11-26T06:15:00Z', '@林志豪 我上次在副廠換也是差不多這個價。'),
    ]),
    c(12803, null, 1006, '李佳穎', '2026-11-26T06:20:00Z', '謝謝分享！表格很清楚，已經收藏這篇。'),
  ],
}

export const posts: PostListItem[] = [
  { id: 128, title: postDetail.title, category: 'Maintenance', createdAt: postDetail.createdAt, authorName: '林志豪', carId: 1, carName: 'Toyota Corolla Altis 1.8', commentCount: 7 },
  { id: 127, title: '看中台中店那台 CR-V，有人去現場看過嗎？', category: 'Question', createdAt: '2026-11-25T23:10:00Z', authorName: '陳怡君', carId: 5, carName: 'Honda CR-V 1.5 VTi-S', commentCount: 4 },
  { id: 126, title: '從油車換到 Model 3 半年，電費跟保養的真實紀錄', category: 'Review', createdAt: '2026-11-25T13:30:00Z', authorName: '王建民', carId: 11, carName: 'Tesla Model 3 Long Range', commentCount: 3 },
  { id: 125, title: '第一次買二手車，預算 60 萬該看哪些重點？', category: 'Discussion', createdAt: '2026-11-25T03:05:00Z', authorName: '張雅婷', carId: null, carName: null, commentCount: 2 },
  { id: 124, title: 'Focus 1.5 EcoBoost 低速頓挫是正常的嗎？', category: 'Question', createdAt: '2026-11-22T12:00:00Z', authorName: '黃冠宇', carId: 12, carName: 'Ford Focus 1.5 EcoBoost', commentCount: 1 },
  { id: 123, title: 'MX-5 手排開了兩年的優缺點', category: 'Review', createdAt: '2026-11-21T08:20:00Z', authorName: '李佳穎', carId: 6, carName: 'Mazda MX-5 2.0', commentCount: 0 },
  { id: 122, title: '入冬前自己檢查雨刷和胎紋的小撇步', category: 'Maintenance', createdAt: '2026-11-20T00:30:00Z', authorName: '吳宗翰', carId: null, carName: null, commentCount: 0 },
  { id: 121, title: 'RAV4 油電和 CX-5 柴油，長途通勤怎麼選？', category: 'Discussion', createdAt: '2026-11-18T14:15:00Z', authorName: '周品妤', carId: 2, carName: 'Toyota RAV4 2.5 Hybrid', commentCount: 1 },
]
export const myPosts: PostListItem[] = [
  posts[2],
  { id: 1001, title: 'Model 3 長途旅行：台北到墾丁的充電規劃', category: 'Review', createdAt: '2026-11-10T11:20:00Z', authorName: '王建民', carId: 11, carName: 'Tesla Model 3 Long Range', commentCount: 0 },
]

// 文章詳情：128 有完整內容與留言；其他文章用簡單內容示意；找不到回 null（對應 API 404）
export function getPostDetail(id: number): PostDetail | null {
  if (id === postDetail.id) return postDetail
  const p = [...posts, ...myPosts].find((x) => x.id === id)
  if (!p) return null
  const mine = p.authorName === me.name
  return {
    id: p.id, title: p.title, category: p.category, createdAt: p.createdAt, authorId: mine ? me.id : 1010 + p.id, authorName: p.authorName,
    carId: p.carId, carName: p.carName,
    content: '<p>半年開了一萬兩千公里，在家充電為主，電費大約是原本油錢的三分之一。保養只換過冷氣濾網。</p><p>缺點是長途要規劃充電站，假日超充站常常要排隊。</p>',
    comments: mine && p.id === 126 ? [
      c(12601, null, 1010, '蔡宛真', '2026-11-26T01:00:00Z', '家裡有充電樁真的差很多！'),
      c(12602, null, 1011, '鄭凱文', '2026-11-26T02:00:00Z', '請問保險費有比較貴嗎？', [c(12603, 12602, me.id, me.name, '2026-11-26T03:00:00Z', '比油車貴一些，大概多兩三千。')]),
    ] : [],
  }
}

// 訂單（後端尚未完成）仍用假資料：假車輛轉成 CarCell 使用的摘要
export const briefById = (id: number): CarBrief => {
  const car = carById(id)
  return {
    id: car.id,
    brand: car.brand,
    model: car.model,
    productionYear: car.productionYear,
    sellingPrice: car.sellingPrice,
    branchName: branchById(car.branchId).name,
    primaryImageUrl: (car.images.find((i) => i.isPrimary) ?? car.images[0]).imageUrl,
  }
}
