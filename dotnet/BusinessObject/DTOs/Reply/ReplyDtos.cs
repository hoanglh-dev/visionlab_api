using System.ComponentModel.DataAnnotations;

namespace BusinessObject.DTOs.Reply
{
    public class ReplyCreateDto
    {
        public Guid CommentId { get; set; }

        [Required]
        public string Content { get; set; } = null!;
    }

    public class ReplyDto
    {
        public Guid Id { get; set; }
        public Guid CommentId { get; set; }
        public string? AuthorName { get; set; }
        public string Content { get; set; } = null!;
        public bool? IsDeleted { get; set; }
        public DateTime? CreatedAt { get; set; }
    }

    public class ReplyUpdateDto
    {
        [Required]
        public string Content { get; set; } = null!;
    }
}
