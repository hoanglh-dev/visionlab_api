
using BusinessObject.DTOs.CommentReaction;
using BusinessObject.Models;

namespace BusinessObject.Services.CommentReactionServices
{
    public interface ICommentReactionServices
    {
        Task<ResultModel> GetAllCommentReactionsByCommentId(Guid commentId);
        Task<ResultModel> GetCommentReactionById(Guid id);
        Task<ResultModel> CreateCommentReaction(CommentReactionCreateDto commentReactionCreateDto, string userId);
        Task<ResultModel> UpdateCommentReaction(Guid id, CommentReactionUpdateDto commentReactionUpdateDto, string userId, bool isAdmin);
        Task<ResultModel> DeleteCommentReaction(Guid id, string userId, bool isAdmin);
    }
} 