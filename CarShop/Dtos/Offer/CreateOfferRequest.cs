using System.ComponentModel.DataAnnotations;

namespace CarShop.Dtos.Offer
{
    public class CreateOfferRequest
    {
        // int 沒傳時預設是 0 用 Range 擋掉 0 和負數
        [Range(1, int.MaxValue)]
        public int CarId { get; set; }

        // 必須大於 0；「低於售價」要查車輛才知道，在 Service 檢查
        [Range(1, int.MaxValue)]
        public int OfferPrice { get; set; }
    }
}
