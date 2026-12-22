using System;
using System.Collections.Generic;

namespace DataAccess.Models;

public partial class NewsCategory
{
    public Guid Id { get; set; }

    public string Name { get; set; } = null!;

    public string Slug { get; set; } = null!;

    public string? Description { get; set; }

    public DateTime? CreatedAt { get; set; }

    public DateTime? UpdatedAt { get; set; }

    public virtual ICollection<News> News { get; set; } = new List<News>();
}
