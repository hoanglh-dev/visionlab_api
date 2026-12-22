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

        public async Task<IEnumerable<Comment>> GetAllCommentsByNewsId(Guid newsId)
        {
            return await _context.Comments.Where(c => c.NewsId == newsId).ToListAsync();
        }
    }
}