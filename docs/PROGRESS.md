# CarShop 開發進度（給 Claude 接手用）

> 最後更新：2026-12-11
> 換電腦或使用網頁版 Claude 時，先讀這份檔案，再讀 `CLAUDE.md`、`docs/REQUIREMENTS.md`、`docs/ARCHITECTURE.md`。

## 〇、整體狀態總覽（2026-12-11）

- **API 完成 26 支**：Email 註冊／登入、**Google 登入（authorize-url、callback、complete-profile＋「未補填 → 403」授權原則，2026-12-11）**、`/api/me`、車輛／品牌／分店、收藏、預約／議價／賣車申請（里程碑 2 全部）、論壇（里程碑 4 全部）
  - Google 登入**尚未用真的 Google 帳號測完整流程**（開發者自己測，測試步驟見第二節）；整合測試（步驟 7）未做
- **API 未做（需要串外部服務）**
  - 里程碑 3 線上付訂（綠界）：`POST /api/orders`、`GET /api/me/orders`、`GET /api/orders/{orderNo}`、`ecpay/notify`、`ecpay/return`，以及釋放逾時訂單的背景工作
- **非 API 的收尾**：reCAPTCHA、手機格式（#29）、安全標頭（CSP、nosniff）、測試（目前 6 個）、API 文件（見待辦）
- **前端（Vue）**：2026-12-04 放進 repo 根目錄 `haoche-frontend/`（Vue 3＋TypeScript＋Vite＋Tailwind＋vue-router＋Pinia）；**2026-12-09 已串接所有後端已完成的 API**（commit `72f709a`「完成前後端串接」已 push）。仍是假資料：訂單頁、付訂彈窗、付款結果頁（等後端里程碑 3）；Google 登入前端 2026-12-11 已串接
  - 2026-12-04 決定：HTTP 用 **axios**（攔截器自動帶 JWT）、狀態管理裝 **Pinia**；串接順序：基礎（axios、錯誤處理）→ 論壇唯讀 → 登入 → 論壇寫入 → 發文＋CKEditor 5（`licenseKey: 'GPL'`、SimpleUploadAdapter）
  - 2026-12-04 **已完成並用 curl 測試**：`GET /api/posts` 加 `brand`、`sort`，新增 `GET /api/posts/brands`、`GET /api/me/posts`（`PostService.GetMyPostsAsync`，與 `GetPostsAsync` 分開，分頁與投影各寫一份）
    - `brand`：`p.Car != null && p.Car.Brand == brand`（沒關聯車輛的文章被排除）；下拉選單資料**新增** `GET /api/posts/brands`：文章有關聯到的車輛品牌（含已售出），Distinct、依字母排序
    - `sort`：`newest`（預設）／`comments`（留言數多到少 → CreatedAt 新到舊 → Id）；`AllowedValues` 驗證，字串不建常數
    - `GET /api/me/posts`：[登入] 回傳 `PageResult<PostListItem>`，**分頁**（page、pageSize，同 `/api/posts`）；寫在 `PostController`（`[HttpGet("/api/me/posts")]`）
  - 註解裡預計的 API 與後端不一致，串接時要對齊：`FavoritesView` 寫 `DELETE /api/cars/{id}/favorite`（後端是 `DELETE /api/me/favorites/{carId}`）；`MyPostsView`、`ForumListView` 需要的 API 已在後端補上（見上一點）
  - 2026-12-04 後端 **CORS** 完成（見待辦）
  - 2026-12-04 **開發者是 Vue 初學者，用「上課＋練習」方式學**（開發者自己寫，Claude 講觀念、出練習、檢查）。開發環境改用 **VS Code**（開 repo 根目錄、裝 Vue - Official；終端機用 Git Bash，因為 PowerShell 擋 npm.ps1）
    - 課程：1 模板語法＋`ref`＋`v-model` → 2 `onMounted`＋axios 抓列表 → 3 `watch`＋網址同步＋分頁 → 4 Pinia 登入 → 5 留言／編輯／刪除 → 6 CKEditor
    - **第 1 課完成**：`ForumListView.vue` 加了 `keyword`、`category`、`brand`、`sort` 四個 `ref` 並用 `v-model` 綁定（「共 N 篇」下方有一行暫時的除錯顯示，之後要刪）
    - **2026-12-06 決定保留 TypeScript**（開發者考慮過改 JS，最後保留）：寫法採「必要時才寫型別」，只有空陣列／`null` 的 `ref`（例 `ref<string[]>([])`）和對照後端 DTO 的型別要自己寫，其餘靠推斷
    - **第 3 課 A 完成**（2026-12-06）：查詢抽成 `loadPosts()`，`onMounted(loadPosts)`，`watch([category, brand, sort, keyword], loadPosts)`，搜尋框改 `v-model.lazy`（按 Enter／離開才查）
    - **第 3 課加分練習完成**（2026-12-07）：品牌選單改接 `GET /api/posts/brands`（`api/posts.ts` 的 `getBrands(): Promise<string[]>`；`ForumListView` 的 `brands = ref<string[]>([])`＋`loadBrands()`，`onMounted(() => { loadPosts(); loadBrands() })`，不放進 `watch`）；經 Vite proxy 測試 200
      - 學到：`onMounted` 只收一個函式（不像 `watch` 可收陣列）；Vue 的 `onMounted` 型別是 `any`，傳陣列型別檢查不會報錯，但執行時 `hook is not a function` → 型別檢查通過仍要實際跑
    - 思考題（truthy/falsy、`v-if="posts.length"`）已回答
    - **第 3 課 B 分頁完成**（2026-12-07，截圖確認）：`page` ref、`pageSize` 常數、`totalPages = computed(Math.ceil(...))`、`changePage(n)`（先改 page 再查）、watch 篩選時先 `page = 1` 再查；`AppPagination.vue` 加 `defineEmits<{ change: [page: number] }>()`、上一頁／下一頁 `emit`、頁碼 `v-for="n in totalPages"`＋`:class` 切換目前頁＋`:aria-current`（頁數多時的「…」省略還沒做）。不用 `watch(page)`（會和篩選的 watch 重複查詢），3C 改成「網址變了才查」
      - 順便修了 `PostRow.vue` 的打字錯誤 `sm:grid-cols-[88px_1frok_72px]` → `1fr`（上次 commit 就有，造成論壇列表排版跑掉）
    - **第 3 課 C 網址同步完成**（2026-12-07，型別檢查通過、截圖確認 `?category=Review&sort=comments`、`?brand=Toyota`、`?page=2` 都能從網址還原）：網址是唯一資料來源；`useRouter()`；輔助函式 `queryString(key)`／`updateQuery(changes)`（展開運算子、空值從網址拿掉、`router.push`）；4 個篩選改成可寫入 computed（get 讀網址、set 改網址並 `page: undefined`；`sort` 預設 `|| "newest"`）；`page = computed(() => Number(queryString("page")) || 1)`；`changePage` 只 `updateQuery({ page: n })`；`onMounted` 只留 `loadBrands`；`watch(() => route.query, loadPosts, { immediate: true })` 取代舊 watch
      - 學到：`computed({ get, set })` 物件寫法 get/set 都要有，唯讀用 `computed(() => ...)`；後端遇到不認得的 sort 回 400（錯誤處理第 4 課做）
      - 互動測試（換選單改網址、上一頁）交給開發者自己點
    - **論壇列表不做車輛篩選**（2026-12-07 開發者決定，由 Claude 實作）：拿掉「關聯車輛」mock 選單與網址 `?carId=` 篩選（覺得「看這台車的文章要帶 id 很怪」）；`CarDetailView` 的「在車主論壇看全部討論」改成「前往車主論壇」連到 `/forum`。**保留**：後端 `PostQuery.CarId` 與前端 `PostQuery.carId`（車輛詳細頁的「這台車的討論」區塊串接時用 `GET /api/posts?carId=&pageSize=`）、「發表這台車的討論」`/forum/new?carId=`（發文關聯車輛）
      - 「清除篩選」（EmptyState）接上 `clearFilters()`＝`router.push({ query: {} })`；搜尋框 `lg:col-span-6`、排序手機版 `col-span-2`；此頁已不再使用 `@/mock`、`usePreview`、`carTitle`；mock chips 與「重設全部」已移除
    - **已套用篩選標籤完成**（2026-12-07，開發者要求由 Claude 實作並講解；截圖確認三個條件都有標籤、只有排序時不顯示）：`chips` computed 只列有值的 keyword／category（`CATEGORY_LABEL[category.value as PostCategory] ?? category.value` 轉中文）／brand，排序不算篩選；✕ 呼叫 `removeFilter(key)` → `updateQuery({ [key]: undefined, page: undefined })`；「重設全部」與 EmptyState「清除篩選」共用 `clearFilters()`（排序也會重設）；後端不用改
    - 3 課的修改已由開發者 commit `efb06e9` 並 push
    - **第 4 課 Pinia 登入進行中**（2026-12-08），拆成 4A store／4B 登入彈窗接 store／4C axios 攔截器帶 token＋401 自動登出＋標頭改用 `/api/me` 名字／4D 錯誤訊息（帳密錯誤、429）
      - 後端已有：`POST /api/auth/login` 回 `{ accessToken, expiresAt }`（body，不是 header）、`GET /api/me`（`MeProfile`）；JWT 2 小時、存 localStorage（ARCHITECTURE A3）；目前後端沒有 reCAPTCHA，彈窗的 `RecaptchaMock` 先不接
      - **4A 完成**（2026-12-09）：`main.ts` 加 `.use(createPinia())`；`types` 加 `LoginRequest`、`TokenResult`（`expiresAt`）；`src/api/auth.ts` 的 `login(req)`（`http.post('auth/login', req)` 回 `res.data`）；`src/stores/auth.ts`（`token = ref(localStorage.getItem("token"))`、`isLoggedIn`、`async login` 存 Pinia＋localStorage、`logout` 清 null＋`removeItem`）；思考題「token 過期但 localStorage 還在」留到 4C
      - **4B 完成**（2026-12-09，開發者實際登入／登出測試通過）：決定用獨立的 **`useModalStore`**（`current: ref<string | null>`、`open(name)`、`close()`）管理彈窗開關，不放在 auth store；`BaseModal` 加 `defineEmits<{ close: [] }>()`，✕ 按鈕 `emit('close')`；`AuthModal` 登入表單 `v-model` email/password、`@submit.prevent="submit"`（`await auth.login(...)` 成功才 `modal.close()`）、`<BaseModal @close="modal.close()">`；`ModalHost` 的 AuthModal 改成 `:open="modalStore.current === 'login'"`；`AppHeader` 改用 `auth.isLoggedIn`、「立即登入」`modal.open('login')`、「登出」`auth.logout`
      - 尚未處理：會員選單仍靠 `?state=menu` 打開（要改成點名字切換）；標頭名字還是 mock `me`（4C）；`ModalHost` 的 AuthModal 還接著預覽的 `:show-errors`（4D 換掉）；`AuthModal`／`ModalHost` import 寫了 `.ts` 副檔名（可拿掉）；其他彈窗（預約、議價、付訂、補填資料）仍用 `?modal=`，做到那些功能再改
      - 註冊（含分頁切換 `modal.open('register')`、`api` 的 `register()`、`RegisterRequest`、store 的 `register`）排在 4D 之後當 **4E**；Google 登入、reCAPTCHA 後端未做，前端不接
      - 已講解：Pinia＝全站共用（像 Singleton）、setup store 寫法＝ref/computed/function、`defineStore` 第二個參數只執行一次、`useXxx` 命名；具名 vs 預設匯出（大括號）；方法鏈可拆開寫；`query`（query string）vs `req`（body）；JWT 登入時在回應 body、之後放請求 header；參數要寫型別、沒有 await 就不用 async；`ref<string | null>(null)` 要標型別；script 讀 ref 要 `.value`（Ref 傳給要 string 的參數會型別錯誤）；`@click="fn"` 會把點擊事件當第一個參數傳入，要帶參數就寫 `fn('login')`；`@submit.prevent`
      - **4C 完成**（2026-12-09，開發者手動測試通過；Claude 用 Edge DevTools Protocol 放假 token 驗證 401 自動登出只送一次 `/api/me`、token 被清掉、標頭變回「立即登入」）：
        - `http.ts` 請求攔截器：`if (auth.token)` 才加 `Authorization: Bearer ${auth.token}`（`useAuthStore()` 寫在攔截器函式內）；回應攔截器：`401 && auth.isLoggedIn` → `auth.logout()`，一律 `return Promise.reject(error)`
        - `types` 加 `MeProfile`（對應後端 `Dtos/Me/MeProfile.cs`）；`src/api/me.ts` 的 `getMe()`；auth store 加 `user = ref<MeProfile | null>(null)`、`loadMe()`，`login` 先存 token 再 `await loadMe()`，`logout` 清 `user`；`user` 不存 localStorage
        - `App.vue` 的 `onMounted`：有 token 就 `auth.loadMe()`（F5 後補回會員資料；token 失效時觸發 401 自動登出＝4A 思考題的答案）
        - `AppHeader`：mock `me` 換成 `auth.user?.name`／`email`；會員選單、手機選單改成元件自己的 `ref(false)`，點擊 `x = !x` 切換；`watch(() => route.fullPath)` 換頁關閉、`watch(() => auth.isLoggedIn)` 登入狀態改變關閉（開發者選 watch 寫法，涵蓋 401 自動登出）；`usePreview` 已從標頭移除
        - 學到：攔截器影響所有請求，`if(auth)` 永遠成立會送出 `Bearer null`；401 時呼叫 `loadMe` 會無限迴圈；錯誤處理不 return 會把錯誤吃掉；不是所有狀態都放 store（只有共用的才放）；`v-if` 不會清掉 ref 的值；換頁要 `= false` 不是 `= !x`
    - **4D 完成**（2026-12-09）：`src/api/errors.ts` 的 `getErrorMessage(error: unknown)`（非 axios 錯誤／無回應／429 讀 `retry-after`／其餘讀 Problem Details `title`）；`AuthModal` 登入用 try/catch 顯示在 `AlertBox`，空白欄位前端先擋不送請求。已測：空白、帳密錯誤、第 11 次 429 皆正確；開發時後端關掉會由 Vite proxy 回 500，顯示「發生錯誤，請稍後再試」（正式環境才會走「無法連線到伺服器」）
    - **4E 完成**（2026-12-09，Claude 代寫）：`RegisterRequest` 型別、`api/auth.ts` 的 `register()`、store 的 `register`（與 `login` 共用 `saveToken`，註冊成功即登入）；`AuthModal` 註冊表單用 `reactive` 物件、前端先依後端規則檢查（中文訊息）、後端 400 的 `errors` 由 `getFieldErrors` 轉成欄位訊息（`Email` → `email`），其他錯誤（409、429）顯示在表單上方；分頁切換用 `modal.open('login'|'register')`，`ModalHost` 依 `modal.current` 決定 `tab`；開彈窗清空表單、切分頁清錯誤；`showErrors` 已從 AuthModal 移除。已測：分頁切換、空白／格式錯誤不送請求、身分證檢查碼錯由後端回 400 顯示在欄位下方。**未測：註冊成功與 409 重複**（避免在開發資料庫留測試帳號，請開發者手動測）
    - 下一步：第 4 課收尾（開發者手動測註冊成功），之後第 5 課留言／編輯／刪除
    - **第 5 課 文章內頁**（2026-12-09）：
      - 5A ✅ `getPost` + `PostDetailView` 用 `watch(() => props.id, loadPost, {immediate:true})` 載入，`notFound` 與 `post` 分開（`v-if="notFound"`／`v-else-if="post"`），已測 1002、同元件換 id、999999
      - 5B ✅ `CommentForm` 用 `v-model` + `emit('submit', text)`；`createComment`；`PostDetailView` 的 `addComment` 成功後 `loadPost()` 並用 `:key` 重建表單清空；登入判斷改用 `auth`，`currentUserId` 改用 `auth.user?.id`
      - 5C ✅（Claude 代寫）開發者選擇用 **provide／inject** 取代 emit 轉傳（練習＋支援多層）：`components/forum/commentActions.ts` 定義 `CommentActions` 介面與 `InjectionKey`；`PostDetailView` provide `editingId`／`replyingId` 與 startReply／startEdit／cancel／reply／save／remove，API 統一走 `runCommentAction`（成功關表單＋重載，失敗顯示在留言區上方 AlertBox）；`CommentItem` inject，拿掉 editingId／replyingId props；回覆第二層加 `@名字 `；刪除用 `ConfirmDialog`（新增 cancel／confirm emit），顯示會一起刪的回覆數。`updateComment`／`deleteComment` 由開發者寫。已測未登入時渲染無錯誤；**登入後的回覆／編輯／刪除待開發者手動測**
      - 5D ✅（Claude 代寫）刪除文章（ConfirmDialog）、只看發文者、側欄關聯車輛＋同車討論（`Promise.allSettled`）
    - **前端全部串接**（2026-12-09，Claude 代寫，開發者要求）：首頁、車輛列表（篩選存網址 `useQueryFilters`）、車輛詳情、預約／議價彈窗、會員中心（收藏／預約／議價／賣車申請含上傳／個人資料／我的文章）、發文／編輯（CKEditor 5，GPL，`SimpleUploadAdapter` → `/api/posts/images`）
      - 開發者決定：未登入進需登入頁 → 導回首頁＋開登入彈窗（`router.beforeEach` + `meta.requiresAuth`）；訂單頁、付訂彈窗、付款結果、Google 補填保留假資料（後端未完成）；CKEditor 用 GPL；文章側欄兩個都串
      - 新增：`api/cars.ts`、`api/member.ts`、`stores/favorites.ts`、`stores/toast.ts`、`composables/useRequireLogin|useLoader|useQueryFilters.ts`、`utils/car.ts`、`ChipGroup`、`AppToast`、`RichEditor`；刪除 `RichEditorMock`
      - 驗證：`npm run build` 通過；無頭 Edge 自動測試未登入與登入流程全部通過
      - 測試帳號 `e2e-test@example.com` 留在開發資料庫，含預約、議價、賣車申請各 1 筆（無刪除 API）；文章／留言／收藏已刪、個資已還原
      - 教學文件：前端串接教學 PDF（每節左觀念右程式碼，§0–§12），未放進 repo（開發者自行保存）
      - 已知限制：預約彈窗與發文的車輛下拉最多 50 台（後端 pageSize 上限）；會員中心選單只有收藏顯示數量；CKEditor 上傳的 token 在編輯器建立時帶入，寫超過 2 小時 token 過期上傳會失敗
      - 開發者已 commit `72f709a` 並 push（2026-12-09）
    - **下一步**：開發者手動測 Google 登入（見第二節）→ 步驟 7 整合測試 → 里程碑 3 綠界付訂；完成後再把前端訂單相關的假資料頁換成 API
    - 已知、之後再處理：快速切換篩選的競爭條件（`AbortController`，尚未做）；論壇列表的 `loading` 仍未顯示在畫面上（其他頁已用 `useLoader` 顯示）；~~「共 N 篇」下方的除錯行~~ 已刪
    - **第 2 課完成**：已完成 `types/index.ts` 的 `PageResult<T>`（camelCase）、`src/api/http.ts`（`axios.create({ baseURL: '/api' })`，token 攔截器第 4 課再加）、`src/api/posts.ts`（`PostQuery`、`getPosts`）；步驟 4 完成：`ForumListView` 用 `onMounted` 呼叫 `getPosts`，`posts`／`totalCount`／`loading` 三個 `ref`，mock 的 `list` 已移除（經 Vite proxy 測試 200）
    - 預覽稿檔案（`mock/`、`usePreview.ts`、`PreviewBar.vue`、`RichEditorMock.vue`、`vite.standalone.config.ts`）**串接時一頁一頁拿掉，不一次刪**（一次刪會讓 23 個檔案編譯失敗）
    - 後端要用 `http` 設定檔啟動（5054），`https` 設定檔會被 `UseHttpsRedirection` 轉走
