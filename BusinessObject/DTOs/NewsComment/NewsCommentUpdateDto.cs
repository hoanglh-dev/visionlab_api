using System;

namespace BusinessObject.DTOs.NewsComment
{
    public class NewsCommentUpdateDto
    {
        public string AuthorName { get; set; } = null!;
        public string? AuthorEmail { get; set; }
        public string Content { get; set; } = null!;
    }
} 