using CarShop.Data;
using CarShop.Data.Constants;
using CarShop.Data.Entities;
using CarShop.Dtos.Offer;
using CarShop.Exceptions;
using Microsoft.EntityFrameworkCore;

namespace CarShop.Services
{
    public class OfferService
    {
        private readonly AppDbContext _appDbContext;

        public OfferService(AppDbContext appDbContext)
        {
            _appDbContext = appDbContext;
        }

        public async Task<int> CreateAsync(int userId, CreateOfferRequest createOfferRequest)
        {
            // 只取需要的兩個欄位；查不到時是 null
            var car = await _appDbContext.Cars
                .Where(c => c.Id == createOfferRequest.CarId)
                .Select(c => new { c.Status, c.SellingPrice })
                .FirstOrDefaultAsync();

            if (car == null || car.Status == CarStatus.Sold)
            {
                throw new NotFoundException("該車輛已不存在");
            }

            if (car.Status != CarStatus.Available)
            {
                throw new ConflictException("此車輛目前無法議價");
            }

            if (createOfferRequest.OfferPrice >= car.SellingPrice)
            {
                throw new BadRequestException("出價必須低於售價");
            }

            bool hasPending = await _appDbContext.Offers
                .AnyAsync(o => o.UserId == userId
                    && o.CarId == createOfferRequest.CarId
                    && o.Status == OfferStatus.Pending);

            if (hasPending)
            {
                throw new ConflictException("您對這台車已有審核中的出價");
            }

            var offer = new Offer
            {
                CarId = createOfferRequest.CarId,
                UserId = userId,
                OfferPrice = createOfferRequest.OfferPrice,
                Status = OfferStatus.Pending,
                CreatedAt = DateTime.UtcNow
            };

            _appDbContext.Offers.Add(offer);
            await _appDbContext.SaveChangesAsync();

            return offer.Id;
        }

        public async Task<List<OfferItem>> GetMyListAsync(int userId)
        {
            return await _appDbContext.Offers
                .AsNoTracking()
                .Where(o => o.UserId == userId)   // 已售出的車照樣列出，由 CarStatus 告知前端
                .OrderByDescending(o => o.CreatedAt)
                .ThenByDescending(o => o.Id)
                .Select(o => new OfferItem
                {
                    Id = o.Id,
                    OfferPrice = o.OfferPrice,
                    Status = o.Status,
                    CreatedAt = DateTime.SpecifyKind(o.CreatedAt, DateTimeKind.Utc),
                    CarId = o.CarId,
                    Brand = o.Car.Brand,
                    Model = o.Car.Model,
                    ProductionYear = o.Car.ProductionYear,
                    SellingPrice = o.Car.SellingPrice,
                    CarStatus = o.Car.Status,
                    PrimaryImageUrl = o.Car.CarImages
                        .OrderByDescending(i => i.IsPrimary)
                        .ThenBy(i => i.Id)
                        .Select(i => i.ImageUrl)
                        .FirstOrDefault(),
                    BranchName = o.Car.Branch.Name
                })
                .ToListAsync();
        }
    }
}
