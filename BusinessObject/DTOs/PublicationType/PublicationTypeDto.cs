using System;

namespace BusinessObject.DTOs.PublicationType
{
    public class PublicationTypeDto
    {
        public Guid Id { get; set; }
        public string TypeName { get; set; } = null!;
        public string? Description { get; set; }
        public DateTime? CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }
    }
    public class PublicationTypeCreateDto
    {
        public string TypeName { get; set; } = null!;
        public string? Description { get; set; }
    }
}