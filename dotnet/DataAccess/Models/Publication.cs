namespace DataAccess.Models;

public partial class Publication : IVersioned
{
    public Guid Id { get; set; }

    public int Version { get; set; }

    public string? Code { get; set; }

    public string? Doi { get; set; }

    public string Title { get; set; } = null!;

    public string? Slug { get; set; }

    public string Authors { get; set; } = null!;

    public string? Conference { get; set; }

    public string? ConferenceFullName { get; set; }

    public int? ConferenceYear { get; set; }

    public Guid PublicationTypeId { get; set; }

    public DateOnly? PublishedDate { get; set; }

    public string? Abstract { get; set; }

    public string? PaperUrl { get; set; }

    public string? CodeUrl { get; set; }

    public Guid? NewsId { get; set; }

    public DateTime? CreatedAt { get; set; }

    public DateTime? UpdatedAt { get; set; }

    public virtual News? News { get; set; }

    public virtual ICollection<PublicationAuthorRelation> PublicationAuthorRelations { get; set; } = new List<PublicationAuthorRelation>();

    public virtual PublicationType PublicationType { get; set; } = null!;

    public virtual ICollection<PublicationKeyword> Keywords { get; set; } = new List<PublicationKeyword>();
}
