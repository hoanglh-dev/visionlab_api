using System;

namespace BusinessObject.DTOs.CommentReaction
{
    public class CommentReactionUpdateDto
    {
        public string ReactionType { get; set; } = null!;
        public string? Token { get; set; }
    }
} 