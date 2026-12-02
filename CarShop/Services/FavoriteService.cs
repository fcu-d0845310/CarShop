using CarShop.Data;
using CarShop.Data.Constants;
using CarShop.Data.Entities;
using CarShop.Dtos.Favorite;
using CarShop.Exceptions;
using Microsoft.EntityFrameworkCore;

namespace CarShop.Services
{
    public class FavoriteService
    {
        private const int MaxFavorites = 10;   // 每位會員最多收藏 10 台（不含已售出）

        private readonly AppDbContext _appDbContext;

        public FavoriteService(AppDbContext appDbContext)
        {
             _appDbContext = appDbContext;
        }

        public async Task<List<FavoriteItem>> GetListAsync(int userId)
        {
            return await _appDbContext.UserFavorites
                .AsNoTracking()
                .Where(f => f.UserId == userId && f.Car.Status != CarStatus.Sold)   // 已售出的不顯示
                .OrderByDescending(f => f.CreatedAt)
                .ThenByDescending(f => f.CarId)
                .Select(f => new FavoriteItem
                {
                    Id = f.CarId,
                    Brand = f.Car.Brand,
                    Model = f.Car.Model,
                    ProductionYear = f.Car.ProductionYear,
                    Mileage = f.Car.Mileage,
                    SellingPrice = f.Car.SellingPrice,
                    FuelType = f.Car.FuelType,
                    Transmission = f.Car.Transmission,
                    Seats = f.Car.Seats,
                    BranchName = f.Car.Branch.Name,
                    PrimaryImageUrl = f.Car.CarImages
                        .OrderByDescending(i => i.IsPrimary)
                        .ThenBy(i => i.Id)
                        .Select(i => i.ImageUrl)
                        .FirstOrDefault(),
                    Status = f.Car.Status,
                    FavoritedAt = DateTime.SpecifyKind(f.CreatedAt, DateTimeKind.Utc)
                })
                .ToListAsync();
        }

        public async Task AddAsync(int userId, int carId)
        {
            bool carExists = await _appDbContext.Cars
                .AnyAsync(c => c.Id == carId && c.Status != CarStatus.Sold);

            if (!carExists)
            {
                throw new NotFoundException("該車輛已不存在");
            }

            bool alreadyFavorited = await _appDbContext.UserFavorites
                .AnyAsync(f => f.UserId == userId && f.CarId == carId);

            if (alreadyFavorited)
            {
                throw new ConflictException("這台車已在收藏中");
            }

            int count = await _appDbContext.UserFavorites
                .CountAsync(f => f.UserId == userId && f.Car.Status != CarStatus.Sold);

            if (count >= MaxFavorites)
            {
                throw new ConflictException($"收藏已達上限 {MaxFavorites} 台");
            }

            _appDbContext.UserFavorites.Add(new UserFavorite
            {
                UserId = userId,
                CarId = carId,
                CreatedAt = DateTime.UtcNow
            });

            await _appDbContext.SaveChangesAsync();
        }

        public async Task RemoveAsync(int userId, int carId)
        {
            await _appDbContext.UserFavorites
                .Where(f => f.UserId == userId && f.CarId == carId)
                .ExecuteDeleteAsync();
        }
    }
}
