
using DataAccess.Models;
using DataAccess.Repositories.GenericRepository;

using Microsoft.EntityFrameworkCore;

namespace DataAccess.Repositories.NewsCategoryRepository
{
    public class NewsCategoryRepository : Repository<NewsCategory>, INewsCategoryRepository
    {
        private readonly VisionlabContext _context;
        
        public NewsCategoryRepository(VisionlabContext context) : base(context)
        {
            _context = context;
        }

        public async Task<List<NewsCategory>> GetAllCategories()
        {
            return await _context.NewsCategories.OrderBy(nc => nc.Name).ToListAsync();
        }

        public async Task<NewsCategory?> GetCategoryByName(string? name)
        {
            if (string.IsNullOrEmpty(name)) return null;
            return await _context.NewsCategories.FirstOrDefaultAsync(nc => nc.Name.ToLower() == name.ToLower());
        }

        public async Task<NewsCategory?> GetCategoryBySlug(string? slug)
        {
            if (string.IsNullOrEmpty(slug)) return null;
            return await _context.NewsCategories.FirstOrDefaultAsync(nc => nc.Slug.ToLower() == slug.ToLower());
        }
    }
} 