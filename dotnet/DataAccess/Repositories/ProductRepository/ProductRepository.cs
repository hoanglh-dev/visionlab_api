
using DataAccess.Models;
using DataAccess.Repositories.GenericRepository;

using Microsoft.EntityFrameworkCore;

namespace DataAccess.Repositories.ProductRepository
{
    public class ProductRepository : Repository<Product>, IProductRepository
    {
        private readonly VisionlabContext _context;

        public ProductRepository(VisionlabContext context) : base(context)
        {
            _context = context;
        }

        public async Task<(List<Product> Items, int Total)> GetPaged(int skip, int take)
        {
            var query = _context.Products.AsNoTracking();
            var total = await query.CountAsync();
            var items = await query.OrderByDescending(p => p.CreatedAt).Skip(skip).Take(take).ToListAsync();
            return (items, total);
        }


        public async Task<Product?> GetBySlug(string slug)
        {
            return await _context.Products.FirstOrDefaultAsync(x => x.Slug == slug);
        }
    }
}