- 2026-12-03 開發者決定：上面的項目先都不做，暫停在這裡

## 一、協作方式（重要）

- **開發者自己寫程式，Claude 負責引導**：拆步驟、給提示和思考題、檢查程式碼、執行 `dotnet build` / `dotnet test`、用 curl 測試 API。
- 只有開發者明確說「幫我寫好／幫我改／幫我補好」時，Claude 才直接改程式碼，改完要說明改了什麼。
- 回答要**簡短**。
- 開發者自己 commit、push，commit 訊息也自己寫（記得用雙引號包起來）。Claude 不執行 `git commit` / `git push`。
- 需要做決定的地方先列出選項和建議，由開發者決定。
- 金鑰只放 User Secrets；產生金鑰時請開發者在**自己的終端機**執行，不要貼進對話。

## 二、里程碑 1：會員（Email 註冊／登入）

**已完成**
- JWT：`JwtHelper`（Singleton），`sub` claim 存 userId，`MapInboundClaims = false`
- `POST /api/auth/register`、`POST /api/auth/login`
  - 登入失敗時 `LoginAsync` 丟 `UnauthorizedException` → 401
  - Email 或身分證重複 → `ConflictException` → 409
- 身分證
  - `TWIdAttribute`：格式和檢查碼驗證
  - `IDHasher`：HMAC-SHA256（hex）存進 `IdentityNumberHash`，用來檢查重複；金鑰 `Security:IdentityHmacKey`
  - `IDEncryptor`：AES-256-CBC，隨機 IV，存成 Base64(IV + 密文)；金鑰 `Security:IdentityAesKey`
