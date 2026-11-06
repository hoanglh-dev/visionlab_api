using System;
using System.Collections.Generic;

namespace DataAccess.Models;

public partial class PublicationKeyword
{
    public Guid Id { get; set; }

    public string KeywordName { get; set; } = null!;

    public DateTime? CreatedAt { get; set; }

    public virtual ICollection<Publication> Publications { get; set; } = new List<Publication>();
}
