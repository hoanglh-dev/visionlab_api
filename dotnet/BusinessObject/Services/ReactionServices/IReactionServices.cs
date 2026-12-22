
using BusinessObject.DTOs.Reaction;
using BusinessObject.Models;

namespace BusinessObject.Services.ReactionServices
{
    public interface IReactionServices
    {
        Task<ResultModel> GetAllReactionsByNewsId(Guid newsId, int page = 1, int pageSize = 20);
        Task<ResultModel> GetReactionById(Guid id);
        Task<ResultModel> CreateReaction(ReactionCreateDto reactionCreateDto, string userId);
        Task<ResultModel> UpdateReaction(Guid id, ReactionUpdateDto reactionUpdateDto, string userId, bool isAdmin);
        Task<ResultModel> DeleteReaction(Guid id, string userId, bool isAdmin);
    }
}