- Rate limiting：每個 IP，login 每分鐘 10 次、register 每分鐘 5 次，超過回 429 + `Retry-After`

**未完成**
- 5-4 身分證遮罩：✅ 已完成（`IDMasker`，見二之三）
- 6-2 reCAPTCHA：先跳過。待決定：在 Controller 驗證、`Recaptcha:UseFake` 開關、`Recaptcha:Hostname`
- 步驟 7 測試：TWId／IDHasher／IDEncryptor／JwtHelper 的單元測試、整合測試
- 之後：`Program.cs` 的 NameClaimType／RoleClaimType；Google 登入要拒絕已被 Local 帳號使用的 Email

**Google 登入（2026-12-10 開始，教學模式：開發者自己寫）**
- 2026-12-10 曾一度決定取消（前端 Google 按鈕、補填彈窗、文件都改掉），**2026-12-11 開發者改回要做**；因為還沒 commit，已用 `git restore` 還原，程式與 REQUIREMENTS／ARCHITECTURE 回到原本規格
- 開發者決定：
  - 未補填資料 → 403 用**授權原則**：`DefaultPolicy` 要求 `profile_completed = "True"`；`GET /api/me`、`complete-profile` 用「只需登入」的原則（名稱常數放 `Infrastructure/Security/AuthPolicy`）
  - `complete-profile` 欄位：姓名（預填 Google 名字可改）、手機、身分證、地址、同意條款；成功回傳新 JWT
  - 呼叫 Google（換 token、JWKS）的程式放 `Infrastructure/Google/` 獨立類別（`IHttpClientFactory`）
