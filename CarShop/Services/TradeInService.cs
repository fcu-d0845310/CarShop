using CarShop.Data;
using CarShop.Data.Constants;
using CarShop.Data.Entities;
using CarShop.Dtos.TradeIn;
using CarShop.Exceptions;
using CarShop.Infrastructure.Storage;
using Microsoft.EntityFrameworkCore;

namespace CarShop.Services
{
    public class TradeInService
    {
        private const int MinProductionYear = 1950;   // 出廠年份下限；上限是今年

        private readonly AppDbContext _appDbContext;
        private readonly IFileStorage _fileStorage;

        public TradeInService(AppDbContext appDbContext, IFileStorage fileStorage)
        {
            _appDbContext = appDbContext;
            _fileStorage = fileStorage;
        }

        public async Task<int> CreateAsync(int userId, CreateTradeInRequest createTradeInRequest, CancellationToken ct)
        {
            DateTime now = DateTime.UtcNow;

            // [Required] 已保證不是 null
            int productionYear = createTradeInRequest.ProductionYear!.Value;

            if (productionYear < MinProductionYear || productionYear > now.Year)
            {
                throw new BadRequestException($"出廠年份須在 {MinProductionYear} 到 {now.Year} 之間");
            }

            // 第一步：全部圖片先檢查完，有任何一張不合格就整筆拒絕，硬碟不會留下任何檔案
            var extensions = new List<string>();
            foreach (var image in createTradeInRequest.Images)
            {
                extensions.Add(await ImageValidator.ValidateAsync(image, ct));
            }

            // 第二步：全部通過才開始存檔（存到一半發生 IO 錯誤時，已存的檔案第一版不清理，同論壇）
            var tradeInImages = new List<TradeInImage>();
            for (int i = 0; i < createTradeInRequest.Images.Count; i++)
            {
                await using var stream = createTradeInRequest.Images[i].OpenReadStream();
                string url = await _fileStorage.SaveAsync(stream, extensions[i], ct);

                tradeInImages.Add(new TradeInImage
                {
                    ImageUrl = url,
                    CreatedAt = now
                });
            }

            // 第三步：申請與圖片網址一起寫入，只呼叫一次 SaveChangesAsync
            var tradeIn = new TradeInRequest
            {
                UserId = userId,
                Brand = createTradeInRequest.Brand,
                Model = createTradeInRequest.Model,
                ProductionYear = productionYear,
                Mileage = createTradeInRequest.Mileage!.Value,
                ExpectedPrice = createTradeInRequest.ExpectedPrice!.Value,
                Status = TradeInStatus.Pending,
                CreatedAt = now,
                TradeInImages = tradeInImages   // EF 會自動填入 TradeInRequestId
            };

            _appDbContext.TradeInRequests.Add(tradeIn);
            await _appDbContext.SaveChangesAsync(ct);

            return tradeIn.Id;
        }

        public async Task<List<TradeInItem>> GetMyListAsync(int userId)
        {
            return await _appDbContext.TradeInRequests
                .AsNoTracking()
                .Where(t => t.UserId == userId)
                .OrderByDescending(t => t.CreatedAt)
                .ThenByDescending(t => t.Id)
                .Select(t => new TradeInItem
                {
                    Id = t.Id,
                    Brand = t.Brand,
                    Model = t.Model,
                    ProductionYear = t.ProductionYear,
                    Mileage = t.Mileage,
                    ExpectedPrice = t.ExpectedPrice,
                    Status = t.Status,
                    CreatedAt = DateTime.SpecifyKind(t.CreatedAt, DateTimeKind.Utc),
                    Images = t.TradeInImages
                        .OrderBy(i => i.Id)
                        .Select(i => i.ImageUrl)
                        .ToList()
                })
                .ToListAsync();
        }
    }
}
