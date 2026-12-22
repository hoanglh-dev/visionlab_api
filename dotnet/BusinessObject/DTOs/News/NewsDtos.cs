using System.ComponentModel.DataAnnotations;
using BusinessObject.DTOs.Comment;
using BusinessObject.DTOs.CommentReaction;
using BusinessObject.DTOs.Publication;
using BusinessObject.DTOs.Reaction;
using BusinessObject.DTOs.Reply;

namespace BusinessObject.DTOs.News
{
    public class NewsDetailDto
    {
        public Guid Id { get; set; }
        public string? Slug { get; set; }
        public string Title { get; set; } = null!;
        public string Content { get; set; } = null!;
        public string? ShortDescription { get; set; }
        public Guid? AuthorId { get; set; }
        public string? AuthorName { get; set; }
        public DateTime PublishedDate { get; set; }
        public string? Category { get; set; }
        public DateOnly? EventDate { get; set; }
        public string? EventLocation { get; set; }
        public string? ImageUrl { get; set; }
        public DateTime? CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }

        // Thông tin về tác giả
        public AuthorDetailDto? Author { get; set; }

        // Danh sách bình luận (Comment model)
        public List<CommentDto> Comments { get; set; } = new List<CommentDto>();

        // Danh sách replies
        public List<ReplyDto> Replies { get; set; } = new List<ReplyDto>();

        // Danh sách reactions
        public List<ReactionDto> Reactions { get; set; } = new List<ReactionDto>();

        // Danh sách comment reactions
        public List<CommentReactionDto> CommentReactions { get; set; } = new List<CommentReactionDto>();

        // Danh sách ấn phẩm liên quan
        public List<PublicationDto> Publications { get; set; } = new List<PublicationDto>();

        // Danh sách categories
        public List<CategoryDto> Categories { get; set; } = new List<CategoryDto>();
    }

    public class AuthorDetailDto
    {
        public Guid Id { get; set; }
        public string FullName { get; set; } = null!;
        public string? Email { get; set; }
        public string? ResearchInterests { get; set; }
        public string? ProfilePictureUrl { get; set; }
    }

    public class CategoryDto
    {
        public Guid Id { get; set; }
        public string Name { get; set; } = null!;
        public string? Slug { get; set; }
        public string? Description { get; set; }
    }
}

namespace BusinessObject.DTOs.News
{
    public class NewsReqDto
    {
        [Required]
        public string Title { get; set; } = null!;
        [Required]
        public string Content { get; set; } = null!;
        public string? ShortDescription { get; set; }
        public Guid? AuthorId { get; set; }
        public string? AuthorName { get; set; }
        public DateTime PublishedDate { get; set; }
        public string? Category { get; set; }
        public DateOnly? EventDate { get; set; }
        public string? EventLocation { get; set; }
        public string? ImageUrl { get; set; }
    }
}

namespace BusinessObject.DTOs.News
{
    public class NewsResDto
    {
         public Guid Id { get; set; }
         public string? Slug { get; set; }

    public string Title { get; set; } = null!;

    public string Content { get; set; } = null!;

    public string? ShortDescription { get; set; }

    public Guid? AuthorId { get; set; }

    public string? AuthorName { get; set; }

    public DateTime PublishedDate { get; set; }

    public string? Category { get; set; }

    public DateOnly? EventDate { get; set; }

    public string? EventLocation { get; set; }

    public string? ImageUrl { get; set; }

    public int? CommentsCount { get; set; }

    public DateTime? CreatedAt { get; set; }

    public DateTime? UpdatedAt { get; set; }

    }
}
