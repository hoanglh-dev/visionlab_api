using System;
using System.Collections.Generic;

namespace DataAccess.Models;

public partial class Alumnus
{
    public Guid Id { get; set; }

    public string? GraduationType { get; set; }

    public DateOnly? GraduationDate { get; set; }

    public string? CurrentAffiliation { get; set; }

    public string? Education { get; set; }

    public virtual Member IdNavigation { get; set; } = null!;
}
