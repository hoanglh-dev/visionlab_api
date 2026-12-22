using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

using BusinessObject.DTOs.News;
using BusinessObject.Models;

namespace BusinessObject.Services.NewsServices
{
    public interface INewsServices
    {
        Task<ResultModel> GetAllNews(string category, string keyword);
        Task<ResultModel> GetNewsById(string idOrSlug);
        Task<ResultModel> GetNewsDetailById(string idOrSlug);
        Task<ResultModel> GetLatestNews(int count);
        Task<ResultModel> GetNewsByCategory(string category);
        Task<ResultModel> GetNewsByAuthor(Guid authorId);
        Task<ResultModel> CreateNews(NewsReqDto newsReqDto);
        Task<ResultModel> UpdateNews(Guid id, NewsReqDto newsReqDto);
        Task<ResultModel> DeleteNews(Guid id);
    }
}