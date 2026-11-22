namespace CarShop.Dtos.Post
{
    public class CommentItem
    {
        public int Id { get; set; }
        public int? ParentId {  get; set; }
        public string Content {  get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; }
        public int AuthorId { get; set; }
        public string AuthorName { get; set; } = string.Empty;
        public List<CommentItem> Replies { get; set; } = new();
        

    }
}
