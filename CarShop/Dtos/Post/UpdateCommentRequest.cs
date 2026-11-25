using System.ComponentModel.DataAnnotations;

namespace CarShop.Dtos.Post
{
    public class UpdateCommentRequest
    {
        [Required]
        [MaxLength(1000)]
        public string Content { get; set; } = string.Empty;
    }
}
