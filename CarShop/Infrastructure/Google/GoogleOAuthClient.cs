using CarShop.Exceptions;
using Microsoft.IdentityModel.JsonWebTokens;
using Microsoft.IdentityModel.Protocols;
using Microsoft.IdentityModel.Protocols.OpenIdConnect;
using Microsoft.IdentityModel.Tokens;
using System.Text.Json.Serialization;

namespace CarShop.Infrastructure.Google
{
    // ID Token 驗證後取出的使用者資料
    public record GoogleUserInfo(string Sub, string Email, string? Name);

    // 呼叫 Google 的 token 端點與驗證 ID Token
    public class GoogleOAuthClient
    {
        public const string HttpClientName = "Google";

        private const string TokenEndpoint = "https://oauth2.googleapis.com/token";
        private const string MetadataAddress = "https://accounts.google.com/.well-known/openid-configuration";
        private static readonly string[] ValidIssuers = ["https://accounts.google.com", "accounts.google.com"];

        private readonly IHttpClientFactory _httpClientFactory;
        private readonly IConfiguration _configuration;
        // 快取 Google 公開金鑰（JWKS），定期自動更新
        private readonly ConfigurationManager<OpenIdConnectConfiguration> _configurationManager;

        public GoogleOAuthClient(IHttpClientFactory httpClientFactory, IConfiguration configuration)
        {
            _httpClientFactory = httpClientFactory;
            _configuration = configuration;
            _configurationManager = new ConfigurationManager<OpenIdConnectConfiguration>(
                MetadataAddress,
                new OpenIdConnectConfigurationRetriever(),
                new HttpDocumentRetriever(httpClientFactory.CreateClient(HttpClientName)));
        }

        // 以授權碼向 Google 換取 ID Token
        public async Task<string> ExchangeCodeAsync(string code, string codeVerifier)
        {
            var clientId = GetRequiredSetting("Google:ClientId");
            var clientSecret = GetRequiredSetting("Google:ClientSecret");
            var redirectUri = GetRequiredSetting("Google:RedirectUri");

            var form = new FormUrlEncodedContent(new Dictionary<string, string>
            {
                ["grant_type"] = "authorization_code",
                ["code"] = code,
                ["client_id"] = clientId,
                ["client_secret"] = clientSecret,
                ["redirect_uri"] = redirectUri,
                ["code_verifier"] = codeVerifier,
            });

            var client = _httpClientFactory.CreateClient(HttpClientName);
            using var response = await client.PostAsync(TokenEndpoint, form);

            // 授權碼過期、已使用或 verifier 不符
            if (!response.IsSuccessStatusCode)
            {
                throw new BadRequestException("Google 登入失敗，請重新登入");
            }

            var token = await response.Content.ReadFromJsonAsync<GoogleTokenResponse>();
            if (string.IsNullOrEmpty(token?.IdToken))
            {
                throw new BadRequestException("Google 登入失敗，請重新登入");
            }

            return token.IdToken;
        }

        // 驗證 ID Token 並取出使用者資料
        public async Task<GoogleUserInfo> ValidateIdTokenAsync(string idToken, string expectedNonce)
        {
            var clientId = GetRequiredSetting("Google:ClientId");
            var config = await _configurationManager.GetConfigurationAsync(CancellationToken.None);

            var parameters = new TokenValidationParameters
            {
                ValidIssuers = ValidIssuers,
                ValidAudience = clientId,
                IssuerSigningKeys = config.SigningKeys,
                ValidateIssuer = true,
                ValidateAudience = true,
                ValidateLifetime = true,
                ValidateIssuerSigningKey = true,
                ClockSkew = TimeSpan.FromMinutes(1),
            };

            var result = await new JsonWebTokenHandler().ValidateTokenAsync(idToken, parameters);
            if (!result.IsValid)
            {
                throw new BadRequestException("Google 登入驗證失敗，請重新登入");
            }

            string? nonce = GetClaim(result, "nonce");
            string? sub = GetClaim(result, "sub");
            string? email = GetClaim(result, "email");
            bool emailVerified = string.Equals(GetClaim(result, "email_verified"), "true", StringComparison.OrdinalIgnoreCase);

            if (nonce != expectedNonce || string.IsNullOrEmpty(sub) || string.IsNullOrEmpty(email) || !emailVerified)
            {
                throw new BadRequestException("Google 登入驗證失敗，請重新登入");
            }

            return new GoogleUserInfo(sub, email, GetClaim(result, "name"));
        }

        private static string? GetClaim(TokenValidationResult result, string type)
        {
            return result.Claims.TryGetValue(type, out var value) ? value?.ToString() : null;
        }

        private string GetRequiredSetting(string key)
        {
            return _configuration.GetValue<string>(key)
                ?? throw new InvalidOperationException($"缺少設定 {key}");
        }

        private record GoogleTokenResponse([property: JsonPropertyName("id_token")] string? IdToken);
    }
}
