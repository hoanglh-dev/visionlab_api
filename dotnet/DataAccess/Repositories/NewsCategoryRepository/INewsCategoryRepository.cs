
using DataAccess.Models;
using DataAccess.Repositories.GenericRepository;

namespace DataAccess.Repositories.NewsCategoryRepository
{
    public interface INewsCategoryRepository : IRepository<NewsCategory>
    {
        Task<List<NewsCategory>> GetAllCategories();
        Task<(List<NewsCategory> Items, int Total)> GetPaged(int skip, int take);
        Task<NewsCategory?> GetCategoryBySlug(string? slug);
        Task<NewsCategory?> GetCategoryByName(string? name);
    }
} 