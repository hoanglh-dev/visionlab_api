using DataAccess.Models;
using DataAccess.Repositories.GenericRepository;

namespace DataAccess.Repositories.ReplyRepository
{
    public interface IReplyRepository : IRepository<Reply>
    {
        Task<IEnumerable<Reply>> GetAllRepliesByCommentId(Guid commentId);
    }
}