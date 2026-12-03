using System.ComponentModel.DataAnnotations;

namespace CarShop.Dtos.Me
{
    public class UpdateMeRequest
    {
        [Required]
        [MaxLength(50)]
        public string Name { get; set; } = string.Empty;
        [Required]
        [MaxLength(10)]
        public string Phone { get; set; } = string.Empty;
        [Required]
        [MaxLength(100)]
        public string Address { get; set; } = string.Empty;
    }
}
