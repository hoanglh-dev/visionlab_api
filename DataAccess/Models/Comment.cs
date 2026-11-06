using System;
using System.Collections.Generic;

namespace DataAccess.Models;

public partial class Comment
{
    public Guid Id { get; set; }

    public Guid NewsId { get; set; }

    public string? AuthorName { get; set; }

    public string Content { get; set; } = null!;

    public string? Token { get; set; }

    public bool? IsDeleted { get; set; }

    public DateTime? CreatedAt { get; set; }

    public virtual ICollection<CommentReaction> CommentReactions { get; set; } = new List<CommentReaction>();

    public virtual News News { get; set; } = null!;

    public virtual ICollection<Reply> Replies { get; set; } = new List<Reply>();
}
