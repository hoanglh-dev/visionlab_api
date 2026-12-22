using System;
using System.Collections.Generic;

namespace BusinessObject.DTOs.Member
{
    public class MemberDetailDto
    {
        public Guid Id { get; set; }
        public string? Slug { get; set; }
        public string FullName { get; set; }
        public string Email { get; set; }
        public string MemberType { get; set; }
        public string ResearchInterests { get; set; }
        public string ProfileImageUrl { get; set; }
        public DateTime? CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }

        // Member type specific details
        public FacultyDetailsDto Faculty { get; set; }
        public StudentDetailsDto Student { get; set; }
        public AlumnusDetailsDto Alumnus { get; set; }

        // Related publications
        public List<PublicationAuthorDto> Publications { get; set; } = new List<PublicationAuthorDto>();

        // Related news
        public List<NewsDto> News { get; set; } = new List<NewsDto>();
    }

    public class FacultyDetailsDto
    {
        public string Title { get; set; }
        public string Department { get; set; }
        public string University { get; set; }
        public string Address { get; set; }
        public string Phone { get; set; }
        public string Fax { get; set; }
        public string ScholarProfileUrl { get; set; }
    }

    public class StudentDetailsDto
    {
        public string StudentType { get; set; }
        public string Education { get; set; }
        public string CurrentUniversity { get; set; }
        public string Department { get; set; }
    }

    public class AlumnusDetailsDto
    {
        public string GraduationType { get; set; }
        public DateTime? GraduationDate { get; set; }
        public string CurrentAffiliation { get; set; }
        public string Education { get; set; }
    }

    public class PublicationAuthorDto
    {
        public Guid Id { get; set; }
        public string Title { get; set; }
        public string Authors { get; set; }
        public string Conference { get; set; }
        public int? ConferenceYear { get; set; }
        public string PublicationTypeName { get; set; }
        public DateTime? PublishedDate { get; set; }
        public int AuthorOrder { get; set; }
        public bool IsCorrespondingAuthor { get; set; }
        public bool IsEqualContribution { get; set; }
        public List<string> Keywords { get; set; }
    }

    public class NewsDto
    {
        public Guid Id { get; set; }
        public string Title { get; set; }
        public string ShortDescription { get; set; }
        public DateTime PublishedDate { get; set; }
        public string Category { get; set; }
        public string ImageUrl { get; set; }
    }
} 