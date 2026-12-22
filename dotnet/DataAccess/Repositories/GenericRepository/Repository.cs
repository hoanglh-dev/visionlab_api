
using DataAccess.Models;

using Microsoft.EntityFrameworkCore;

namespace DataAccess.Repositories.GenericRepository
{
    public class Repository<T> : IRepository<T> where T : class
    {
        protected readonly VisionlabContext context;
        private readonly DbSet<T> _entities;

        public Repository(VisionlabContext context)
        {
            this.context = context;
            _entities = context.Set<T>();
        }

        public async Task<T?> Get(Guid id)
        {
            return await _entities.FindAsync(id);
        }

        public async Task<List<T>> GetAll()
        {
            return await _entities.AsNoTracking().ToListAsync();
        }

        public async Task<Guid> Insert(T entity)
        {
            _ = await _entities.AddAsync(entity);
            _ = await context.SaveChangesAsync();
var idProperty = entity.GetType().GetProperty("Id")
                ?? throw new InvalidOperationException($"{typeof(T).Name} has no Id property");
            var idValue = idProperty.GetValue(entity)
                ?? throw new InvalidOperationException($"{typeof(T).Name} Id is null");
            return (Guid)idValue;
        }

        public async Task<bool> Remove(T entity)
        {
            _ = _entities.Remove(entity);
            _ = await context.SaveChangesAsync();
#pragma warning disable CS8605 // Unboxing a possibly null value.
            return true;
#pragma warning restore CS8605 // Unboxing a possibly null value.
        }

        public virtual async Task<bool> Update(T entity)
        {
            if (entity is IVersioned versioned) versioned.Version++;
            _ = _entities.Update(entity);
            _ = await context.SaveChangesAsync();
#pragma warning disable CS8605 // Unboxing a possibly null value.
            return true;
#pragma warning restore CS8605 // Unboxing a possibly null value.
        }
        public async Task AddRange(List<T> entities)
        {
            _entities.AddRange(entities);
            await context.SaveChangesAsync();
        }

        public async Task DeleteRange(List<T> entities)
        {
            _entities.RemoveRange(entities);
            await context.SaveChangesAsync();
        }

        public async Task UpdateRange(List<T> entities)
        {
            _entities.UpdateRange(entities);
            await context.SaveChangesAsync();
        }

        public async Task<TResult> ExecuteInTransactionAsync<TResult>(Func<Task<TResult>> action)
        {
            var strategy = context.Database.CreateExecutionStrategy();
            return await strategy.ExecuteAsync(async () =>
            {
                await using var transaction = await context.Database.BeginTransactionAsync();
                var result = await action();
                await transaction.CommitAsync();
                return result;
            });
        }
    }
}