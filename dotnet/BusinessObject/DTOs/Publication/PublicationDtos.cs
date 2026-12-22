using System.ComponentModel.DataAnnotations;


namespace BusinessObject.DTOs.Publication
{
    public class PublicationCreateDto
    {
        public string? Code { get; set; }
        public string? Doi { get; set; }
        [Required]
        public string Title { get; set; } = null!;
        [Required]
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
        public List<PublicationAuthorCreateDto> AuthorDetails { get; set; } = new List<PublicationAuthorCreateDto>();
        public List<string> Keywords { get; set; } = new List<string>();
    }

    public class PublicationAuthorCreateDto
    {
        public Guid MemberId { get; set; }
        public int AuthorOrder { get; set; }
        public bool? IsCorrespondingAuthor { get; set; }
        public bool? IsEqualContribution { get; set; }
    }
}

namespace BusinessObject.DTOs.Publication
{
    public class PublicationDetailDto
    {
        public Guid Id { get; set; }
        public string? Slug { get; set; }
        public string? Title { get; set; }
        public string? Authors { get; set; }
        public string? Conference { get; set; }
        public string? ConferenceFullName { get; set; }
        public int? ConferenceYear { get; set; }
        public string? PublicationTypeName { get; set; }
        public DateOnly? PublishedDate { get; set; }
        public string? Abstract { get; set; }
        public string? Doi { get; set; }
        public string? URL { get; set; }
        public List<string> Keywords { get; set; } = new();
        public List<PublicationAuthorDetailDto> AuthorsDetail { get; set; } = new();
        public DateTime CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }
    }

    public class PublicationAuthorDetailDto
    {
        public Guid MemberId { get; set; }
        public string? FullName { get; set; }
        public string? Email { get; set; }
        public string? MemberType { get; set; }
        public string? ProfileImageUrl { get; set; }
        public int AuthorOrder { get; set; }
        public bool IsCorrespondingAuthor { get; set; }
        public bool IsEqualContribution { get; set; }
        public FacultyDetailsDto? Faculty { get; set; }
        public StudentDetailsDto? Student { get; set; }
        public AlumnusDetailsDto? Alumnus { get; set; }
    }

    public class FacultyDetailsDto
    {
        public string? Title { get; set; }
        public string? Department { get; set; }
        public string? University { get; set; }
        public string? Address { get; set; }
        public string? Phone { get; set; }
        public string? Fax { get; set; }
        public string? ScholarProfileUrl { get; set; }
    }

    public class StudentDetailsDto
    {
        public string? StudentType { get; set; }
        public string? Education { get; set; }
        public string? CurrentUniversity { get; set; }
        public string? Department { get; set; }
    }

    public class AlumnusDetailsDto
    {
        public string? GraduationType { get; set; }
        public DateTime? GraduationDate { get; set; }
        public string? CurrentAffiliation { get; set; }
        public string? Education { get; set; }
    }
}

namespace BusinessObject.DTOs.Publication
{
    public class PublicationDto
    {
        public Guid Id { get; set; }
        public string? Slug { get; set; }
        public string? Code { get; set; }
        public string? Doi { get; set; }
        [Required]
        public string? Title { get; set; }
        [Required]
        public string? Authors { get; set; }
        public string? Conference { get; set; }
        public string? ConferenceFullName { get; set; }
        public int? ConferenceYear { get; set; }
        public Guid PublicationTypeId { get; set; }
        public string? PublicationTypeName { get; set; }
        public DateOnly? PublishedDate { get; set; }
        public string? Abstract { get; set; }
        public string? PaperUrl { get; set; }
        public string? CodeUrl { get; set; }
        public Guid? NewsId { get; set; }
        public DateTime? CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }
        public List<PublicationAuthorDto> AuthorDetails { get; set; } = new List<PublicationAuthorDto>();
        public List<string> Keywords { get; set; } = new List<string>();
    }

    public class PublicationAuthorDto
    {
        public Guid MemberId { get; set; }
        public string? FullName { get; set; }
        public string? Email { get; set; }
        public int AuthorOrder { get; set; }
        public bool? IsCorrespondingAuthor { get; set; }
        public bool? IsEqualContribution { get; set; }
    }
}

namespace BusinessObject.DTOs.Publication
{
    public class PublicationUpdateDto
    {
        public string? Code { get; set; }
        public string? Doi { get; set; }
        [Required]
        public string Title { get; set; } = null!;
        [Required]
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
        public List<PublicationAuthorUpdateDto> AuthorDetails { get; set; } = new List<PublicationAuthorUpdateDto>();
        public List<string> Keywords { get; set; } = new List<string>();
    }

    public class PublicationAuthorUpdateDto
    {
        public Guid MemberId { get; set; }
        public int AuthorOrder { get; set; }
        public bool? IsCorrespondingAuthor { get; set; }
        public bool? IsEqualContribution { get; set; }
    }
}
