using DataAccess.Models;
using DataAccess.Repositories.GenericRepository;
using Microsoft.EntityFrameworkCore;

namespace DataAccess.Repositories.CommentReactionRepository
{
    public class CommentReactionRepository : Repository<CommentReaction>, ICommentReactionRepository
    {
        private readonly VisionlabContext _context;
        public CommentReactionRepository(VisionlabContext context) : base(context)
        {
            _context = context;
        }

        // Thêm các method đặc thù cho CommentReaction nếu cần
    }
} 