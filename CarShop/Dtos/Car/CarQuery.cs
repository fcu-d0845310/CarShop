using System.ComponentModel.DataAnnotations;

namespace CarShop.Dtos.Car
{
    public class CarQuery
    {
        public int? BranchId { get; set; }
        public string? Brand { get; set; }

        [MaxLength(50)]
        public string? Keyword { get; set; }      // 比對車名（品牌 車型）

        [Range(0, int.MaxValue)]
        public int? MinPrice { get; set; }        // 售價下限（元）

        [Range(0, int.MaxValue)]
        public int? MaxPrice { get; set; }        // 售價上限（元）

        // 屬性名稱和常數類別同名，要寫完整名稱才指得到常數；null也列進去
        [AllowedValues(Data.Constants.FuelType.Gasoline, Data.Constants.FuelType.Diesel,
            Data.Constants.FuelType.Hybrid, Data.Constants.FuelType.Electric, null)]
        public string? FuelType { get; set; }

        [AllowedValues(Data.Constants.Transmission.Manual, Data.Constants.Transmission.Automatic, null)]
        public string? Transmission { get; set; }

        public int? Seats { get; set; }

        [AllowedValues("newest", "price_asc", "price_desc", "mileage_asc", "year_desc", null)]
        public string? Sort { get; set; } = "newest";   // 沒填就是最新上架

        public int Page { get; set; } = 1;        // 沒填就是第 1 頁
        public int PageSize { get; set; } = 20;   // 沒填就是 20 筆
    }
}
