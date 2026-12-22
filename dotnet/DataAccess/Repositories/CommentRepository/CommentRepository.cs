using DataAccess.Models;
using DataAccess.Repositories.GenericRepository;

using Microsoft.EntityFrameworkCore;

namespace DataAccess.Repositories.CommentRepository
{
    public class CommentRepository : Repository<Comment>, ICommentRepository
    {
        private readonly VisionlabContext _context;
        public CommentRepository(VisionlabContext context) : base(context)
        {
            _context = context;
        }

        public async Task<(List<Comment> Items, int Total)> GetAllCommentsByNewsId(Guid newsId, int skip, int take)
        {
            var query = _context.Comments
                .Where(c => c.NewsId == newsId && (c.IsDeleted == null || c.IsDeleted == false))
                .AsNoTracking();
            var total = await query.CountAsync();
            var items = await query.Skip(skip).Take(take).ToListAsync();
            return (items, total);
        }
    }
}