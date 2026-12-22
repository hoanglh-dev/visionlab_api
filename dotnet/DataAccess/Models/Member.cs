namespace DataAccess.Models;

public partial class Member : IVersioned
{
    public Guid Id { get; set; }

    public int Version { get; set; }

    public string FullName { get; set; } = null!;

    public string? Slug { get; set; }

    public string? Email { get; set; }

    public string? ResearchInterests { get; set; }

    public string? ProfileImageUrl { get; set; }

    public string MemberType { get; set; } = null!;

    public DateTime? CreatedAt { get; set; }

    public DateTime? UpdatedAt { get; set; }

    public virtual Alumnus? Alumnus { get; set; }

    public virtual Faculty? Faculty { get; set; }

    public virtual ICollection<News> News { get; set; } = new List<News>();

    public virtual ICollection<PublicationAuthorRelation> PublicationAuthorRelations { get; set; } = new List<PublicationAuthorRelation>();

    public virtual Student? Student { get; set; }
}
