
using BusinessObject.DTOs.Reaction;
using BusinessObject.Helpers;
using BusinessObject.Models;

using DataAccess.Models;
using DataAccess.Repositories.ReactionRepository;

namespace BusinessObject.Services.ReactionServices
{
    public class ReactionServices : IReactionServices
    {
        private readonly IReactionRepository _reactionRepository;
        public ReactionServices(IReactionRepository reactionRepository)
        {
            _reactionRepository = reactionRepository;
        }

        public async Task<ResultModel> GetAllReactionsByNewsId(Guid newsId, int page = 1, int pageSize = 20)
        {
            var (currentPage, size, skip, take) = PageQuery.Normalize(page, pageSize);
            var (reactions, total) = await _reactionRepository.GetAllReactionsByNewsId(newsId, skip, take);
            var reactionDtos = reactions.Select(r => MapToDto(r)).ToList();
            return new ResultModel
            {
                IsSuccess = true,
                Code = 200,
                Data = new PagedResult<ReactionDto>
                {
                    Items = reactionDtos,
                    Page = currentPage,
                    PageSize = size,
                    Total = total
                }
            };
        }

        public async Task<ResultModel> GetReactionById(Guid id)
        {
            var reaction = await _reactionRepository.Get(id);
            if (reaction == null || (reaction.IsDeleted ?? false))
                return new ResultModel { IsSuccess = false, Code = 404, Message = "Reaction not found" };
            var reactionDto = MapToDto(reaction);
            return new ResultModel { IsSuccess = true, Code = 200, Data = reactionDto };
        }

        public async Task<ResultModel> CreateReaction(ReactionCreateDto reactionCreateDto, string userId)
        {
            var reaction = new Reaction
            {
                Id = Guid.NewGuid(),
                NewsId = reactionCreateDto.NewsId,
                ReactionType = reactionCreateDto.ReactionType,
                OwnerId = userId,
                CreatedAt = DateTime.Now,
                IsDeleted = false
            };

            await _reactionRepository.Insert(reaction);
            return new ResultModel { IsSuccess = true, Code = 201, Message = "Reaction created", Data = reaction.Id };
        }

        public async Task<ResultModel> UpdateReaction(Guid id, ReactionUpdateDto reactionUpdateDto, string userId, bool isAdmin)
        {
            var existing = await _reactionRepository.Get(id);
            if (existing == null || (existing.IsDeleted ?? false))
                return new ResultModel { IsSuccess = false, Code = 404, Message = "Reaction not found" };
            if (!Ownership.CanModify(existing.OwnerId, userId, isAdmin))
                return new ResultModel { IsSuccess = false, Code = 403, Message = "Forbidden" };

            existing.ReactionType = reactionUpdateDto.ReactionType;

            await _reactionRepository.Update(existing);
            return new ResultModel { IsSuccess = true, Code = 200, Message = "Reaction updated" };
        }

        public async Task<ResultModel> DeleteReaction(Guid id, string userId, bool isAdmin)
        {
            var reaction = await _reactionRepository.Get(id);
            if (reaction == null || (reaction.IsDeleted ?? false))
                return new ResultModel { IsSuccess = false, Code = 404, Message = "Reaction not found" };
            if (!Ownership.CanModify(reaction.OwnerId, userId, isAdmin))
                return new ResultModel { IsSuccess = false, Code = 403, Message = "Forbidden" };
            reaction.IsDeleted = true;
            await _reactionRepository.Update(reaction);
            return new ResultModel { IsSuccess = true, Code = 200, Message = "Reaction deleted" };
        }

        private ReactionDto MapToDto(Reaction reaction)
        {
            return new ReactionDto
            {
                Id = reaction.Id,
                NewsId = reaction.NewsId,
                ReactionType = reaction.ReactionType,
                IsDeleted = reaction.IsDeleted,
                CreatedAt = reaction.CreatedAt
            };
        }
    }
}