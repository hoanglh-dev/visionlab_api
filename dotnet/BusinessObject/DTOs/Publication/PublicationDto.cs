using System;
using System.Collections.Generic;

namespace BusinessObject.DTOs.Publication
{
    public class PublicationDto
    {
        public Guid Id { get; set; }
        public string? Slug { get; set; }
        public string? Code { get; set; }
        public string? Doi { get; set; }
        public string Title { get; set; } = null!;
        public string Authors { get; set; } = null!;
        public string? Conference { get; set; }
        public string? ConferenceFullName { get; set; }
        public int? ConferenceYear { get; set; }
        public Guid PublicationTypeId { get; set; }
        public string PublicationTypeName { get; set; } = null!;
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
        public string FullName { get; set; } = null!;
        public string? Email { get; set; }
        public int AuthorOrder { get; set; }
        public bool? IsCorrespondingAuthor { get; set; }
        public bool? IsEqualContribution { get; set; }
    }
} 