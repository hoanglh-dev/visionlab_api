
using BusinessObject.DTOs.Comment;
using BusinessObject.Models;

namespace BusinessObject.Services.CommentServices
{
    public interface ICommentServices
    {
        Task<ResultModel> GetAllCommentsByNewsId(Guid newsId, int page = 1, int pageSize = 20);
        Task<ResultModel> GetCommentById(Guid id);
        Task<ResultModel> CreateComment(CommentCreateDto commentCreateDto, string userId, string authorName);
        Task<ResultModel> UpdateComment(Guid id, CommentUpdateDto commentUpdateDto, string userId, bool isAdmin);
        Task<ResultModel> DeleteComment(Guid id, string userId, bool isAdmin);
    }
}