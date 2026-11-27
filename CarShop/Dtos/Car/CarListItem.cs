namespace CarShop.Dtos.Car
{
    public class CarListItem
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
    }
}
