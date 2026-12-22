

namespace BusinessObject.DTOs.Reaction
{
    public class ReactionCreateDto
    {
        public Guid NewsId { get; set; }
        public string ReactionType { get; set; } = null!;
        public string? Token { get; set; }
    }
}

namespace BusinessObject.DTOs.Reaction
{
    public class ReactionDto
    {
        public Guid Id { get; set; }
        public Guid NewsId { get; set; }
        public string ReactionType { get; set; } = null!;
        public string? Token { get; set; }
        public bool? IsDeleted { get; set; }
        public DateTime? CreatedAt { get; set; }
    }
}

namespace BusinessObject.DTOs.Reaction
{
    public class ReactionUpdateDto
    {
        public string ReactionType { get; set; } = null!;
        public string? Token { get; set; }
    }
}
