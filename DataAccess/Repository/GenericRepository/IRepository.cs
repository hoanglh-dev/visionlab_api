using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace DataAccess.Repositories.GenericRepository
{
    public interface IRepository<T> where T : class
    {
        Task<T?> Get(Guid id);
        Task<List<T>> GetAll();
        Task<Guid> Insert(T entity);
        Task<bool> Update(T entity);
        Task<bool> Remove(T entity);
        Task AddRange(List<T> entities);
        Task DeleteRange(List<T> entities);
        Task UpdateRange(List<T> entities);
    }
}