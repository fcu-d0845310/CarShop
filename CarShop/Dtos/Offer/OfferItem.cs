namespace CarShop.Dtos.Offer
{
    public class OfferItem
    {
        public int Id { get; set; }
        public int OfferPrice { get; set; }
        public string Status { get; set; } = string.Empty;   // 目前只有 Pending
        public DateTime CreatedAt { get; set; }         // 投影時要 SpecifyKind 成 Utc
        public int CarId { get; set; }
        public string Brand { get; set; } = string.Empty;
        public string Model { get; set; } = string.Empty;
        public int ProductionYear { get; set; }
        public int SellingPrice { get; set; }           // 目前售價，讓會員比較出價；不可以放 CostPrice
        public string CarStatus { get; set; } = string.Empty;   // 車輛目前狀態（查詢時 JOIN 取得），Sold 也會出現
        public string? PrimaryImageUrl { get; set; }    // 車輛沒有圖片時是 null
        public string BranchName { get; set; } = string.Empty;
    }
}
