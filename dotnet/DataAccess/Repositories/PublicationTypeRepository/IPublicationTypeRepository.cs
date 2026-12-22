using System;
using System.Collections.Generic;
using System.Threading.Tasks;

using DataAccess.Models;
using DataAccess.Repositories.GenericRepository;

namespace DataAccess.Repositories.PublicationTypeRepository
{
    public interface IPublicationTypeRepository : IRepository<PublicationType>
    {
        Task<List<PublicationType>> GetAllPublicationTypes();
        Task<PublicationType> GetPublicationTypeByName(string typeName);
    }
} 