- Google Cloud：不用綁卡（略過「免費試用」）；redirect URI `http://localhost:5173/auth/google/callback`；Client ID 放 `appsettings.json`、Client Secret 放 User Secrets `Google:ClientSecret`（開發者自行設定，不貼給 Claude）
- 步驟：1 Google Cloud 建立 OAuth 用戶端（開發者操作）→ 2 授權原則（2-1 Program.cs＋AuthPolicies、2-2 MeController 例外）→ 3 Google 設定＋authorize-url（state／nonce／PKCE、IMemoryCache）→ 4 callback（換 token、驗 ID Token、找／建會員）→ 5 complete-profile → 6 前端 → 7 整合測試（假的 Google）
- 進度（2026-12-11）：**步驟 1、2 完成**。步驟 1：同意畫面外部／測試中、測試使用者、3 個非敏感範圍、網頁應用程式用戶端；手寫授權網址測試成功導回 `?code=`。步驟 2：`Infrastructure/Security/AuthPolicy.cs`（常數 `AllowIncompleteProfile`；開發者命名為 `AuthPolicy`，非 `AuthPolicies`）、Program.cs `DefaultPolicy` 要求 `profile_completed = "True"`、MeController 的 `[Authorize]` 移到方法上（GET 寬鬆、PUT 預設）；build 0／0、test 6 過 0 失敗
- 步驟 3 完成（2026-12-11）：`appsettings.json` 加 `Google:ClientId`／`RedirectUri`；`Infrastructure/Google/PkceHelper.cs`（`CreateRandom` 32 bytes Base64Url、`CreateCodeChallenge` SHA256，已與 Python 比對一致）；`Services/GoogleAuthService.CreateAuthorizeUrl()`（快取 key `google-state:{state}`，value `GoogleLoginState(Nonce, CodeVerifier)`，10 分鐘）；`GET /api/auth/google/authorize-url` 回 `{ url }`，套用 `login` 限流；`AddMemoryCache`。實測回 200、網址參數正確。下一步：步驟 4 callback
- 步驟 4 完成程式（2026-12-11，開發者要求由 Claude 寫）：`Infrastructure/Google/GoogleOAuthClient.cs`（單例；具名 HttpClient `Google`，整合測試可換假的處理器；`ExchangeCodeAsync` 換 ID Token、`ValidateIdTokenAsync` 用 `ConfigurationManager` 取 JWKS 驗簽章／iss／aud／exp，再比對 nonce、email_verified）；`GoogleAuthService.LoginWithCodeAsync`（state 取出即刪 → 換 token → 驗證 → 以 sub 找會員；沒有且 Email 已存在 → 409；否則建立 `IsProfileCompleted = false`，名字缺時用 Email @ 前段、截 50 字）；`POST /api/auth/google/callback`（`login` 限流）；`Dtos/Auth/GoogleCallbackRequest`。已測：不存在的 state → 400、缺欄位 → 400。**未測**：真實 Google 完整流程（需開發者用瀏覽器登入；開發者要求需要密鑰的測試先不做）
- 步驟 5 完成程式（2026-12-11，Claude 寫）：`POST /api/auth/complete-profile`（`AllowIncompleteProfile` 原則）；`Dtos/Auth/CompleteProfileRequest`（姓名、手機、身分證 `TWId`、地址、`AgreePrivacy` 必須 true，驗證同註冊）；`AuthService.CompleteProfileAsync`：找不到 404、已補填 409、身分證雜湊重複 409，寫入加密身分證＋雜湊、`PrivacyAgreedAt`、`IsProfileCompleted = true`，回傳新的 JWT。已測：未登入 → 401。**未測**：未補填會員的成功流程與 409（需要 Google 會員，等完整流程或步驟 7 整合測試）
- 步驟 6 前端完成（2026-12-11，Claude 寫；**開發者自己測試**）：`api/auth.ts` 加 `getGoogleAuthorizeUrl`、`googleCallback`、`completeProfile`；auth store 加 `googleLogin`、`completeProfile`（都走 `saveToken`）；`AuthModal` 的 Google 按鈕：取網址 → `sessionStorage.googleReturnTo` 記目前頁 → 導向 Google；新頁 `views/GoogleCallbackView.vue`（路由 `/auth/google/callback`，樣式同付款結果頁；處理 `?error` 取消、缺參數、後端錯誤，成功後導回原頁，只接受 `/` 開頭的站內路徑）；`CompleteProfileModal` 串接 API（規則同註冊，名字帶入 Google 名字，✕ 關閉＝登出），`ModalHost` 改成 `auth.user?.isProfileCompleted === false` 時自動開啟。`npm run build` 通過
- 已決定（2026-12-11）：原則失敗的 403 **維持空 body**（選項 A）；前端看 JWT／`GET /api/me` 的補填狀態主動跳補填彈窗，403 只是防繞過的保險。不加 `UseStatusCodePages`
- **目前狀態（2026-12-11）**：步驟 1–6 完成（2、3 開發者寫；4、5、6 開發者要求 Claude 寫）。**接下來**：
  - 開發者手動測試（後端＋`npm run dev` 都要開）：Google 登入 → 補填彈窗 → 格式錯誤 → 身分證重複 409 → 補填成功 → 登出再登入不再跳彈窗 → Google 按取消 → 用已 Email 註冊的 Gmail 登入顯示 409 → 補填彈窗按 ✕ 登出。只有 Google Cloud「測試使用者」裡的帳號能登入
  - 步驟 7 整合測試：把具名 HttpClient `Google` 換成假的處理器，模擬 token 端點與 JWKS（自己產生 RSA 金鑰簽假的 ID Token）
