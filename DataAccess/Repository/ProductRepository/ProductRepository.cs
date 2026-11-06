using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using DataAccess.Models;
using DataAccess.Repositories.GenericRepository;
using Microsoft.EntityFrameworkCore;

namespace DataAccess.Repository.ProductRepository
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
            return await _context.Products.ToListAsync();
        }
    }
}