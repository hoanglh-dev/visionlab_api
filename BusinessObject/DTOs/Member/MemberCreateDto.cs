using System;

namespace BusinessObject.DTOs.Member
{
    public class MemberCreateDto
    {
        public string FullName { get; set; } = null!;
        public string? Email { get; set; }
        public string? ResearchInterests { get; set; }
        public string? ProfileImageUrl { get; set; }
        public string MemberType { get; set; } = null!;

        // Additional properties based on type
        public StudentCreateDto? StudentDetails { get; set; }
        public FacultyCreateDto? FacultyDetails { get; set; }
        public AlumnusCreateDto? AlumnusDetails { get; set; }
    }

    public class StudentCreateDto
    {
        public string StudentType { get; set; } = "Ph.D. Courses";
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