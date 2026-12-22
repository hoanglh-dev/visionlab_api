using System.ComponentModel.DataAnnotations;

namespace BusinessObject.DTOs.Comment
{
    public class CommentCreateDto
    {
        public Guid NewsId { get; set; }

        [Required]
        public string Content { get; set; } = null!;
    }

    public class CommentDto
    {
        public Guid Id { get; set; }
        public Guid NewsId { get; set; }
        public string? AuthorName { get; set; }
        public string Content { get; set; } = null!;
        public bool? IsDeleted { get; set; }
        public DateTime? CreatedAt { get; set; }
    }

    public class CommentUpdateDto
    {
        [Required]
        public string Content { get; set; } = null!;
    }
}
