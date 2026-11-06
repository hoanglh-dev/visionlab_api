using System;
using System.Collections.Generic;

namespace DataAccess.Models;

public partial class Faculty
{
    public Guid Id { get; set; }

    public string? Title { get; set; }

    public string? Department { get; set; }

    public string? University { get; set; }

    public string? Address { get; set; }

    public string? Phone { get; set; }

    public string? Fax { get; set; }

    public string? ScholarProfileUrl { get; set; }

    public virtual Member IdNavigation { get; set; } = null!;
}
