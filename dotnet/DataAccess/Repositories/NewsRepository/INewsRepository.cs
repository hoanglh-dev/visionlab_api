using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

using DataAccess.Models;
using DataAccess.Repositories.GenericRepository;

namespace DataAccess.Repositories.NewsRepository
{
    public interface INewsRepository : IRepository<News>
    {
        Task<List<News>> GetAllNews(string category, string keyword);
        Task<List<News>> GetNewsByCategory(string category);
        Task<List<News>> GetLatestNews(int count);
        Task<List<News>> GetNewsByAuthor(Guid authorId);
        Task<News> GetNewsWithDetails(Guid id);
        Task<News?> GetBySlug(string slug);
    }
}