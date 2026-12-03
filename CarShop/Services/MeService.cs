using CarShop.Data;
using CarShop.Data.Constants;
using CarShop.Dtos.Me;
using CarShop.Exceptions;
using CarShop.Infrastructure.Security;
using Microsoft.EntityFrameworkCore;
using System.Net;

namespace CarShop.Services
{
    public class MeService
    {
        private readonly AppDbContext _appDbContext;
        private readonly IDEncryptor _idEncryptor;
        public MeService(AppDbContext appDbContext, IDEncryptor idEncryptor)
        {
            _appDbContext = appDbContext;
            _idEncryptor = idEncryptor;
        }

        public async Task<MeProfile> GetAsync(int userId)
        {
            var profile = await _appDbContext.Users
                .AsNoTracking()
                .Where(u => u.Id == userId)
                .Select(u => new MeProfile
                {
                    Id = u.Id,
                    Email = u.Email,
                    Name = u.Name,
                    Phone = u.Phone,
                    Address = u.Address,
                    IdentityNumber = u.IdentityNumber,
                    AuthProvider = u.AuthProvider,
                    IsProfileCompleted = u.IsProfileCompleted
                })
                .FirstOrDefaultAsync();

            if (profile == null)
            {
                throw new NotFoundException("找不到會員資料");
            }

            if (profile.IdentityNumber != null)
            {
                profile.IdentityNumber = IDMasker.Mask(_idEncryptor.Decrypt(profile.IdentityNumber));
            }

            return profile;
        }

        public async Task<MeProfile> UpdateAsync(int userId, UpdateMeRequest updateMeRequest)
        {
            var user = await _appDbContext.Users.Where(u => u.Id == userId).FirstOrDefaultAsync();

            if(user == null)
            {
                throw new NotFoundException("找不到會員資料");
            }

            // 第三方登入後需要補好個人資料後才能做修改
            if(!user.IsProfileCompleted)
            {
                throw new ForbiddenException("請先完成補填資料");
            }

            //會員資料僅限修改名稱、電話、地址
            user.Name = updateMeRequest.Name.Trim();
            user.Phone = updateMeRequest.Phone.Trim();
            user.Address = updateMeRequest.Address.Trim();

            await _appDbContext.SaveChangesAsync();

            // 重新查一次
            return await GetAsync(userId);
        }
    }
}
