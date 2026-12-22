using System;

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