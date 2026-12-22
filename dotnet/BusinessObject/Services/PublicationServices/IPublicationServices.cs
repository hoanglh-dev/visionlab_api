
using BusinessObject.DTOs.Publication;
using BusinessObject.Models;

namespace BusinessObject.Services.PublicationServices
{
    public interface IPublicationServices
    {
        Task<ResultModel> GetAllPublications(string? publicationTypeName, string? keyword, int? year, int page = 1, int pageSize = 20);
        Task<ResultModel> GetRecentPublications(int limit);
        Task<ResultModel> GetPublicationById(string idOrSlug);
        Task<ResultModel> GetPublicationsByType(Guid typeId, int page = 1, int pageSize = 20);
        Task<ResultModel> GetPublicationsByAuthor(Guid memberId);
        Task<ResultModel> GetPublicationsByKeyword(string keyword);
        Task<ResultModel> CreatePublication(PublicationCreateDto publicationDto);
        Task<ResultModel> UpdatePublication(Guid id, PublicationUpdateDto publicationDto);
        Task<ResultModel> DeletePublication(Guid id);
    }
}