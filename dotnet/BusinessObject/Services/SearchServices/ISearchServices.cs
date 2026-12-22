using System.Threading.Tasks;

using BusinessObject.DTOs.Search;
using BusinessObject.Models;

namespace BusinessObject.Services.SearchServices
{
    public interface ISearchServices
    {
        Task<ResultModel> SearchAll(string keyword);
    }
} 