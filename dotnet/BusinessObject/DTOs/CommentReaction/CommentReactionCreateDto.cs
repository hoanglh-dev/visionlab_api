using System;

namespace BusinessObject.DTOs.CommentReaction
{
    public class CommentReactionCreateDto
    {
        public Guid CommentId { get; set; }
        public string ReactionType { get; set; } = null!;
        public string? Token { get; set; }
    }
} 