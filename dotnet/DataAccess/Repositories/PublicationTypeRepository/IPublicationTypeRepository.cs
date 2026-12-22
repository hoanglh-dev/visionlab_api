
using DataAccess.Models;
using DataAccess.Repositories.GenericRepository;

namespace DataAccess.Repositories.PublicationTypeRepository
{
    public interface IPublicationTypeRepository : IRepository<PublicationType>
    {
        Task<List<PublicationType>> GetAllPublicationTypes();
        Task<(List<PublicationType> Items, int Total)> GetPaged(int skip, int take);
        Task<PublicationType?> GetPublicationTypeByName(string? typeName);
    }
} 