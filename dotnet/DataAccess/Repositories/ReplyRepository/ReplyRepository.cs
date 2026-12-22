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

        public async Task<IEnumerable<Reply>> GetAllRepliesByCommentId(Guid commentId)
        {
            return await _context.Replies.Where(r => r.CommentId == commentId).ToListAsync();
        }
    }
}