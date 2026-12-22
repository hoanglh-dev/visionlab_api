using System;
using System.Collections.Generic;
using System.Threading.Tasks;

using DataAccess.Models;
using DataAccess.Repositories.GenericRepository;

namespace DataAccess.Repositories.PublicationRepository
{
    public interface IPublicationRepository : IRepository<Publication>
    {
        Task<List<Publication>> GetAllPublications(string publicationTypeName, string keyword);
        Task<List<Publication>> GetPublicationsByAuthor(Guid memberId);
        Task<List<Publication>> GetPublicationsByKeyword(string keyword);
        Task<List<Publication>> GetPublicationsByType(Guid typeId);
        Task<List<PublicationAuthorRelation>> GetAuthorRelationsByPublicationId(Guid publicationId);
        Task AddAuthorRelation(PublicationAuthorRelation relation);
        Task RemoveAuthorRelation(PublicationAuthorRelation relation);
        Task<List<string>> GetAllKeywords(Guid publicationId);
        Task<PublicationKeyword> GetKeywordByName(string keywordName);
        Task<Publication> GetPublicationById(Guid id);
        Task<Publication?> GetBySlug(string slug);
    }
}