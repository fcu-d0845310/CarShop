namespace CarShop.Dtos.Favorite
{
    public class FavoriteItem
    {
        public int Id { get; set; }
        public string Brand { get; set; } = string.Empty;
        public string Model { get; set; } = string.Empty;
        public int ProductionYear { get; set; }
        public int Mileage { get; set; }
        public int SellingPrice { get; set; }      // 只放售價，不可以放 CostPrice
        public string FuelType { get; set; } = string.Empty;
        public string Transmission { get; set; } = string.Empty;
        public int Seats { get; set; }
        public string BranchName { get; set; } = string.Empty;
        public string? PrimaryImageUrl { get; set; }   // 車輛沒有圖片時是 null
        public string Status { get; set; } = string.Empty;   // Available、PendingPayment、Reserved（Sold 不會出現）
        public DateTime FavoritedAt { get; set; }             // 收藏時間，投影時要 SpecifyKind 成 Utc
    }
}
