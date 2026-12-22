using DataAccess.Models;
using DataAccess.Repositories.GenericRepository;

namespace DataAccess.Repositories.ReplyRepository
{
    public interface IReplyRepository : IRepository<Reply>
    {
        Task<(List<Reply> Items, int Total)> GetAllRepliesByCommentId(Guid commentId, int skip, int take);
    }
}