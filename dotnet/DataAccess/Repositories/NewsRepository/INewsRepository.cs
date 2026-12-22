
using DataAccess.Models;
using DataAccess.Repositories.GenericRepository;

namespace DataAccess.Repositories.NewsRepository
{
    public interface INewsRepository : IRepository<News>
    {
        Task<(List<News> Items, int Total)> GetAllNews(string? category, string? keyword, int skip, int take);
        Task<List<News>> GetNewsByCategory(string category);
        Task<List<News>> GetLatestNews(int count);
        Task<List<News>> GetNewsByAuthor(Guid authorId);
        Task<News?> GetNewsWithDetails(Guid id);
        Task<News?> GetBySlug(string slug);
        Task AdjustCommentsCount(Guid newsId, int delta);
    }
}