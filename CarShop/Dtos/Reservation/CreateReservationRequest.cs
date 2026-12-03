using System.ComponentModel.DataAnnotations;

namespace CarShop.Dtos.Reservation
{
    public class CreateReservationRequest
    {
        // int 沒傳時預設是 0 用 Range 擋掉 0 和負數
        [Range(1, int.MaxValue)]
        public int CarId { get; set; }

        // 用可為 null 的型別 沒傳時是 null [Required] 才擋得住
        // 前端送 ISO 格式並帶時區
        [Required]
        public DateTimeOffset? ReservationDate { get; set; }
    }
}
