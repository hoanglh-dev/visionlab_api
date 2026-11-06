using System;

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