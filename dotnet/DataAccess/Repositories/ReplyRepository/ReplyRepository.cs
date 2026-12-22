using DataAccess.Models;
using DataAccess.Repositories.GenericRepository;

using Microsoft.EntityFrameworkCore;

namespace DataAccess.Repositories.ReplyRepository
{
    public class ReplyRepository : Repository<Reply>, IReplyRepository
    {
        private readonly VisionlabContext _context;
        public ReplyRepository(VisionlabContext context) : base(context)
        {
            _context = context;
        }

        public async Task<(List<Reply> Items, int Total)> GetAllRepliesByCommentId(Guid commentId, int skip, int take)
        {
            var query = _context.Replies
                .Where(r => r.CommentId == commentId && (r.IsDeleted == null || r.IsDeleted == false))
                .AsNoTracking();
            var total = await query.CountAsync();
            var items = await query.Skip(skip).Take(take).ToListAsync();
            return (items, total);
        }
    }
}