
using BusinessObject.DTOs.NewsCategory;
using BusinessObject.Models;

namespace BusinessObject.Services.NewsCategoryServices
{
    public interface INewsCategoryServices
    {
        Task<ResultModel> GetAllCategories(int page = 1, int pageSize = 20);
        Task<ResultModel> GetCategoryById(Guid id);
        Task<ResultModel> GetCategoryBySlug(string slug);
        Task<ResultModel> GetCategoryByName(string name);
        Task<ResultModel> CreateCategory(NewsCategoryCreateDto categoryDto);
        Task<ResultModel> UpdateCategory(Guid id, NewsCategoryUpdateDto categoryDto);
        Task<ResultModel> DeleteCategory(Guid id);
    }
} 