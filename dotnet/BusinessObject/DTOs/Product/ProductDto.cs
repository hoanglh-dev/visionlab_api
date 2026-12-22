using System.ComponentModel.DataAnnotations;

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
        [Required]
        public string Title { get; set; } = null!;
        public string? ProductUrl { get; set; }
        public string? Description { get; set; }
    }

    public class ProductUpdateDto
    {
        [Required]
        public string Title { get; set; } = null!;
        public string? ProductUrl { get; set; }
        public string? Description { get; set; }
    }
}