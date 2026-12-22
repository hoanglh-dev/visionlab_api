using System;
using System.Collections.Generic;
using System.Threading.Tasks;

using BusinessObject.DTOs.Publication;
using BusinessObject.Models;

namespace BusinessObject.Services.PublicationServices
{
    public interface IPublicationServices
    {
        Task<ResultModel> GetAllPublications(string publicationTypeName, string keyword, int? year);
        Task<ResultModel> GetRecentPublications(int limit);
        Task<ResultModel> GetPublicationById(string idOrSlug);
        Task<ResultModel> GetPublicationsByType(Guid typeId);
        Task<ResultModel> GetPublicationsByAuthor(Guid memberId);
        Task<ResultModel> GetPublicationsByKeyword(string keyword);
        Task<ResultModel> CreatePublication(PublicationCreateDto publicationDto);
        Task<ResultModel> UpdatePublication(Guid id, PublicationUpdateDto publicationDto);
        Task<ResultModel> DeletePublication(Guid id);
    }
}