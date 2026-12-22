using System;
using System.Collections.Generic;

namespace DataAccess.Models;

public partial class Reaction
{
    public Guid Id { get; set; }

    public Guid NewsId { get; set; }

    public string ReactionType { get; set; } = null!;

    public string? Token { get; set; }

    public bool? IsDeleted { get; set; }

    public DateTime? CreatedAt { get; set; }

    public virtual News News { get; set; } = null!;
}
