using System.ComponentModel.DataAnnotations;

namespace BusinessObject.DTOs.Reaction
{
    public class ReactionCreateDto
    {
        public Guid NewsId { get; set; }

        [Required]
        public string ReactionType { get; set; } = null!;
    }

    public class ReactionDto
    {
        public Guid Id { get; set; }
        public Guid NewsId { get; set; }
        public string ReactionType { get; set; } = null!;
        public bool? IsDeleted { get; set; }
        public DateTime? CreatedAt { get; set; }
    }

    public class ReactionUpdateDto
    {
        [Required]
        public string ReactionType { get; set; } = null!;
    }
}
