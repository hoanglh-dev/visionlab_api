using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

using BusinessObject.DTOs.Reaction;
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

        public async Task<ResultModel> GetAllReactionsByNewsId(Guid newsId)
        {
            var reactions = await _reactionRepository.GetAll();
            var filtered = reactions.Where(r => r.NewsId == newsId && (r.IsDeleted == null || r.IsDeleted == false)).ToList();
            var reactionDtos = filtered.Select(r => MapToDto(r)).ToList();
            return new ResultModel { IsSuccess = true, Code = 200, Data = reactionDtos };
        }

        public async Task<ResultModel> GetReactionById(Guid id)
        {
            var reaction = await _reactionRepository.Get(id);
            if (reaction == null || (reaction.IsDeleted ?? false))
                return new ResultModel { IsSuccess = false, Code = 404, Message = "Reaction not found" };
            var reactionDto = MapToDto(reaction);
            return new ResultModel { IsSuccess = true, Code = 200, Data = reactionDto };
        }

        public async Task<ResultModel> CreateReaction(ReactionCreateDto reactionCreateDto)
        {
            var reaction = new Reaction
            {
                Id = Guid.NewGuid(),
                NewsId = reactionCreateDto.NewsId,
                ReactionType = reactionCreateDto.ReactionType,
                Token = reactionCreateDto.Token,
                CreatedAt = DateTime.Now,
                IsDeleted = false
            };

            await _reactionRepository.Insert(reaction);
            return new ResultModel { IsSuccess = true, Code = 201, Message = "Reaction created", Data = reaction.Id };
        }

        public async Task<ResultModel> UpdateReaction(Guid id, ReactionUpdateDto reactionUpdateDto)
        {
            var existing = await _reactionRepository.Get(id);
            if (existing == null || (existing.IsDeleted ?? false))
                return new ResultModel { IsSuccess = false, Code = 404, Message = "Reaction not found" };

            existing.ReactionType = reactionUpdateDto.ReactionType;
            existing.Token = reactionUpdateDto.Token;

            await _reactionRepository.Update(existing);
            return new ResultModel { IsSuccess = true, Code = 200, Message = "Reaction updated" };
        }

        public async Task<ResultModel> DeleteReaction(Guid id)
        {
            var reaction = await _reactionRepository.Get(id);
            if (reaction == null || (reaction.IsDeleted ?? false))
                return new ResultModel { IsSuccess = false, Code = 404, Message = "Reaction not found" };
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
                Token = reaction.Token,
                IsDeleted = reaction.IsDeleted,
                CreatedAt = reaction.CreatedAt
            };
        }
    }
}