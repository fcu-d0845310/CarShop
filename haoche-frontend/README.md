# 好車行前端（Vue 3 + Vite + TypeScript + Tailwind CSS）

這一版**只有畫面（template）**，按鈕都還沒有互動，也還沒串接 API，資料來自 `src/mock/`。

## 只想看畫面

雙擊 `好車行-預覽.html`（或 `dist-standalone/index.html`），**畫面下方**的黑色工具列可以切換頁面、彈窗與各種狀態。

## 開發

```bash
npm install
npm run dev            # http://localhost:5173
npm run build          # 型別檢查＋建置
npm run build:preview  # 重新產生單一 HTML 預覽檔
```

## 看不同狀態（網址參數，接上互動後刪除）

| 參數 | 效果 |
|---|---|
| `?guest=1` | 未登入 |
| `?modal=login` | 彈窗：login／register／complete（Google 補填）／booking／booking-pick／offer／deposit |
| `?state=error` | 表單錯誤狀態（登入、註冊、預約、議價、發文） |
| `?state=menu`、`?state=mobilemenu` | 會員選單、手機選單 |
| `?state=filter`、`?state=empty` | 列表套用篩選、沒有結果（車輛、論壇） |
| `?state=reply`／`edit`／`delete`／`oponly` | 文章詳情的回覆、編輯留言、刪除確認、只看發文者 |
| `?state=deletepost`、`?state=leave` | 刪除文章確認、發文離開確認 |
| `?state=pending`／`failed` | 付款結果頁的其他狀態 |

## 路由

| 網址 | 頁面 |
|---|---|
| `/` | 首頁 |
| `/cars`、`/cars/:id` | 車輛列表、車輛詳情 |
| `/forum`、`/forum/:id`、`/forum/new`、`/forum/:id/edit` | 論壇 |
| `/member/profile`、`favorites`、`reservations`、`offers`、`trade-ins`、`trade-ins/new`、`orders`、`posts` | 會員中心 |
| `/payment/result` | 綠界付款後導回 |

登入、註冊、Google 補填、預約、議價、付訂都是彈窗，不另開網址。

## 結構

```
src/
  types/            對應資料庫與後端 DTO 的型別（camelCase，不含 CostPrice）
  constants/        狀態、分類、燃料等標籤（與後端常數、CHECK 約束一致）
  utils/format.ts   金額、里程、電話、UTC→台灣時間
  mock/             假資料（對應 data.sql），串接 API 後刪除
  composables/usePreview.ts  讀網址參數切換狀態（接上互動後刪除）
  components/
    layout/         AppHeader、AppFooter、PreviewBar（只在預覽檔出現）
    common/         彈窗、確認框、分頁、空狀態、麵包屑、狀態標籤…
    car/            CarCard、CarSummary、CarCell
    forum/          PostRow、CommentItem、CommentForm、RichEditorMock、CategoryPill
    modals/         AuthModal、CompleteProfileModal、BookingModal、OfferModal、DepositModal、ModalHost
  views/            各頁面；member/ 為會員中心
```

## 之後要做

- 互動（篩選、彈窗開關、表單驗證、登入狀態）→ 屆時加 Pinia
- `src/api/` 串接後端，取代 `src/mock/`
- 內文編輯器換成 CKEditor 5、reCAPTCHA、Google 地圖嵌入
