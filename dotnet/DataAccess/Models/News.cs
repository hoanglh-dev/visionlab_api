using System;
using System.Collections.Generic;

namespace DataAccess.Models;

public partial class News
{
    public Guid Id { get; set; }

    public string Title { get; set; } = null!;

    public string? Slug { get; set; }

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

    public virtual Member? Author { get; set; }

    public virtual ICollection<Comment> Comments { get; set; } = new List<Comment>();

    public virtual ICollection<Publication> Publications { get; set; } = new List<Publication>();

    public virtual ICollection<Reaction> Reactions { get; set; } = new List<Reaction>();

    public virtual ICollection<NewsCategory> Categories { get; set; } = new List<NewsCategory>();
}
