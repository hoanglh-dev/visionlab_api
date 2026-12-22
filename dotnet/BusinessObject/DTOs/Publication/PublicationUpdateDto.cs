using System;
using System.Collections.Generic;

namespace BusinessObject.DTOs.Publication
{
    public class PublicationUpdateDto
    {
        public string? Code { get; set; }
        public string? Doi { get; set; }
        public string Title { get; set; } = null!;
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