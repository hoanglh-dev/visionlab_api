
using DataAccess.Models;
using DataAccess.Repositories.GenericRepository;

namespace DataAccess.Repositories.ProductRepository
{
    public interface IProductRepository : IRepository<Product>
    {
        new Task<IEnumerable<Product>> GetAll();
        Task<(List<Product> Items, int Total)> GetPaged(int skip, int take);
        Task<Product?> GetBySlug(string slug);

    }
}