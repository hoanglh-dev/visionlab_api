

namespace BusinessObject.DTOs.NewsCategory
{
    public class NewsCategoryCreateDto
    {
        public string Name { get; set; } = null!;
        public string Slug { get; set; } = null!;
        public string? Description { get; set; }
    }
}

namespace BusinessObject.DTOs.NewsCategory
{
    public class NewsCategoryDto
    {
        public Guid Id { get; set; }
        public string Name { get; set; } = null!;
        public string Slug { get; set; } = null!;
        public string? Description { get; set; }
        public DateTime? CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }
    }
}

namespace BusinessObject.DTOs.NewsCategory
{
    public class NewsCategoryUpdateDto
    {
        public string Name { get; set; } = null!;
        public string Slug { get; set; } = null!;
        public string? Description { get; set; }
    }
}