- 已知限制：同一個 state 幾乎同時送兩次可能都通過快取檢查，但 Google 的 code 只能換一次，第二個會在換 token 時失敗

## 二之一、車輛瀏覽（API 完成並用 curl 測試）

| API | 說明 |
|---|---|
| `GET /api/cars` | ✅ 列表，只顯示 Available；篩選 keyword（「品牌 車型」）、branchId、brand、minPrice／maxPrice（售價）、fuelType、transmission、seats；分頁預設 20、最大 50 |
| `GET /api/cars/{carId}` | ✅ 詳情＋全部圖片（主圖在前），Sold 或不存在 → 404；Reserved、PendingPayment 照常顯示並回傳 status；含分店名稱、地址、電話 |
| `GET /api/brands` | ✅ 字串陣列，只列有 Available 車的品牌，依字母排序；寫在 `CarController`，路由 `[HttpGet("/api/brands")]` |
| `GET /api/branches` | ✅ id、name、address、phone，依 Id 排序，不分頁（`BranchService`、`BranchController`） |

**已決定的規則**
- sort：`newest`（預設，CreatedAt）、`price_asc`、`price_desc`、`mileage_asc`、`year_desc`，最後都加 `ThenByDescending(Id)`；sort 值直接寫字串，不建常數
- fuelType／transmission／sort 用 `AllowedValues` 檢查（要列 `null`），不合法 → 400；價格負數 → 400；minPrice > maxPrice → 400
- 「只顯示 Available」直接寫在 Service 的 Where，不建 `WhereAvailable` 擴充方法
- 篩選一個條件一個 if
- 列表的圖片：主圖優先，沒有主圖拿 Id 最小的，沒有圖片 → null；不回傳 CostPrice
- 詳情的 `Images` 是 `List<CarImageItem>`（url、isPrimary），沒有圖片是空陣列；`CarDetail` 不繼承 `CarListItem`

**未驗證**：測試資料的車全是 Available，「列表排除非 Available」「詳情 Sold → 404、Reserved 回傳 status」要在整合測試補

## 二之二、收藏（API 完成並用 curl 測試）

