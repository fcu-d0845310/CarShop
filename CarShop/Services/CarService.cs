using CarShop.Data;
using CarShop.Data.Constants;
using CarShop.Data.Entities;
using CarShop.Dtos.Car;
using CarShop.Dtos.Common;
using CarShop.Exceptions;
using Microsoft.EntityFrameworkCore;

namespace CarShop.Services
{
    public class CarService
    {
        private readonly AppDbContext _appDbContext;

        public CarService(AppDbContext appDbContext)
        {
            _appDbContext = appDbContext;
        }

        public async Task<PageResult<CarListItem>> GetCarsAsync(CarQuery carQuery)
        {
            if (carQuery.Page < 1)
            {
                carQuery.Page = 1;
            }

            if (carQuery.PageSize < 1)
            {
                carQuery.PageSize = 20;
            }
            else if (carQuery.PageSize > 50)
            {
                carQuery.PageSize = 50;
            }

            if (carQuery.MinPrice != null && carQuery.MaxPrice != null && carQuery.MinPrice > carQuery.MaxPrice)
            {
                throw new BadRequestException("最低價格不可大於最高價格");
            }

            //組合查詢條件
            var query = _appDbContext.Cars.AsNoTracking()
                .Where(c => c.Status == CarStatus.Available);

            if (!string.IsNullOrWhiteSpace(carQuery.Keyword))
            {
                string keyword = carQuery.Keyword.Trim();
                // 車名是品牌和車型接起來
                query = query.Where(c => (c.Brand + " " + c.Model).Contains(keyword));
            }

            if (carQuery.BranchId != null)
            {
                query = query.Where(c => c.BranchId == carQuery.BranchId);
            }

            if (!string.IsNullOrWhiteSpace(carQuery.Brand))
            {
                query = query.Where(c => c.Brand == carQuery.Brand);
            }

            if (carQuery.MinPrice != null)
            {
                query = query.Where(c => c.SellingPrice >= carQuery.MinPrice);
            }

            if (carQuery.MaxPrice != null)
            {
                query = query.Where(c => c.SellingPrice <= carQuery.MaxPrice);
            }

            if (carQuery.FuelType != null)
            {
                query = query.Where(c => c.FuelType == carQuery.FuelType);
            }

            if (carQuery.Transmission != null)
            {
                query = query.Where(c => c.Transmission == carQuery.Transmission);
            }

            if (carQuery.Seats != null)
            {
                query = query.Where(c => c.Seats == carQuery.Seats);
            }

            int totalCount = await query.CountAsync();

            IOrderedQueryable<Car> orderedQuery;
            switch (carQuery.Sort)
            {
                case "price_asc":
                    orderedQuery = query.OrderBy(c => c.SellingPrice).ThenByDescending(c => c.Id);  
                    break;
                case "price_desc":
                    orderedQuery = query.OrderByDescending(c => c.SellingPrice).ThenByDescending(c => c.Id);
                    break;
                case "mileage_asc":
                    orderedQuery = query.OrderBy(c => c.Mileage).ThenByDescending(c => c.Id);
                    break;
                case "year_desc":
                    orderedQuery = query.OrderByDescending(c => c.ProductionYear).ThenByDescending(c => c.Id);
                    break;
                default:    // newest 或沒填：最新上架
                    orderedQuery = query.OrderByDescending(c => c.CreatedAt).ThenByDescending(c => c.Id);
                    break;
            }

            var items = await orderedQuery
                .Skip((carQuery.Page - 1) * carQuery.PageSize)
                .Take(carQuery.PageSize)
                .Select(c => new CarListItem
                {
                    Id = c.Id,
                    Brand = c.Brand,
                    Model = c.Model,
                    ProductionYear = c.ProductionYear,
                    Mileage = c.Mileage,
                    SellingPrice = c.SellingPrice,
                    FuelType = c.FuelType,
                    Transmission = c.Transmission,
                    Seats = c.Seats,
                    BranchName = c.Branch.Name,
                    // 主圖優先，沒有主圖就拿第一張，沒有圖片是 null
                    PrimaryImageUrl = c.CarImages
                        .OrderByDescending(i => i.IsPrimary)
                        .ThenBy(i => i.Id)
                        .Select(i => i.ImageUrl)
                        .FirstOrDefault()
                })
                .ToListAsync();

            return new PageResult<CarListItem>
            {
                Items = items,
                Page = carQuery.Page,
                PageSize = carQuery.PageSize,
                TotalCount = totalCount
            };
        }

        public async Task<List<string>> GetBrandsAsync()
        {
            // 只列出有可販售車輛的品牌，選了才不會查不到車
            var brands = await _appDbContext.Cars.AsNoTracking()
                .Where(c => c.Status == CarStatus.Available)
                .Select(c => c.Brand)
                .Distinct()
                .OrderBy(b => b)
                .ToListAsync();

            return brands;
        }

        public async Task<CarDetail> GetCarAsync(int carId)
        {
            // 已售出的車不顯示 已預約、付款中照常顯示
            var car = await _appDbContext.Cars.AsNoTracking()
                .Where(c => c.Id == carId && c.Status != CarStatus.Sold)
                .Select(c => new CarDetail
                {
                    Id = c.Id,
                    Brand = c.Brand,
                    Model = c.Model,
                    Color = c.Color,
                    ProductionYear = c.ProductionYear,
                    Mileage = c.Mileage,
                    Displacement = c.Displacement,
                    FuelType = c.FuelType,
                    Transmission = c.Transmission,
                    Seats = c.Seats,
                    SellingPrice = c.SellingPrice,
                    Status = c.Status,
                    Description = c.Description,
                    BranchName = c.Branch.Name,
                    BranchAddress = c.Branch.Address,
                    BranchPhone = c.Branch.Phone,
                    // 主圖在最前面，其他依 Id 排
                    Images = c.CarImages
                        .OrderByDescending(i => i.IsPrimary)
                        .ThenBy(i => i.Id)
                        .Select(i => new CarImageItem
                        {
                            Url = i.ImageUrl,
                            IsPrimary = i.IsPrimary
                        })
                        .ToList()
                })
                .FirstOrDefaultAsync();

            if (car == null)
            {
                throw new NotFoundException("找不到該車輛");
            }

            return car;
        }

    }
}
