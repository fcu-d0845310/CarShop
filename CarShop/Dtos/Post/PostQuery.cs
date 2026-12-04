using System.ComponentModel.DataAnnotations;

namespace CarShop.Dtos.Post
{
    public class PostQuery
    {
        [MaxLength(50)]
        public string? Keyword { get; set; }      // 比對標題和車名（品牌 車型）
        public int? CarId { get; set; }
        [MaxLength(50)]
        public string? Brand {  get; set; }       // 關聯車輛的品牌（完全相符），長度同 Cars.Brand
        public string? Category { get; set; }
        [AllowedValues("newest", "comments", null)]
        public string? Sort { get; set; } = "newest";   // 沒填就是最新發表；comments 是留言最多
        public int Page { get; set; } = 1;        // 沒填就是第 1 頁
        public int PageSize { get; set; } = 20;   // 沒填就是 20 筆
    }
}
