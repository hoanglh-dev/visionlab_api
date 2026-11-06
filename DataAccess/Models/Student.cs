using System;
using System.Collections.Generic;

namespace DataAccess.Models;

public partial class Student
{
    public Guid Id { get; set; }

    public string StudentType { get; set; } = null!;

    public string? Education { get; set; }

    public string? CurrentUniversity { get; set; }

    public string? Department { get; set; }

    public virtual Member IdNavigation { get; set; } = null!;
}
