using DataAccess.Models;
using DataAccess.Repositories.GenericRepository;

namespace DataAccess.Repositories.ReactionRepository
{
    public interface IReactionRepository : IRepository<Reaction>
    {
        Task<IEnumerable<Reaction>> GetAllReactionsByNewsId(Guid newsId);
    }
}