using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

using BusinessObject.DTOs.CommentReaction;
using BusinessObject.Models;
using DataAccess.Models;
using DataAccess.Repositories.CommentReactionRepository;

namespace BusinessObject.Services.CommentReactionServices
{
    public class CommentReactionServices : ICommentReactionServices
    {
        private readonly ICommentReactionRepository _commentReactionRepository;
        public CommentReactionServices(ICommentReactionRepository commentReactionRepository)
        {
            _commentReactionRepository = commentReactionRepository;
        }

        public async Task<ResultModel> GetAllCommentReactionsByCommentId(Guid commentId)
        {
            var commentReactions = await _commentReactionRepository.GetAll();
            var filtered = commentReactions.Where(cr => cr.CommentId == commentId && (cr.IsDeleted == null || cr.IsDeleted == false)).ToList();
            var commentReactionDtos = filtered.Select(cr => MapToDto(cr)).ToList();
            return new ResultModel { IsSuccess = true, Code = 200, Data = commentReactionDtos };
        }

        public async Task<ResultModel> GetCommentReactionById(Guid id)
        {
            var commentReaction = await _commentReactionRepository.Get(id);
            if (commentReaction == null || (commentReaction.IsDeleted ?? false))
                return new ResultModel { IsSuccess = false, Code = 404, Message = "Comment reaction not found" };
            var commentReactionDto = MapToDto(commentReaction);
            return new ResultModel { IsSuccess = true, Code = 200, Data = commentReactionDto };
        }

        public async Task<ResultModel> CreateCommentReaction(CommentReactionCreateDto commentReactionCreateDto)
        {
            var commentReaction = new CommentReaction
            {
                Id = Guid.NewGuid(),
                CommentId = commentReactionCreateDto.CommentId,
                ReactionType = commentReactionCreateDto.ReactionType,
                Token = commentReactionCreateDto.Token,
                CreatedAt = DateTime.Now,
                IsDeleted = false
            };
            
            await _commentReactionRepository.Insert(commentReaction);
            return new ResultModel { IsSuccess = true, Code = 201, Message = "Comment reaction created", Data = commentReaction.Id };
        }

        public async Task<ResultModel> UpdateCommentReaction(Guid id, CommentReactionUpdateDto commentReactionUpdateDto)
        {
            var existing = await _commentReactionRepository.Get(id);
            if (existing == null || (existing.IsDeleted ?? false))
                return new ResultModel { IsSuccess = false, Code = 404, Message = "Comment reaction not found" };
            
            existing.ReactionType = commentReactionUpdateDto.ReactionType;
            existing.Token = commentReactionUpdateDto.Token;
            
            await _commentReactionRepository.Update(existing);
            return new ResultModel { IsSuccess = true, Code = 200, Message = "Comment reaction updated" };
        }

        public async Task<ResultModel> DeleteCommentReaction(Guid id)
        {
            var commentReaction = await _commentReactionRepository.Get(id);
            if (commentReaction == null)
                return new ResultModel { IsSuccess = false, Code = 404, Message = "Comment reaction not found" };
            await _commentReactionRepository.Remove(commentReaction);
            return new ResultModel { IsSuccess = true, Code = 200, Message = "Comment reaction deleted" };
        }

        private CommentReactionDto MapToDto(CommentReaction commentReaction)
        {
            return new CommentReactionDto
            {
                Id = commentReaction.Id,
                CommentId = commentReaction.CommentId,
                ReactionType = commentReaction.ReactionType,
                Token = commentReaction.Token,
                IsDeleted = commentReaction.IsDeleted,
                CreatedAt = commentReaction.CreatedAt
            };
        }
    }
} 