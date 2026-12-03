namespace CarShop.Dtos.TradeIn
{
    public class TradeInItem
    {
        public int Id { get; set; }
        public string Brand { get; set; } = string.Empty;
        public string Model { get; set; } = string.Empty;
        public int ProductionYear { get; set; }
        public int Mileage { get; set; }
        public int ExpectedPrice { get; set; }
        public string Status { get; set; } = string.Empty;   // 目前只有 Pending
        public DateTime CreatedAt { get; set; }         // 投影時要 SpecifyKind 成 Utc
        public List<string> Images { get; set; } = new();   // 圖片網址，依上傳順序（Id）排序
    }
}
