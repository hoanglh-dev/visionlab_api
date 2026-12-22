using DataAccess.Models;
using DataAccess.Repositories.GenericRepository;

namespace DataAccess.Repositories.ReactionRepository
{
    public interface IReactionRepository : IRepository<Reaction>
    {
        Task<(List<Reaction> Items, int Total)> GetAllReactionsByNewsId(Guid newsId, int skip, int take);
    }
}