| API | 說明 |
|---|---|
| `GET /api/me/favorites` | [登入] 我的收藏，排除 Sold，依收藏時間新到舊，不分頁 |
| `PUT /api/me/favorites/{carId}` | [登入] 加入收藏 |
| `DELETE /api/me/favorites/{carId}` | [登入] 移除收藏 |

**已決定的規則**（2026-12-02）
- 車輛不存在或 Sold → 404；Reserved、PendingPayment 可以收藏
- 重複加入 → 409（前端按鈕也會 disable）
- 上限 10 台，超過 → 409；計算數量時**排除 Sold**
- 收藏的車被賣出：不刪資料，GET 清單時過濾 Sold（GET 不做刪除）
- 移除沒收藏的車 → 204（`ExecuteDeleteAsync`，不檢查筆數）
- 上限寫在 `FavoriteService.MaxFavorites`

**未驗證**：測試資料沒有 Sold 的車，「清單排除 Sold」「Sold 不計入上限」「Sold → 404」要在整合測試補

**檔案**：`Controllers/FavoriteController.cs`（`[Authorize]` 加在類別上）、`Services/FavoriteService.cs`、`Dtos/Favorite/FavoriteItem.cs`（`Id` 是車輛 Id）；依功能分 Controller，`/api/me` 個人資料另外放

**開發資料庫**：curl 測試註冊了帳號 `favtest…@example.com`（FavTest），留有 10 筆收藏

## 二之三、個人資料 `/api/me`（API 完成並用 curl 測試，2026-12-03）

**檔案**：`Controllers/MeController.cs`（`[Authorize]` 在類別上）、`Services/MeService.cs`、`Dtos/Me/`、`Infrastructure/Security/IDMasker.cs`

**curl 已驗證**：無 token → 401；GET 回傳遮罩身分證；PUT 成功回傳更新後資料，name／phone／address 會 `Trim()`；欄位空白或過長 → 400

**未驗證**：未補填的 Google 會員 PUT → 403（要等 Google 登入或整合測試）

**已決定（2026-12-03）**：維持現狀，驗證在 `Trim()` 之前執行（`" 0987654321 "` 會因 `MaxLength(10)` 回 400），由前端送出前去空白，後端 `Trim()` 只是保險；註冊不加 `Trim()`

**開發資料庫**：curl 測試註冊了帳號 `metest…@example.com`（Id 3002）

**已決定的規則**（2026-12-03）
- `GET /api/me` 回傳：`id`、`email`、`name`、`phone`、`address`、`identityNumber`（遮罩）、`authProvider`、`isProfileCompleted`；不回傳 createdAt
  - `id` 供前端比對文章／留言的 `authorId`
  - Google 會員未補填時 phone、address、identityNumber 為 null
- 遮罩：先解密，保留前 3 碼與後 3 碼，中間 4 個 `*`（`A12****789`）；寫成 `Infrastructure/Security/IDMasker.Mask(string)`（static，純邏輯，之後補單元測試）
- `PUT /api/me` 只能改 name、phone、address，三個都必填，長度沿用 `RegisterRequest`；Email、身分證不能改；手機格式暫不加檢查
- 未補填（`IsProfileCompleted = false`）時 PUT → 403，補填只走 `complete-profile`；GET 一律可用
- PUT 成功回傳更新後的個人資料（同 GET 的格式）
- 檔案：`Controllers/MeController.cs`、`Services/MeService.cs`、`Dtos/Me/MeProfile.cs`、`Dtos/Me/UpdateMeRequest.cs`

## 二之四、里程碑 2：預約賞車（API 完成並用 curl 測試，2026-12-03）

**檔案**：`Controllers/ReservationController.cs`（`[Authorize]` 在類別上）、`Services/ReservationService.cs`、`Dtos/Reservation/`

**curl 已驗證**：無 token → 401；成功回傳 Id；`+08:00` 正確轉成 UTC；重複 Pending → 409；過去時間、超過 60 天 → 400；缺 reservationDate、carId 為 0 → 400；車輛不存在 → 404；清單回傳 carStatus、分店地址

**未驗證**：Sold → 404、Reserved／PendingPayment → 409（測試資料沒有這些狀態的車，要在整合測試補）

**開發資料庫**：curl 測試帳號 metest（Id 3002）對車輛 15 有一筆 Pending 預約

順序：預約 → 議價 → 賣車申請（multipart，用 `IFileStorage`）

**已決定的規則**（2026-12-03）
- 只有 `Available` 可預約；`PendingPayment`、`Reserved` → 409「此車輛目前無法預約」；Sold 或不存在 → 404
- 預約時間：至少 1 小時後、最遠 60 天內；不檢查營業時間
- Request 時間欄位用 `DateTimeOffset`（前端送 ISO＋時區），後端轉 UTC 儲存；輸出照例 `SpecifyKind(..., Utc)`
- 同一會員對同一台車已有 Pending 預約 → 409（先 `AnyAsync` 檢查）
- `POST /api/reservations` 回傳新的 Id（同論壇發文）
- `GET /api/me/reservations`：id、reservationDate、status、createdAt、carId、品牌、車型、年份、carStatus（查詢時 JOIN 取車輛目前狀態，不另存、不排程）、主圖、分店名稱、地址；Sold 的車照樣列出；依 CreatedAt 新到舊；不分頁
- `ReservationController` 放兩支：`POST /api/reservations`、`[HttpGet("/api/me/reservations")]`（絕對路由）
- 「未補填 → 403」全域檢查延後到做 Google 登入時（進行中，用授權原則）
- **不檢查時段重疊**：不同會員預約同一台車、同一時間都會成功，第一版由後台人工處理（預約定位是「申請、審核中」）
  - 之後做後台時再考慮：加入「已確認」狀態（改 `CK_Reservations_Status`，不需重新 scaffold，因為 scaffold 不讀 CHECK 約束）、改成固定時段（要改 REQUIREMENTS #10）、查詢已占用時段的 API、前端反灰；後端只和「已確認」的預約比對
- 時間範圍寫成常數 `ReservationService.MinHoursAhead`、`MaxDaysAhead`

## 二之五、里程碑 2：議價（API 完成並用 curl 測試，2026-12-03）

| API | 說明 |
|---|---|
| `POST /api/offers` | [登入] 出價，回傳 Id |
| `GET /api/me/offers` | [登入] 我的議價 |

