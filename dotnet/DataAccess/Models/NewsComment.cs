using System;
using System.Collections.Generic;

namespace DataAccess.Models;

public partial class NewsComment
{
    public Guid Id { get; set; }

    public Guid NewsId { get; set; }

    public string AuthorName { get; set; } = null!;

    public string? AuthorEmail { get; set; }

    public string Content { get; set; } = null!;

    public DateTime? CreatedAt { get; set; }

    public virtual News News { get; set; } = null!;
}
