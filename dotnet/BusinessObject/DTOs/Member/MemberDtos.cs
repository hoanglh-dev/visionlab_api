using System.ComponentModel.DataAnnotations;


namespace BusinessObject.DTOs.Member
{
    public class MemberCreateDto
    {
        [Required, MaxLength(100)]
        public string FullName { get; set; } = null!;
        [EmailAddress, MaxLength(100)]
        public string? Email { get; set; }
        public string? ResearchInterests { get; set; }
        public string? ProfileImageUrl { get; set; }
        [Required]
        public string MemberType { get; set; } = null!;

        // Additional properties based on type
        public StudentCreateDto? StudentDetails { get; set; }
        public FacultyCreateDto? FacultyDetails { get; set; }
        public AlumnusCreateDto? AlumnusDetails { get; set; }
    }

    public class StudentCreateDto
    {
        public string? StudentType { get; set; } = "Ph.D. Courses";
        public string? Education { get; set; }
        public string? CurrentUniversity { get; set; }
        public string? Department { get; set; }
    }

    public class FacultyCreateDto
    {
        public string? Title { get; set; }
        public string? Department { get; set; }
        public string? University { get; set; }
        public string? Address { get; set; }
        public string? Phone { get; set; }
        public string? Fax { get; set; }
        public string? ScholarProfileUrl { get; set; }
    }

    public class AlumnusCreateDto
    {
        public string? GraduationType { get; set; }
        public DateOnly? GraduationDate { get; set; }
        public string? Education { get; set; }
        public string? CurrentAffiliation { get; set; }
    }
}

namespace BusinessObject.DTOs.Member
{
    public class MemberDetailDto
    {
        public Guid Id { get; set; }
        public string? Slug { get; set; }
        public string? FullName { get; set; }
        public string? Email { get; set; }
        public string? MemberType { get; set; }
        public string? ResearchInterests { get; set; }
        public string? ProfileImageUrl { get; set; }
        public DateTime? CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }

        // Member type specific details
        public FacultyDetailsDto? Faculty { get; set; }
        public StudentDetailsDto? Student { get; set; }
        public AlumnusDetailsDto? Alumnus { get; set; }

        // Related publications
        public List<PublicationAuthorDto> Publications { get; set; } = new List<PublicationAuthorDto>();

        // Related news
        public List<NewsDto> News { get; set; } = new List<NewsDto>();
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

    public class PublicationAuthorDto
    {
        public Guid Id { get; set; }
        public string? Title { get; set; }
        public string? Authors { get; set; }
        public string? Conference { get; set; }
        public int? ConferenceYear { get; set; }
        public string? PublicationTypeName { get; set; }
        public DateTime? PublishedDate { get; set; }
        public int AuthorOrder { get; set; }
        public bool IsCorrespondingAuthor { get; set; }
        public bool IsEqualContribution { get; set; }
        public List<string> Keywords { get; set; } = new();
    }

    public class NewsDto
    {
        public Guid Id { get; set; }
        public string? Title { get; set; }
        public string? ShortDescription { get; set; }
        public DateTime PublishedDate { get; set; }
        public string? Category { get; set; }
        public string? ImageUrl { get; set; }
    }
}

namespace BusinessObject.DTOs.Member
{
    public class MemberDto
    {
        public Guid Id { get; set; }
        public string? Slug { get; set; }
        public string? FullName { get; set; }
        public string? Email { get; set; }
        public string? ResearchInterests { get; set; }
        public string? ProfileImageUrl { get; set; }
        public string? MemberType { get; set; }
        public DateTime? CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }

        // Additional properties based on type
        public StudentDto? StudentDetails { get; set; }
        public FacultyDto? FacultyDetails { get; set; }
        public AlumnusDto? AlumnusDetails { get; set; }
    }

    public class StudentDto
    {
        public string? StudentType { get; set; }
        public string? Education { get; set; }
        public string? CurrentUniversity { get; set; }
        public string? Department { get; set; }
    }

    public class FacultyDto
    {
        public string? Title { get; set; }
        public string? Department { get; set; }
        public string? University { get; set; }
        public string? Address { get; set; }
        public string? Phone { get; set; }
        public string? Fax { get; set; }
        public string? ScholarProfileUrl { get; set; }
    }

    public class AlumnusDto
    {
        public string? GraduationType { get; set; }
        public DateOnly? GraduationDate { get; set; }
        public string? Education { get; set; }
        public string? CurrentAffiliation { get; set; }
    }
}

namespace BusinessObject.DTOs.Member
{
    public class MemberUpdateDto
    {
        [Required, MaxLength(100)]
        public string FullName { get; set; } = null!;
        [EmailAddress, MaxLength(100)]
        public string? Email { get; set; }
        public string? ResearchInterests { get; set; }
        public string? ProfileImageUrl { get; set; }
        [Required]
        public string MemberType { get; set; } = null!;

        // Additional properties based on type
        public StudentUpdateDto? StudentDetails { get; set; }
        public FacultyUpdateDto? FacultyDetails { get; set; }
        public AlumnusUpdateDto? AlumnusDetails { get; set; }
    }

    public class StudentUpdateDto
    {
        public string? StudentType { get; set; } = "Ph.D. Courses";
        public string? Education { get; set; }
        public string? CurrentUniversity { get; set; }
        public string? Department { get; set; }
    }

    public class FacultyUpdateDto
    {
        public string? Title { get; set; }
        public string? Department { get; set; }
        public string? University { get; set; }
        public string? Address { get; set; }
        public string? Phone { get; set; }
        public string? Fax { get; set; }
        public string? ScholarProfileUrl { get; set; }
    }

    public class AlumnusUpdateDto
    {
        public string? GraduationType { get; set; }
        public DateOnly? GraduationDate { get; set; }
        public string? Education { get; set; }
        public string? CurrentAffiliation { get; set; }
    }
}
