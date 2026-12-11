using System.ComponentModel.DataAnnotations;

namespace CarShop.Dtos.Auth
{
    public class GoogleCallbackRequest
    {
        [Required]
        [MaxLength(1000)]
        public string Code { get; set; } = string.Empty;
        [Required]
        [MaxLength(100)]
        public string State { get; set; } = string.Empty;
    }
}
