using System;

namespace BusinessObject.DTOs.Member
{
    public class MemberDto
    {
        public Guid Id { get; set; }
        public string? Slug { get; set; }
        public string FullName { get; set; } = null!;
        public string? Email { get; set; }
        public string? ResearchInterests { get; set; }
        public string? ProfileImageUrl { get; set; }
        public string MemberType { get; set; } = null!;
        public DateTime? CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }

        // Additional properties based on type
        public StudentDto? StudentDetails { get; set; }
        public FacultyDto? FacultyDetails { get; set; }
        public AlumnusDto? AlumnusDetails { get; set; }
    }

    public class StudentDto
    {
        public string StudentType { get; set; } = null!;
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