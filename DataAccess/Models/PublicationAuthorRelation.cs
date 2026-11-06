using System;
using System.Collections.Generic;

namespace DataAccess.Models;

public partial class PublicationAuthorRelation
{
    public Guid PublicationId { get; set; }

    public Guid MemberId { get; set; }

    public int AuthorOrder { get; set; }

    public bool? IsCorrespondingAuthor { get; set; }

    public bool? IsEqualContribution { get; set; }

    public virtual Member Member { get; set; } = null!;

    public virtual Publication Publication { get; set; } = null!;
}
