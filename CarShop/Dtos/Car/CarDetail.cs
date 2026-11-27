namespace CarShop.Dtos.Car
{
    public class CarDetail
    {
        public int Id { get; set; }
        public string Brand { get; set; } = string.Empty;
        public string Model { get; set; } = string.Empty;
        public string Color { get; set; } = string.Empty;
        public int ProductionYear { get; set; }
        public int Mileage { get; set; }          // 公里
        public int Displacement { get; set; }     // cc
        public string FuelType { get; set; } = string.Empty;
        public string Transmission { get; set; } = string.Empty;
        public int Seats { get; set; }
        public int SellingPrice { get; set; }    
        public string Status { get; set; } = string.Empty;        // Available／Reserved／PendingPayment，前端依此顯示標籤
        public string Description { get; set; } = string.Empty;   // 車況介紹
        public string BranchName { get; set; } = string.Empty;
        public string BranchAddress { get; set; } = string.Empty;
        public string BranchPhone { get; set; } = string.Empty;
        public List<CarImageItem> Images { get; set; } = new();   // 主圖在最前面；沒有圖片是空陣列
    }
}
