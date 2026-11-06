using System;

namespace BusinessObject.DTOs.Member
{
    public class MemberUpdateDto
    {
        public string FullName { get; set; } = null!;
        public string? Email { get; set; }
        public string? ResearchInterests { get; set; }
        public string? ProfileImageUrl { get; set; }
        public string MemberType { get; set; } = null!;

        // Additional properties based on type
        public StudentUpdateDto? StudentDetails { get; set; }
        public FacultyUpdateDto? FacultyDetails { get; set; }
        public AlumnusUpdateDto? AlumnusDetails { get; set; }
    }

    public class StudentUpdateDto
    {
        public string StudentType { get; set; } = "Ph.D. Courses";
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