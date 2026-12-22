using System.ComponentModel.DataAnnotations;

namespace BusinessObject.DTOs.CommentReaction
{
    public class CommentReactionCreateDto
    {
        public Guid CommentId { get; set; }

        [Required]
        public string ReactionType { get; set; } = null!;
    }

    public class CommentReactionDto
    {
        public Guid Id { get; set; }
        public Guid CommentId { get; set; }
        public string ReactionType { get; set; } = null!;
        public bool? IsDeleted { get; set; }
        public DateTime? CreatedAt { get; set; }
    }

    public class CommentReactionUpdateDto
    {
        [Required]
        public string ReactionType { get; set; } = null!;
    }
}
