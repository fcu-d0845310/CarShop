# CarShop 開發進度（給 Claude 接手用）

> 最後更新：2026-12-02
> 換電腦或使用網頁版 Claude 時，先讀這份檔案，再讀 `CLAUDE.md`、`docs/REQUIREMENTS.md`、`docs/ARCHITECTURE.md`。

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
- 5-4 身分證遮罩：等寫 `/api/me` 時再做
- 6-2 reCAPTCHA：先跳過。待決定：在 Controller 驗證、`Recaptcha:UseFake` 開關、`Recaptcha:Hostname`
- 步驟 7 測試：TWId／IDHasher／IDEncryptor／JwtHelper 的單元測試、整合測試
- 之後：`Program.cs` 的 NameClaimType／RoleClaimType；Google 登入要拒絕已被 Local 帳號使用的 Email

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

- `Program.cs` 被刪掉的兩段註解（DbContext、JwtBearer「延後讀取設定，整合測試的覆寫才會生效」）建議加回來
- 里程碑 1 的未完成項目（見第二節）：Google 登入、`/api/me` 個人資料（含身分證遮罩）、reCAPTCHA、測試
- 整合測試要補：車輛瀏覽、收藏中與 Sold／Reserved 有關的情況
- 其他里程碑：依 `docs/REQUIREMENTS.md`
