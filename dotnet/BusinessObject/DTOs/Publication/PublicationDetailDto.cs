using System;
using System.Collections.Generic;

namespace BusinessObject.DTOs.Publication
{
    public class PublicationDetailDto
    {
        public Guid Id { get; set; }
        public string? Slug { get; set; }
        public string Title { get; set; }
        public string Authors { get; set; }
        public string Conference { get; set; }
        public string? ConferenceFullName { get; set; }
        public int? ConferenceYear { get; set; }
        public string PublicationTypeName { get; set; }
        public DateOnly? PublishedDate { get; set; }
        public string Abstract { get; set; }
        public string Doi { get; set; }
        public string URL { get; set; }
        public List<string> Keywords { get; set; }
        public List<PublicationAuthorDetailDto> AuthorsDetail { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }
    }

    public class PublicationAuthorDetailDto
    {
        public Guid MemberId { get; set; }
        public string FullName { get; set; }
        public string Email { get; set; }
        public string MemberType { get; set; }
        public string ProfileImageUrl { get; set; }
        public int AuthorOrder { get; set; }
        public bool IsCorrespondingAuthor { get; set; }
        public bool IsEqualContribution { get; set; }
        public FacultyDetailsDto Faculty { get; set; }
        public StudentDetailsDto Student { get; set; }
        public AlumnusDetailsDto Alumnus { get; set; }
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
}