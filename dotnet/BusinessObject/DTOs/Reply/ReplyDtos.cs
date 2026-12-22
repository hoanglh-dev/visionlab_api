

namespace BusinessObject.DTOs.Reply
{
    public class ReplyCreateDto
    {
        public Guid CommentId { get; set; }
        public string? AuthorName { get; set; }
        public string Content { get; set; } = null!;
        public string? Token { get; set; }
    }
}

namespace BusinessObject.DTOs.Reply
{
    public class ReplyDto
    {
        public Guid Id { get; set; }
        public Guid CommentId { get; set; }
        public string? AuthorName { get; set; }
        public string Content { get; set; } = null!;
        public string? Token { get; set; }
        public bool? IsDeleted { get; set; }
        public DateTime? CreatedAt { get; set; }
    }
}

namespace BusinessObject.DTOs.Reply
{
    public class ReplyUpdateDto
    {
        public string? AuthorName { get; set; }
        public string Content { get; set; } = null!;
        public string? Token { get; set; }
    }
}
