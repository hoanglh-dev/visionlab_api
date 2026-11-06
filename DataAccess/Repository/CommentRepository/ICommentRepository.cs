using DataAccess.Models;
using DataAccess.Repositories.GenericRepository;

namespace DataAccess.Repository.CommentRepository
{
    public interface ICommentRepository : IRepository<Comment>
    {
        Task<IEnumerable<Comment>> GetAllCommentsByNewsId(Guid newsId);
    }
}