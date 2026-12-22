using System;

namespace BusinessObject.DTOs.Product
{
    public class ProductDto
    {
        public Guid Id { get; set; }
        public string? Slug { get; set; }
        public string? Title { get; set; }
        public string? ProductUrl { get; set; }
        public string? Description { get; set; }
        public DateTime? CreatedAt { get; set; }
    }

    public class ProductCreateDto
    {
        public string? Title { get; set; }
        public string? ProductUrl { get; set; }
        public string? Description { get; set; }
    }

    public class ProductUpdateDto
    {
        public string? Title { get; set; }
        public string? ProductUrl { get; set; }
        public string? Description { get; set; }
    }
}