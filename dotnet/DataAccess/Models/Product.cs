using System;
using System.Collections.Generic;

namespace DataAccess.Models;

public partial class Product
{
    public Guid Id { get; set; }

    public string? Title { get; set; }

    public string? Slug { get; set; }

    public string? ProductUrl { get; set; }

    public string? Description { get; set; }

    public DateTime? CreatedAt { get; set; }
}
