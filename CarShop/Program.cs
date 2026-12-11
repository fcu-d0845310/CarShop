using CarShop.Data;
using CarShop.Infrastructure.ErrorHandling;
using CarShop.Infrastructure.Google;
using CarShop.Infrastructure.Security;
using CarShop.Infrastructure.Storage;
using CarShop.Services;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using System.Text;
using System.Threading.RateLimiting;

var builder = WebApplication.CreateBuilder(args);

// ---------- 服務註冊（DI） ----------

builder.Services.AddControllers();

// 錯誤回應統一為 RFC 9457 Problem Details
builder.Services.AddProblemDetails();
builder.Services.AddExceptionHandler<AppExceptionHandler>();

// 產生 OpenAPI 文件（/openapi/v1.json）
builder.Services.AddOpenApi();

// DbContext：連線字串在建立 DbContext 時才讀取
builder.Services.AddDbContext<AppDbContext>((sp, options) =>
    options.UseSqlServer(
        sp.GetRequiredService<IConfiguration>().GetConnectionString("Default")
        ?? throw new InvalidOperationException("缺少連線字串 ConnectionStrings:Default")));

builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer();

// JwtBearer 的驗證參數從設定檔的 "Jwt" 區段讀取（Key 放在 User Secrets）
builder.Services.AddOptions<JwtBearerOptions>(JwtBearerDefaults.AuthenticationScheme)
    .Configure<IConfiguration>((options, configuration) =>
    {
        var key = configuration["Jwt:Key"]
            ?? throw new InvalidOperationException("缺少設定 Jwt:Key");

        options.MapInboundClaims = false; // 保留 sub、role 等原始 claim名
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidIssuer = configuration["Jwt:Issuer"],
            ValidateAudience = true,
            ValidAudience = configuration["Jwt:Audience"],
            ValidateLifetime = true,
            ClockSkew = TimeSpan.FromSeconds(30),
            ValidateIssuerSigningKey = true,
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(key)),
            ValidAlgorithms = [SecurityAlgorithms.HmacSha256],
        };
    });

builder.Services.AddAuthorization(options =>
{
    //要有補填完使用者資料才能通過
    options.DefaultPolicy = new AuthorizationPolicyBuilder()
    .RequireAuthenticatedUser() 
    .RequireClaim("profile_completed","True")
    .Build();

    //不須補填使用者資料
    options.AddPolicy(AuthPolicy.AllowIncompleteProfile, policy => policy.RequireAuthenticatedUser());
});

// JwtHelper 沒有保存每次請求不同的狀態，整個應用程式共用一個即可
builder.Services.AddSingleton<JwtHelper>();
builder.Services.AddSingleton<IDHasher>();
builder.Services.AddSingleton<IDEncryptor>();
builder.Services.AddSingleton<IFileStorage, LocalFileStorage>();
// Google 登入流程暫存 state
builder.Services.AddMemoryCache();
// Google token 端點與公開金鑰
builder.Services.AddHttpClient(GoogleOAuthClient.HttpClientName);
builder.Services.AddSingleton<GoogleOAuthClient>();
//註冊service
builder.Services.AddScoped<AuthService>();
builder.Services.AddScoped<GoogleAuthService>();
builder.Services.AddScoped<PostService>();
builder.Services.AddScoped<CarService>();
builder.Services.AddScoped<BranchService>();
builder.Services.AddScoped<FavoriteService>();
builder.Services.AddScoped<MeService>();
builder.Services.AddScoped<ReservationService>();
builder.Services.AddScoped<OfferService>();
builder.Services.AddScoped<TradeInService>();

// CORS：只允許設定檔列出的前端網址（appsettings.json 是空陣列，各環境自己補）
// 開發時前端走 Vite proxy，瀏覽器視為同源，不會用到；前後端部署在不同網域時才會用到
var corsOrigins = builder.Configuration.GetSection("Cors:AllowedOrigins").Get<string[]>() ?? [];
builder.Services.AddCors(options =>
{
    options.AddDefaultPolicy(policy => policy
        .WithOrigins(corsOrigins)
        .WithHeaders("Authorization", "Content-Type")   // JWT 與 JSON
        .WithMethods("GET", "POST", "PUT", "DELETE")
        .WithExposedHeaders("Retry-After"));             // 429 時前端要讀得到幾秒後再試
    // 不呼叫 AllowCredentials：不使用 Cookie，也就不需要防 CSRF
});

//RateLimit
builder.Services.AddRateLimiter(options =>
{
    options.RejectionStatusCode = StatusCodes.Status429TooManyRequests;

    //"login"：每個 IP 每分鐘 10 次
    options.AddPolicy("login", httpContext =>
        RateLimitPartition.GetFixedWindowLimiter(
            httpContext.Connection.RemoteIpAddress?.ToString() ?? "unknown",   // 依 IP 分開計算
            _ => new FixedWindowRateLimiterOptions
            {
                PermitLimit = 10,
                Window = TimeSpan.FromMinutes(1)
            }));

    // "register"，每分鐘 5 次
    options.AddPolicy("register", httpContext =>
        RateLimitPartition.GetFixedWindowLimiter(
            httpContext.Connection.RemoteIpAddress?.ToString() ?? "unknown", 
            _ => new FixedWindowRateLimiterOptions
            {
                PermitLimit = 5,
                Window = TimeSpan.FromMinutes(1)
            }));
    // 超過時加上 Retry-After 標頭（告訴前端幾秒後可以再試）
    options.OnRejected = (context, cancellationToken) =>
    {
        if (context.Lease.TryGetMetadata(MetadataName.RetryAfter, out var retryAfter))
        {
            context.HttpContext.Response.Headers.RetryAfter =
                ((int)retryAfter.TotalSeconds).ToString();
        }
        return ValueTask.CompletedTask;
    };
});
var app = builder.Build();

// ----------middleware----------

// 自訂例外 → 對應狀態碼；其他未處理的例外500 Problem Details
app.UseExceptionHandler();

// 沒有內容的錯誤狀態碼（404、401…）→ Problem Details
app.UseStatusCodePages();

app.UseHttpsRedirection();

// 提供 wwwroot 的檔案，例如 /images/seed/car-1-1.png
app.UseStaticFiles();

// 必須在 UseAuthentication 之前：瀏覽器的預檢請求（OPTIONS）不會帶 token
app.UseCors();

app.UseAuthentication();
app.UseAuthorization();
app.UseRateLimiter();
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.UseSwaggerUI(options =>
        options.SwaggerEndpoint("/openapi/v1.json", "CarShop API v1"));
}

app.MapControllers();

app.Run();
