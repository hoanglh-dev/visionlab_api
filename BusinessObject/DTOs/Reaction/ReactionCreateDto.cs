using System;

namespace BusinessObject.DTOs.Reaction
{
    public class ReactionCreateDto
    {
        public Guid NewsId { get; set; }
        public string ReactionType { get; set; } = null!;
        public string? Token { get; set; }
    }
}