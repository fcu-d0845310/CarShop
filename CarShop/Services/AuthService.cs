using CarShop.Data;
using CarShop.Data.Constants;
using CarShop.Data.Entities;
using CarShop.Dtos.Auth;
using CarShop.Exceptions;
using CarShop.Infrastructure.Security;
using Microsoft.EntityFrameworkCore;

namespace CarShop.Services
{
    public class AuthService
    {
        private readonly AppDbContext _appDbContext;
        private readonly JwtHelper _jwtHelper;
        private readonly IDHasher _identityHasher;
        private readonly IDEncryptor _idEncryptor;
        public AuthService(AppDbContext appDbContext, JwtHelper jwtHelper, IDHasher identityHasher, IDEncryptor idEncryptor)
        {
            _appDbContext = appDbContext;
            _jwtHelper = jwtHelper;
            _identityHasher = identityHasher;
            _idEncryptor = idEncryptor;
        }

        public async Task<TokenResult> RegisterAsync(RegisterRequest registerRequest)
        {
            if(await _appDbContext.Users.AnyAsync(u => u.Email == registerRequest.Email))
            {
                throw new ConflictException("Email已被註冊過");
            }

            string identityNumberHash = _identityHasher.Hash(registerRequest.IdentityNumber);
            if (await _appDbContext.Users.AnyAsync(u => u.IdentityNumberHash == identityNumberHash))
            {
                throw new ConflictException("身分證已被註冊過");
            }

            string passWordHash = BCrypt.Net.BCrypt.HashPassword(registerRequest.Password, 12);

            User user = new User()
            {
                Name = registerRequest.Name,
                RoleId = RoleIds.Customer,
                AuthProvider = AuthProvider.Local,
                Email = registerRequest.Email,
                Password = passWordHash,
                Address = registerRequest.Address,
                Phone = registerRequest.Phone,
                IsProfileCompleted = true,
                PrivacyAgreedAt = DateTime.UtcNow,
                IdentityNumber = _idEncryptor.Encrypt(registerRequest.IdentityNumber),
                IdentityNumberHash = identityNumberHash
            };

             _appDbContext.Users.Add(user);
            await _appDbContext.SaveChangesAsync();

            return _jwtHelper.GenerateToken(user.Id, user.RoleId, user.IsProfileCompleted);
        }

        
        public async Task<TokenResult> LoginAsync(LoginRequest loginRequest)
        {
            User? user = await _appDbContext.Users.Where(u => u.Email == loginRequest.Email && u.AuthProvider == AuthProvider.Local).FirstOrDefaultAsync();

            // 不分「帳號不存在」和「密碼錯誤」，避免透露帳號是否存在
            if (user == null || user.Password is null || !BCrypt.Net.BCrypt.Verify(loginRequest.Password, user.Password))
            {
                throw new UnauthorizedException("Email 或密碼錯誤");
            }

            user.LastLoginAt = DateTime.UtcNow;
            await _appDbContext.SaveChangesAsync();

            return _jwtHelper.GenerateToken(user.Id, user.RoleId, user.IsProfileCompleted);
        }

        // Google 會員補填資料，完成後換發 JWT
        public async Task<TokenResult> CompleteProfileAsync(int userId, CompleteProfileRequest request)
        {
            User? user = await _appDbContext.Users.FirstOrDefaultAsync(u => u.Id == userId);
            if (user == null)
            {
                throw new NotFoundException("找不到會員資料");
            }

            if (user.IsProfileCompleted)
            {
                throw new ConflictException("已完成補填資料");
            }

            string identityNumberHash = _identityHasher.Hash(request.IdentityNumber);
            if (await _appDbContext.Users.AnyAsync(u => u.IdentityNumberHash == identityNumberHash))
            {
                throw new ConflictException("身分證已被註冊過");
            }

            user.Name = request.Name.Trim();
            user.Phone = request.Phone.Trim();
            user.Address = request.Address.Trim();
            user.IdentityNumber = _idEncryptor.Encrypt(request.IdentityNumber);
            user.IdentityNumberHash = identityNumberHash;
            user.PrivacyAgreedAt = DateTime.UtcNow;
            user.IsProfileCompleted = true;

            await _appDbContext.SaveChangesAsync();

            return _jwtHelper.GenerateToken(user.Id, user.RoleId, user.IsProfileCompleted);
        }
    }
}