**已決定的規則**
- 與預約相同：只有 `Available` 可議價，其他 → 409；Sold 或不存在 → 404；同一會員同一台車已有 Pending → 409
- 出價 > 0（DTO `[Range(1, int.MaxValue)]`）、且 < 售價（Service 檢查，等於售價也擋）→ 400
- 第一版不做修改出價（不做 PUT，`UpdatedAt` 不使用）
- 清單：Sold 照樣列出、帶 `CarStatus` 與目前售價 `SellingPrice`（讓會員比較出價）；依 CreatedAt 新到舊；不分頁
- 檔案：`Controllers/OfferController.cs`、`Services/OfferService.cs`、`Dtos/Offer/`

**curl 已驗證**：無 token → 401；等於售價 → 400；出價 0 → 400；成功回傳 Id；重複 → 409；車輛不存在 → 404；清單含 sellingPrice、carStatus

**未驗證**：Sold → 404、Reserved／PendingPayment → 409（整合測試補）

**索引檢查**（2026-12-03）
- 重複檢查 `AnyAsync(UserId, CarId, Status == Pending)` 對應篩選唯一索引 `UX_Offers_UserId_CarId_Pending`／`UX_Reservations_UserId_CarId_Pending`。常數是 `const`，EF 產生字面值 `N'Pending'`（已從 log 確認），SQL Server 才能使用篩選索引；若改成變數會變成參數，篩選索引可能用不到
- 清單 `Where(UserId)` 走 `IX_*_UserId`；JOIN Cars／Branches 走主鍵；主圖子查詢走 `IX_CarImages_CarId`
- 未加的索引（資料量小，暫不加；改 schema 需開發者同意）：`Cars.Status`（車輛列表）、`CarPosts.CreatedAt`（文章列表排序）

## 二之六、里程碑 2：賣車申請（API 完成並用 curl 測試，2026-12-03）

| API | 說明 |
|---|---|
| `POST /api/trade-ins` | [登入] `multipart/form-data`：brand、model、productionYear、mileage、expectedPrice、images（可重複，1～10 張），回傳 Id |
| `GET /api/me/trade-ins` | [登入] 我的賣車申請，含圖片網址陣列 `images`（依 Id 排序）；依 CreatedAt 新到舊；不分頁 |

**已決定的規則**
- 圖片存放同論壇：`IFileStorage` → `wwwroot/uploads/{yyyy}/{MM}/{guid}.ext`，**公開**（有網址就看得到，GUID 難猜；第一版接受，換雲端儲存時再改私有）
- 圖片檢查抽成共用的 `Infrastructure/Storage/ImageValidator.ValidateAsync`（只檢查不存檔，回傳副檔名）；`PostService.UploadImageAsync` 改用它（重構前後論壇上傳 8 個情境 curl 結果完全相同）
- 流程：先檢查全部圖片 → 全部通過才存檔 → 申請與 `TradeInImages` 一次 `SaveChangesAsync`；格式錯誤不會留下檔案；存檔途中 IO 失敗留下的檔案第一版不清理（同論壇）
- `[RequestSizeLimit(55MB)]` 只加在這支 API（預設約 28.6MB 不夠 10 × 5MB）
- 欄位：Brand／Model 必填最多 50 字；ProductionYear 1950～今年（Service 檢查，常數 `MinProductionYear`）；Mileage ≥ 0；ExpectedPrice ≥ 1；數字欄位用 `int?` + `[Required]`（沒傳 → 400，不會變成 0）
- 錯誤格式用一般 Problem Details（不是 CKEditor 格式），Controller 不寫 try/catch
- **第一版不加速率限制**（2026-12-03 決定）：需登入、可追查帳號；正式上線或硬碟用量異常時再考慮「每會員每小時 N 次」或「審核中最多 N 筆」

**curl 已驗證**：無 token → 401；2 張成功（硬碟多 2 個檔）；0 張、11 張 → 400；年份 1900、明年 → 400；缺數字欄位 → 400；里程 0 → 成功；2 張正常＋1 張假圖 → 400 且**硬碟沒有多任何檔案**；6 張 4.9MB（約 29MB）→ 成功；單張超過 5MB → 400；清單含圖片陣列

**開發資料庫／硬碟**：metest 有 3 筆賣車申請；`wwwroot/uploads/` 有 curl 測試上傳的檔案（不進 git，可手動刪除）

## 三、里程碑 4：論壇（API 全部完成並測試）

| API | 說明 |
|---|---|
| `POST /api/posts` | [登入] 發文，回傳 Id |
| `GET /api/posts` | 列表，分頁＋篩選（keyword、carId、category），pageSize 最大 50；keyword 比對標題或「品牌 車型」，最多 50 字 |
| `GET /api/posts/{postId}` | 詳情＋兩層留言，找不到回 404 |
| `PUT /api/posts/{postId}` | [登入] 編輯，本人才可以，否則 403 |
| `DELETE /api/posts/{postId}` | [登入] 刪除，連同所有留言 |
| `POST /api/posts/{postId}/comments` | [登入] 留言或回覆 |
| `PUT /api/posts/{postId}/comments/{commentId}` | [登入] 編輯留言，只能改內容 |
| `DELETE /api/posts/{postId}/comments/{commentId}` | [登入] 刪除留言，連同回覆 |
| `POST /api/posts/images` | [登入] CKEditor 上傳圖片 |

**已決定的規則**
- 文章內容是 CKEditor 的 HTML，後端用 `HtmlSanitizer` 過濾（`PostService.Sanitize`），`<img>` 只允許 `/uploads/` 開頭；過濾後沒有文字也沒有圖片 → 400
- 標題 50 字、內文 20000 字（含標籤）、留言 1000 字（純文字，不過濾）
- 車輛可為空；指定的車輛不存在時，直接把 CarId 設成 null
- 作者名稱顯示完整姓名（不遮罩）
- 留言只有兩層：回覆一則回覆時，`ParentId` 存成第一層留言的 Id
- 詳情的留言：平的查出來（從舊到新），在記憶體依 `ParentId` 分組；第一版不分頁
- 編輯沿用 `CreatePostRequest`；編輯留言用 `UpdateCommentRequest`（只有 Content）
- 刪除是真的刪除；不記錄編輯時間（資料庫不加欄位）
- 圖片：`IFileStorage` / `LocalFileStorage` 存到 `wwwroot/uploads/{yyyy}/{MM}/{guid}.ext`；jpg／jpeg／png／webp、5 MB、檢查 Magic Number
- 圖片上傳的回應照 CKEditor 格式：成功 `{ url }`，失敗 `{ error: { message } }`；欄位名稱固定叫 `upload`
- 第一版**不清理**圖片（刪文、編輯、上傳後沒發文都不刪），之後再寫背景工作處理

