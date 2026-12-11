using CarShop.Data;
using CarShop.Data.Constants;
using CarShop.Data.Entities;
using CarShop.Dtos.Auth;
using CarShop.Exceptions;
using CarShop.Infrastructure.Google;
using CarShop.Infrastructure.Security;
using Microsoft.AspNetCore.WebUtilities;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;

namespace CarShop.Services
{
    public record GoogleLoginState(string Nonce, string CodeVerifier);
    public class GoogleAuthService
    {
        private const string AuthorizeEndpoint = "https://accounts.google.com/o/oauth2/v2/auth";

        private const int NameMaxLength = 50;

        private readonly IConfiguration _config;
        private readonly IMemoryCache _cache;
        private readonly AppDbContext _appDbContext;
        private readonly JwtHelper _jwtHelper;
        private readonly GoogleOAuthClient _googleOAuthClient;

        public GoogleAuthService(IConfiguration configuration, IMemoryCache cache, AppDbContext appDbContext, JwtHelper jwtHelper, GoogleOAuthClient googleOAuthClient)
        {
            _config = configuration;
            _cache = cache;
            _appDbContext = appDbContext;
            _jwtHelper = jwtHelper;
            _googleOAuthClient = googleOAuthClient;
        }
        public string CreateAuthorizeUrl()
        {
            var clientId = _config.GetValue<string>("Google:ClientId")
                ?? throw new InvalidOperationException("缺少設定 Google:ClientId");
            var redirectUri = _config.GetValue<string>("Google:RedirectUri")
                ?? throw new InvalidOperationException("缺少設定 Google:RedirectUri");

            string state = PkceHelper.CreateRandom();
            string nonce = PkceHelper.CreateRandom();
            string codeVerifier = PkceHelper.CreateRandom();
            string codeChallenge = PkceHelper.CreateCodeChallenge(codeVerifier);
            // 快取：key = "google-state:" + state，value = nonce + verifier

            // 10 分鐘內有效
            _cache.Set("google-state:" + state, new GoogleLoginState(nonce, codeVerifier), TimeSpan.FromMinutes(10));

            var query = new Dictionary<string, string?>
            {
                ["client_id"] = clientId,
                ["redirect_uri"] = redirectUri,
                ["response_type"] = "code",
                ["scope"] = "openid email profile",
                ["state"] = state,
                ["nonce"] = nonce,
                ["code_challenge"] = codeChallenge,
                ["code_challenge_method"] = "S256",
            };

            return QueryHelpers.AddQueryString(AuthorizeEndpoint, query);
        }

        // 以授權碼完成 Google 登入
        public async Task<TokenResult> LoginWithCodeAsync(GoogleCallbackRequest request)
        {
            // 取出後立即刪除，同一個 state 只能用一次
            string cacheKey = "google-state:" + request.State;
            if (!_cache.TryGetValue(cacheKey, out GoogleLoginState? loginState) || loginState == null)
            {
                throw new BadRequestException("登入逾時或無效，請重新登入");
            }
            _cache.Remove(cacheKey);

            string idToken = await _googleOAuthClient.ExchangeCodeAsync(request.Code, loginState.CodeVerifier);
            GoogleUserInfo googleUser = await _googleOAuthClient.ValidateIdTokenAsync(idToken, loginState.Nonce);

            User? user = await _appDbContext.Users
                .FirstOrDefaultAsync(u => u.AuthProvider == AuthProvider.Google && u.ProviderId == googleUser.Sub);

            if (user == null)
            {
                // 同 Email 已有密碼帳號：不自動合併
                if (await _appDbContext.Users.AnyAsync(u => u.Email == googleUser.Email))
                {
                    throw new ConflictException("此 Email 已註冊，請使用 Email 與密碼登入");
                }

                user = new User()
                {
                    Email = googleUser.Email,
                    Name = ToUserName(googleUser),
                    RoleId = RoleIds.Customer,
                    AuthProvider = AuthProvider.Google,
                    ProviderId = googleUser.Sub,
                    IsProfileCompleted = false,
                };
                _appDbContext.Users.Add(user);
            }

            user.LastLoginAt = DateTime.UtcNow;
            await _appDbContext.SaveChangesAsync();

            return _jwtHelper.GenerateToken(user.Id, user.RoleId, user.IsProfileCompleted);
        }

        // Google 沒給名字時用 Email @ 前段，並限制長度
        private static string ToUserName(GoogleUserInfo googleUser)
        {
            string name = string.IsNullOrWhiteSpace(googleUser.Name)
                ? googleUser.Email.Split('@')[0]
                : googleUser.Name.Trim();
            return name.Length > NameMaxLength ? name[..NameMaxLength] : name;
        }
    }
}
