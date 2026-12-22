using BusinessObject.Models;

namespace BusinessObject.Services.SearchServices
{
    public interface ISearchServices
    {
        Task<ResultModel> SearchAll(string keyword, int page = 1, int pageSize = 20);
    }
} 