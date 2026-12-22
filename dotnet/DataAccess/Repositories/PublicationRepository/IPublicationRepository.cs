
using DataAccess.Models;
using DataAccess.Repositories.GenericRepository;

namespace DataAccess.Repositories.PublicationRepository
{
    public interface IPublicationRepository : IRepository<Publication>
    {
        Task<(List<Publication> Items, int Total)> GetAllPublications(string? publicationTypeName, string? keyword, int? year, int skip, int take);
        Task<List<Publication>> GetRecentPublications(int limit);
        Task<List<Publication>> GetPublicationsByAuthor(Guid memberId);
        Task<List<Publication>> GetPublicationsByKeyword(string keyword);
        Task<(List<Publication> Items, int Total)> GetPublicationsByType(Guid typeId, int skip, int take);
        Task<List<PublicationAuthorRelation>> GetAuthorRelationsByPublicationId(Guid publicationId);
        Task AddAuthorRelation(PublicationAuthorRelation relation);
        Task RemoveAuthorRelation(PublicationAuthorRelation relation);
        Task<List<string>> GetAllKeywords(Guid publicationId);
        Task<PublicationKeyword?> GetKeywordByName(string keywordName);
        Task<Publication?> GetPublicationById(Guid id);
        Task<Publication?> GetBySlug(string slug);
    }
}