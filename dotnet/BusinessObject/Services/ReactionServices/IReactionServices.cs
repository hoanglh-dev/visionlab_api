using System;
using System.Collections.Generic;
using System.Threading.Tasks;

using BusinessObject.DTOs.Reaction;
using BusinessObject.Models;

namespace BusinessObject.Services.ReactionServices
{
    public interface IReactionServices
    {
        Task<ResultModel> GetAllReactionsByNewsId(Guid newsId);
        Task<ResultModel> GetReactionById(Guid id);
        Task<ResultModel> CreateReaction(ReactionCreateDto reactionCreateDto);
        Task<ResultModel> UpdateReaction(Guid id, ReactionUpdateDto reactionUpdateDto);
        Task<ResultModel> DeleteReaction(Guid id);
    }
}