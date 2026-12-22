using System;

namespace BusinessObject.DTOs.Comment
{
    public class CommentUpdateDto
    {
        public string? AuthorName { get; set; }
        public string Content { get; set; } = null!;
        public string? Token { get; set; }
    }
}