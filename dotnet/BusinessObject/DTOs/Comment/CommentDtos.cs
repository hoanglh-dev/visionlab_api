

namespace BusinessObject.DTOs.Comment
{
    public class CommentCreateDto
    {
        public Guid NewsId { get; set; }
        public string? AuthorName { get; set; }
        public string Content { get; set; } = null!;
        public string? Token { get; set; }
    }
}

namespace BusinessObject.DTOs.Comment
{
    public class CommentDto
    {
        public Guid Id { get; set; }
        public Guid NewsId { get; set; }
        public string? AuthorName { get; set; }
        public string Content { get; set; } = null!;
        public string? Token { get; set; }
        public bool? IsDeleted { get; set; }
        public DateTime? CreatedAt { get; set; }
    }
}

namespace BusinessObject.DTOs.Comment
{
    public class CommentUpdateDto
    {
        public string? AuthorName { get; set; }
        public string Content { get; set; } = null!;
        public string? Token { get; set; }
    }
}
