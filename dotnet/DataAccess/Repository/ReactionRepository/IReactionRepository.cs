using DataAccess.Models;
using DataAccess.Repositories.GenericRepository;

namespace DataAccess.Repository.ReactionRepository
{
    public interface IReactionRepository : IRepository<Reaction>
    {
        Task<IEnumerable<Reaction>> GetAllReactionsByNewsId(Guid newsId);
    }
}