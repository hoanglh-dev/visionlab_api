using System;
using System.Collections.Generic;
using System.Threading.Tasks;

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

        public async Task<IEnumerable<Product>> GetAll()
        {
            // Mới nhất trước để trang public và admin hiển thị đúng thứ tự.
            return await _context.Products
                .OrderByDescending(p => p.CreatedAt)
                .ToListAsync();
        }

        public async Task<Product?> GetBySlug(string slug)
        {
            return await _context.Products.FirstOrDefaultAsync(x => x.Slug == slug);
        }
    }
}