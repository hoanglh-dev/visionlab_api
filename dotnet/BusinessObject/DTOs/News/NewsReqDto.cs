using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace BusinessObject.DTOs.News
{
    public class NewsReqDto
    {
        public string Title { get; set; } = null!;
        public string Content { get; set; } = null!;
        public string? ShortDescription { get; set; }
        public Guid? AuthorId { get; set; }
        public string? AuthorName { get; set; }
        public DateTime PublishedDate { get; set; }
        public string? Category { get; set; }
        public DateOnly? EventDate { get; set; }
        public string? EventLocation { get; set; }
        public string? ImageUrl { get; set; }
    }
}