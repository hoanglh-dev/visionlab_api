using System;
using System.Collections.Generic;
using System.Threading.Tasks;

using DataAccess.Models;
using DataAccess.Repositories.GenericRepository;

namespace DataAccess.Repositories.NewsCategoryRepository
{
    public interface INewsCategoryRepository : IRepository<NewsCategory>
    {
        Task<List<NewsCategory>> GetAllCategories();
        Task<NewsCategory> GetCategoryBySlug(string slug);
        Task<NewsCategory> GetCategoryByName(string name);
    }
} 