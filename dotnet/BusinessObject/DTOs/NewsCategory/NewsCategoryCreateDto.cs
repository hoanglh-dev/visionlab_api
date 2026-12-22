using System;

namespace BusinessObject.DTOs.NewsCategory
{
    public class NewsCategoryCreateDto
    {
        public string Name { get; set; } = null!;
        public string Slug { get; set; } = null!;
        public string? Description { get; set; }
    }
} 