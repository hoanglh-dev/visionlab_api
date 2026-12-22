using BusinessObject.Helpers;
using BusinessObject.Models;
using DataAccess.Repositories.GenericRepository;

namespace BusinessObject.Services.SocialServices
{
    // Shared read/update/delete flow for the comment and reaction services.
    public abstract class SocialServiceBase<TEntity> where TEntity : class
    {
        protected readonly IRepository<TEntity> Repository;

        protected SocialServiceBase(IRepository<TEntity> repository)
        {
            Repository = repository;
        }

        protected abstract string EntityName { get; }
        protected abstract string NotFoundMessage { get; }
        protected abstract Guid IdOf(TEntity entity);
        protected abstract string? OwnerOf(TEntity entity);
        protected abstract bool IsDeleted(TEntity entity);
        protected abstract void MarkDeleted(TEntity entity);

        protected virtual Task OnCreated(TEntity entity) => Task.CompletedTask;
        protected virtual Task OnDeleted(TEntity entity) => Task.CompletedTask;

        private static ResultModel Fail(int code, string message) =>
            new() { IsSuccess = false, Code = code, Message = message };

        protected async Task<ResultModel> GetByIdAsync(Guid id, Func<TEntity, object> map)
        {
            var entity = await Repository.Get(id);
            if (entity == null || IsDeleted(entity)) return Fail(404, NotFoundMessage);
            return new ResultModel { IsSuccess = true, Code = 200, Data = map(entity) };
        }

        protected async Task<ResultModel> CreateAsync(TEntity entity)
        {
            return await Repository.ExecuteInTransactionAsync(async () =>
            {
                await Repository.Insert(entity);
                await OnCreated(entity);
                return new ResultModel
                {
                    IsSuccess = true,
                    Code = 201,
                    Message = $"{EntityName} created",
                    Data = IdOf(entity)
                };
            });
        }

        protected async Task<ResultModel> UpdateAsync(
            Guid id,
            Action<TEntity> apply,
            string userId,
            bool isAdmin)
        {
            var entity = await Repository.Get(id);
            if (entity == null || IsDeleted(entity)) return Fail(404, NotFoundMessage);
            if (!Ownership.CanModify(OwnerOf(entity), userId, isAdmin)) return Fail(403, "Forbidden");

            apply(entity);
            await Repository.Update(entity);
            return new ResultModel { IsSuccess = true, Code = 200, Message = $"{EntityName} updated" };
        }

        protected async Task<ResultModel> DeleteAsync(Guid id, string userId, bool isAdmin)
        {
            var entity = await Repository.Get(id);
            if (entity == null || IsDeleted(entity)) return Fail(404, NotFoundMessage);
            if (!Ownership.CanModify(OwnerOf(entity), userId, isAdmin)) return Fail(403, "Forbidden");

            return await Repository.ExecuteInTransactionAsync(async () =>
            {
                MarkDeleted(entity);
                await Repository.Update(entity);
                await OnDeleted(entity);
                return new ResultModel { IsSuccess = true, Code = 200, Message = $"{EntityName} deleted" };
            });
        }
    }
}
