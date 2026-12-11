using CarShop.Dtos.Auth;
using CarShop.Exceptions;
using CarShop.Infrastructure.Security;
using CarShop.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;


namespace CarShop.Controllers
{
    [Route("api/auth")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly AuthService _authService;
        private readonly GoogleAuthService _googleAuthService;
        public AuthController(AuthService authService, GoogleAuthService googleAuthService)
        {
            _authService = authService;
            _googleAuthService = googleAuthService;
        }

        [HttpPost("register")]
        [EnableRateLimiting("register")]
        public async Task<IActionResult> Register([FromBody] RegisterRequest registerRequest)
        {
            TokenResult res = await _authService.RegisterAsync(registerRequest);
            return Ok(res);
        }

        [HttpPost("login")]
        [EnableRateLimiting("login")]
        public async Task<IActionResult> Login([FromBody] LoginRequest loginRequest)
        {
            TokenResult res = await _authService.LoginAsync(loginRequest);
            return Ok(res);
        }

        // 產生 Google 登入網址
        [HttpGet("google/authorize-url")]
        [EnableRateLimiting("login")]
        public IActionResult GetGoogleAuthorizeUrl()
        {
            string url = _googleAuthService.CreateAuthorizeUrl();
            return Ok(new GoogleAuthorizeUrlResponse(url));
        }

        // 以授權碼完成 Google 登入
        [HttpPost("google/callback")]
        [EnableRateLimiting("login")]
        public async Task<IActionResult> GoogleCallback([FromBody] GoogleCallbackRequest request)
        {
            TokenResult res = await _googleAuthService.LoginWithCodeAsync(request);
            return Ok(res);
        }

        // Google 會員補填資料，回傳新的 JWT
        [HttpPost("complete-profile")]
        [Authorize(Policy = AuthPolicy.AllowIncompleteProfile)]
        public async Task<IActionResult> CompleteProfile([FromBody] CompleteProfileRequest request)
        {
            int userId = int.Parse(User.FindFirst("sub")!.Value);
            TokenResult res = await _authService.CompleteProfileAsync(userId, request);
            return Ok(res);
        }
    }
}
