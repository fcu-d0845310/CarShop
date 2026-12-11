using CarShop.Infrastructure.Security;
using System.ComponentModel.DataAnnotations;

namespace CarShop.Dtos.Auth
{
    // Google 會員補填資料
    public class CompleteProfileRequest
    {
        [Required]
        [MaxLength(50)]
        public string Name { get; set; } = string.Empty;
        [Required]
        [MaxLength(10)]
        public string Phone { get; set; } = string.Empty;
        [Required]
        [TWId(ErrorMessage = "身分證格式錯誤")]
        public string IdentityNumber { get; set; } = string.Empty;
        [Required]
        [MaxLength(100)]
        public string Address { get; set; } = string.Empty;
        [Range(typeof(bool), "true", "true", ErrorMessage = "您必須同意服務條款才能繼續")]
        public bool AgreePrivacy { get; set; }
    }
}