**前端要注意**
- 留言用 `{{ }}` 顯示，加上 `white-space: pre-wrap`，**不可以用 v-html**；文章用 `v-html`
- CKEditor 設定 `simpleUpload: { uploadUrl: '/api/posts/images', headers: { Authorization: 'Bearer ' + token } }`
- 留言成功後重新呼叫 GET 詳情

## 四、共通做法

- **錯誤處理**：Service 丟自訂例外，由全域的 `Infrastructure/ErrorHandling/AppExceptionHandler` 轉成 Problem Details，Controller 不寫 try/catch
  - 2026-11-27 已統一：Service 不再用「回傳 null」表示錯誤，回傳型別不加 `?`；Controller 不判斷 null、不用 `Problem(...)`
  - `NotFoundException` 404、`BadRequestException` 400、`ConflictException` 409、`ForbiddenException` 403、`UnauthorizedException` 401
  - 例外：圖片上傳在 Controller 自己 catch，回 CKEditor 的格式
- **時間**：資料庫讀出的 DateTime 沒有時區，每個輸出 DateTime 的投影都要寫 `DateTime.SpecifyKind(x, DateTimeKind.Utc)`，JSON 才會有 `Z`
- 查詢用 `Select` 投影（不用 `Include`），唯讀查詢加 `AsNoTracking()`；要修改或刪除的查詢不加
- 路由參數名稱要和方法參數一致（`{postId}` ↔ `int postId`）
- 先 404 再 403，分成兩個 if

## 五、待辦

- **清除開發資料庫的測試資料**：測試帳號 `e2e-test@example.com`（預約、議價、賣車申請各 1 筆）與 `uploads/2026/12/` 下的 1×1 測試圖片
- 前端待手動測：註冊成功與 409（Email 重複）；登入後的留言回覆／編輯／刪除已由自動測試確認
- 前端預覽稿已清除（2026-12-11）：刪除 `usePreview.ts`、`PreviewBar.vue`、`vite.standalone.config.ts`、`build:preview` 指令與 `vite-plugin-singlefile`、假的 reCAPTCHA 勾選框 `RecaptchaMock.vue`、只給假資料用的型別（Branch、Car、Member…）與 `carTitle`／`primaryImage`／`depositOf`；`src/mock/` 只剩訂單假資料（`OrdersView`、`PaymentResultView` 使用，綠界完成後刪除）；前端 README 改成目前狀態
- `Program.cs` 被刪掉的兩段註解（DbContext、JwtBearer「延後讀取設定，整合測試的覆寫才會生效」）建議加回來
- **安全標頭尚未設定**：REQUIREMENTS／ARCHITECTURE 要求 CSP；上傳的圖片只檢查開頭位元組，建議一併加 `X-Content-Type-Options: nosniff`（待討論）
- **手機格式（REQUIREMENTS 第 9 節 #29）**：只存數字、10 碼、`09` 開頭；收到連字號或空白先移除再驗證。註冊與 `PUT /api/me` 都要改（里程碑 2 告一段落後處理）
- 里程碑 1 的未完成項目（見第二節）：Google 登入（程式完成，待手動測與整合測試）、reCAPTCHA（前端假的勾選框已移除，做的時候要重新加元件）、測試（含 IDMasker 單元測試）
- **推上 GitHub 前的隱私檢查（2026-12-11）**：掃描要推的檔案與全部 13 個 commit 歷史，沒有密鑰、連線字串、token、真實個資；Google Client ID 在 `appsettings.json` 是公開資訊。repo 是 **public**，commit 作者 Email 是開發者的個人 Gmail（網頁不顯示，但 API 或 commit 網址加 `.patch` 看得到）；建議之後改用 GitHub noreply 信箱（開發者決定中）。`CarShop.Tests` 的 `TestJwtKey` 是測試專用，開發者需自行確認正式 `Jwt:Key` 不同
- `.gitignore` 已補（2026-12-11）：`.env.*`、`*.pem`、`*.key`；原本已排除 `.env`、`*.pfx`、`*.user`、`bin/`、`obj/`、`.vs/`、`node_modules/`、`dist/`、`wwwroot/uploads/`
- **換電腦時要重設的 User Secrets**：`ConnectionStrings:Default`、`ConnectionStrings:Test`、`Jwt:Key`、`Security:IdentityAesKey`、`Security:IdentityHmacKey`、`Google:ClientSecret`。**兩把 Security 金鑰必須備份**，換掉會讓資料庫裡的身分證無法解密、重複檢查失效
- 整合測試要補：車輛瀏覽、收藏中與 Sold／Reserved 有關的情況
- ~~CORS~~ **已設定（2026-12-04）**：`Program.cs` 的 `AddDefaultPolicy`＋`app.UseCors()`（在 `UseAuthentication` 之前）；網址讀 `Cors:AllowedOrigins`（`appsettings.json` 空陣列、`appsettings.Development.json` 是 `http://localhost:5173`，正式環境部署時用環境變數 `Cors__AllowedOrigins__0` 補）；只允許 `Authorization`、`Content-Type` 標頭與 GET／POST／PUT／DELETE；Expose `Retry-After`；不開 `AllowCredentials`（不用 Cookie，不需防 CSRF）。開發時走 Vite proxy 不會用到；curl 已驗證允許／不允許的網址
- **API 文件**：`REQUIREMENTS.md` 第 7 節只有端點清單且部分過時（`/api/cars`、`/api/posts` 沒列 keyword／pageSize；第 9 節 #6「論壇第一版不做刪除」與已完成的 DELETE 不一致）；Swagger（`/swagger`）沒有說明、回應碼、JWT 授權按鈕；request／response／錯誤碼散在本檔各節（待討論）
- 其他里程碑：依 `docs/REQUIREMENTS.md`
