using System.ComponentModel.DataAnnotations;


namespace BusinessObject.DTOs.NewsCategory
{
    public class NewsCategoryCreateDto
    {
        [Required]
        public string Name { get; set; } = null!;
        [Required]
        public string Slug { get; set; } = null!;
        public string? Description { get; set; }
    }
}

namespace BusinessObject.DTOs.NewsCategory
{
    public class NewsCategoryDto
    {
        public Guid Id { get; set; }
        public string? Name { get; set; }
        public string? Slug { get; set; }
        public string? Description { get; set; }
        public DateTime? CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }
    }
}

namespace BusinessObject.DTOs.NewsCategory
{
    public class NewsCategoryUpdateDto
    {
        [Required]
        public string Name { get; set; } = null!;
        [Required]
        public string Slug { get; set; } = null!;
        public string? Description { get; set; }
    }
}
