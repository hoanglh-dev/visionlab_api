

namespace BusinessObject.DTOs.CommentReaction
{
    public class CommentReactionCreateDto
    {
        public Guid CommentId { get; set; }
        public string ReactionType { get; set; } = null!;
        public string? Token { get; set; }
    }
}

namespace BusinessObject.DTOs.CommentReaction
{
    public class CommentReactionDto
    {
        public Guid Id { get; set; }
        public Guid CommentId { get; set; }
        public string ReactionType { get; set; } = null!;
        public string? Token { get; set; }
        public bool? IsDeleted { get; set; }
        public DateTime? CreatedAt { get; set; }
    }
}

namespace BusinessObject.DTOs.CommentReaction
{
    public class CommentReactionUpdateDto
    {
        public string ReactionType { get; set; } = null!;
        public string? Token { get; set; }
    }
}
