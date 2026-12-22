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

        public async Task<(List<Reaction> Items, int Total)> GetAllReactionsByNewsId(Guid newsId, int skip, int take)
        {
            var query = _context.Reactions
                .Where(r => r.NewsId == newsId && (r.IsDeleted == null || r.IsDeleted == false))
                .AsNoTracking();
            var total = await query.CountAsync();
            var items = await query.Skip(skip).Take(take).ToListAsync();
            return (items, total);
        }
    }
}