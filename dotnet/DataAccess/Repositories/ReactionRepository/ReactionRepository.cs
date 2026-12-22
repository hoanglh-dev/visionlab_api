using DataAccess.Models;
using DataAccess.Repositories.GenericRepository;

using Microsoft.EntityFrameworkCore;

namespace DataAccess.Repositories.ReactionRepository
{
    public class ReactionRepository : Repository<Reaction>, IReactionRepository
    {
        private readonly VisionlabContext _context;
        public ReactionRepository(VisionlabContext context) : base(context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Reaction>> GetAllReactionsByNewsId(Guid newsId)
        {
            return await _context.Reactions.Where(r => r.NewsId == newsId).ToListAsync();
        }
    }
}