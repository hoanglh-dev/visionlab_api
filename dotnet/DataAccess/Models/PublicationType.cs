using System;
using System.Collections.Generic;

namespace DataAccess.Models;

public partial class PublicationType
{
    public Guid Id { get; set; }

    public string TypeName { get; set; } = null!;

    public string? Description { get; set; }

    public DateTime? CreatedAt { get; set; }

    public DateTime? UpdatedAt { get; set; }

    public virtual ICollection<Publication> Publications { get; set; } = new List<Publication>();
}
