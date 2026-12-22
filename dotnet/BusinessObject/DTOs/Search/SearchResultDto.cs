
namespace BusinessObject.DTOs.Search
{
    public class SearchResultDto
    {
        public List<PublicationSearchResult> Publications { get; set; } = new List<PublicationSearchResult>();
        public List<MemberSearchResult> Members { get; set; } = new List<MemberSearchResult>();
        public List<NewsSearchResult> News { get; set; } = new List<NewsSearchResult>();
        public int PublicationTotal { get; set; }
        public int MemberTotal { get; set; }
        public int NewsTotal { get; set; }
    }

    public class PublicationSearchResult
    {
        public Guid Id { get; set; }
        public string? Title { get; set; }
        public string? Authors { get; set; }
        public string? Conference { get; set; }
        public int? ConferenceYear { get; set; }
        public string? PublicationTypeName { get; set; }
        public DateOnly? PublishedDate { get; set; }
        public List<string> Keywords { get; set; } = new();
    }

    public class MemberSearchResult
    {
        public Guid Id { get; set; }
        public string? FullName { get; set; }
        public string? MemberType { get; set; }
        public string? ResearchInterests { get; set; }
        public string? ProfileImageUrl { get; set; }
        public FacultyDetails? Faculty { get; set; }
        public StudentDetails? Student { get; set; }
        public AlumnusDetails? Alumnus { get; set; }
    }

    public class FacultyDetails
    {
        public string? Title { get; set; }
        public string? Department { get; set; }
        public string? University { get; set; }
        public string? Address { get; set; }
        public string? Phone { get; set; }
        public string? Fax { get; set; }
        public string? ScholarProfileUrl { get; set; }
    }

    public class StudentDetails
    {
        public string? StudentType { get; set; }
        public string? Education { get; set; }
        public string? CurrentUniversity { get; set; }
        public string? Department { get; set; }
    }

    public class AlumnusDetails
    {
        public string? GraduationType { get; set; }
        public DateTime? GraduationDate { get; set; }
        public string? CurrentAffiliation { get; set; }
        public string? Education { get; set; }
    }

    public class NewsSearchResult
    {
        public Guid Id { get; set; }
        public string? Title { get; set; }
        public string? Content { get; set; }
        public string? ShortDescription { get; set; }
        public Guid? AuthorId { get; set; }
        public string? AuthorName { get; set; }
        public DateTime PublishedDate { get; set; }
        public string? Category { get; set; }
        public DateOnly? EventDate { get; set; }
        public string? EventLocation { get; set; }
        public string? ImageUrl { get; set; }
        public int? CommentsCount { get; set; }
        public DateTime? CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }
        public List<string> Categories { get; set; } = new List<string>();
    }
} 