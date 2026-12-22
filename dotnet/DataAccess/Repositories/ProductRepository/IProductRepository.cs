
using DataAccess.Models;
using DataAccess.Repositories.GenericRepository;

namespace DataAccess.Repositories.ProductRepository
{
    public interface IProductRepository : IRepository<Product>
    {
        new Task<IEnumerable<Product>> GetAll();
        Task<Product?> GetBySlug(string slug);

    }
}