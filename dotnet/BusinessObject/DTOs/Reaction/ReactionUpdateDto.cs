using System;

namespace BusinessObject.DTOs.Reaction
{
    public class ReactionUpdateDto
    {
        public string ReactionType { get; set; } = null!;
        public string? Token { get; set; }
    }
}