using System.ComponentModel.DataAnnotations;

namespace CarShop.Dtos.TradeIn
{
    // multipart/form-data：文字欄位與圖片一起送出
    public class CreateTradeInRequest
    {
        [Required]
        [MaxLength(50)]
        public string Brand { get; set; } = string.Empty;

        [Required]
        [MaxLength(50)]
        public string Model { get; set; } = string.Empty;

        // 用 int? + [Required]：沒傳時是 null 才擋得住（int 沒傳會變成 0）
        // 範圍「1950 到今年」的今年每年會變，在 Service 檢查
        [Required]
        public int? ProductionYear { get; set; }

        // 0 是合法值（新車），所以一定要用 int? 才分得出「沒傳」和「傳 0」
        [Required]
        [Range(0, int.MaxValue)]
        public int? Mileage { get; set; }

        [Required]
        [Range(1, int.MaxValue)]
        public int? ExpectedPrice { get; set; }

        // 表單欄位名稱 images，可以重複多次放多張
        [MinLength(1, ErrorMessage = "請至少上傳 1 張圖片")]
        [MaxLength(10, ErrorMessage = "圖片最多 10 張")]
        public List<IFormFile> Images { get; set; } = new();
    }
}
