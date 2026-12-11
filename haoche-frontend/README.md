# 好車行前端（Vue 3 + Vite + TypeScript + Tailwind CSS）

已串接後端 API。仍使用假資料的只有**訂單頁、付訂彈窗、付款結果頁**（等後端里程碑 3 綠界完成），假資料在 `src/mock/`。

## 開發

先啟動後端（`dotnet run --project CarShop`，port 5054），再執行：

```bash
npm install
npm run dev            # http://localhost:5173；/api、/uploads、/images 代理到後端
npm run build          # 型別檢查＋建置
```

## 路由

| 網址 | 頁面 |
|---|---|
| `/` | 首頁 |
| `/cars`、`/cars/:id` | 車輛列表、車輛詳情 |
| `/forum`、`/forum/:id`、`/forum/new`、`/forum/:id/edit` | 論壇 |
| `/member/profile`、`favorites`、`reservations`、`offers`、`trade-ins`、`trade-ins/new`、`orders`、`posts` | 會員中心（需登入） |
| `/auth/google/callback` | Google 登入後導回 |
| `/payment/result` | 綠界付款後導回 |

登入、註冊、Google 補填資料、預約、議價、付訂都是彈窗，不另開網址。

## 結構

```
src/
  api/              呼叫後端 API（axios，自動帶 JWT）
  stores/           Pinia：auth（登入狀態）、modal（彈窗）、favorites、toast
  types/            對應後端 DTO 的型別（camelCase，不含 CostPrice）
  constants/        狀態、分類、燃料等標籤（與後端常數、CHECK 約束一致）
  utils/            金額、里程、電話、UTC→台灣時間
  composables/      共用邏輯（載入、篩選同步網址、需要登入的操作）
  mock/             訂單假資料（綠界完成後刪除）
  components/
    layout/         AppHeader、AppFooter
    common/         彈窗、確認框、分頁、空狀態、麵包屑、狀態標籤…
    car/            CarCard、CarSummary、CarCell
    forum/          PostRow、CommentItem、CommentForm、CKEditor
    modals/         AuthModal、CompleteProfileModal、BookingModal、OfferModal、DepositModal、ModalHost
  views/            各頁面；member/ 為會員中心
```

## 之後要做

- 訂單、付訂、付款結果串接綠界（後端里程碑 3）
- reCAPTCHA、Google 地圖嵌入
