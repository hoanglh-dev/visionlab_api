using DataAccess.Models;
using DataAccess.Repositories.GenericRepository;

namespace DataAccess.Repositories.CommentRepository
{
    public interface ICommentRepository : IRepository<Comment>
    {
        Task<(List<Comment> Items, int Total)> GetAllCommentsByNewsId(Guid newsId, int skip, int take);
    }
}