

namespace BusinessObject.DTOs.NewsComment
{
    public class NewsCommentCreateDto
    {
        public Guid NewsId { get; set; }
        public string AuthorName { get; set; } = null!;
        public string? AuthorEmail { get; set; }
        public string Content { get; set; } = null!;
    }
}

namespace BusinessObject.DTOs.NewsComment
{
    public class NewsCommentDto
    {
        public Guid Id { get; set; }
        public Guid NewsId { get; set; }
        public string AuthorName { get; set; } = null!;
        public string? AuthorEmail { get; set; }
        public string Content { get; set; } = null!;
        public DateTime? CreatedAt { get; set; }
    }
}

namespace BusinessObject.DTOs.NewsComment
{
    public class NewsCommentUpdateDto
    {
        public string AuthorName { get; set; } = null!;
        public string? AuthorEmail { get; set; }
        public string Content { get; set; } = null!;
    }
}
