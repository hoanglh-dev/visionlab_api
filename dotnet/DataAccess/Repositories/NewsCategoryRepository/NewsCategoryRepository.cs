using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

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

        public async Task<NewsCategory> GetCategoryByName(string name)
        {
            return await _context.NewsCategories.FirstOrDefaultAsync(nc => nc.Name.ToLower() == name.ToLower());
        }

        public async Task<NewsCategory> GetCategoryBySlug(string slug)
        {
            return await _context.NewsCategories.FirstOrDefaultAsync(nc => nc.Slug.ToLower() == slug.ToLower());
        }
    }
} 